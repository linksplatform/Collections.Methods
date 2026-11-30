#!/usr/bin/env node

/**
 * Decide whether a NuGet release still has to be published and check the
 * credentials that publishing needs, before any package is pushed.
 *
 * linksplatform/Interfaces#150 found two blind spots in the previous presence-only check:
 *   - every push to main tried to push an already published version, so an
 *     expired NUGET_TOKEN failed runs that had nothing to publish;
 *   - an unpublished version (C# 0.5.1-0.6.1, C++ 0.3.43-0.4.1) was never
 *     reported as such, and the C++ release was created anyway.
 *
 * The version check uses the public flat-container index, which needs no key.
 * Verify an API key against an existing package version with the original
 * credential. NuGet Gallery's symbols flow creates a derived key with a new
 * package scope, so that key cannot prove the original key's scope.
 * Trusted publishing (NUGET_USER) avoids long-lived keys altogether.
 *
 * Environment: PACKAGE_ID, PACKAGE_VERSION (or CSPROJ to read both),
 * GITHUB_TOKEN, NUGET_TOKEN, NUGET_USER, NUGET_INDEX_URL and NUGET_GALLERY_URL
 * (tests), VERBOSE=1 or RUNNER_DEBUG=1 for diagnostic output.
 * Use --wait-for-publication to confirm the package is visible anonymously.
 * Outputs: publish_required=true|false, auth=trusted-publishing|api-key|none.
 */

import { appendFileSync, readFileSync } from "node:fs";
import { setTimeout } from "node:timers/promises";
import { nuspecPath, readPackageInfo } from "./pack-cpp-nuget.mjs";

const defaultIndexUrl = "https://api.nuget.org/v3-flatcontainer";
const defaultGalleryUrl = "https://www.nuget.org";

export const readCsproj = (source) => {
  const read = (name) => new RegExp(`<${name}>([^<]+)</${name}>`).exec(source)?.[1]?.trim();
  return {
    packageId: read("PackageId") ?? read("AssemblyName"),
    version: read("Version") ?? read("VersionPrefix"),
  };
};

export const versionIndexUrl = (packageId, indexUrl = defaultIndexUrl) =>
  `${indexUrl}/${packageId.toLowerCase()}/index.json`;

/**
 * @returns {Promise<{ published: boolean | undefined, latest?: string, detail: string }>}
 * `published` is undefined when nuget.org could not be queried; `latest` is
 * the newest published version, if any.
 */
export const fetchPublished = async ({ packageId, version, indexUrl, fetchImpl = fetch }) => {
  const url = versionIndexUrl(packageId, indexUrl);
  try {
    const response = await fetchImpl(url, { signal: AbortSignal.timeout(30_000) });
    if (response.status === 404) {
      return { published: false, detail: `${url} returned 404` };
    }
    if (!response.ok) {
      return { published: undefined, detail: `${url} returned ${response.status}` };
    }
    const { versions } = await response.json();
    if (!Array.isArray(versions) || !versions.every((entry) => typeof entry === "string")) {
      return { published: undefined, detail: `${url} returned an invalid version list` };
    }
    return {
      published: versions.includes(version.toLowerCase()),
      latest: versions.at(-1),
      detail: `${url} lists ${versions.length} versions`,
    };
  } catch (error) {
    return { published: undefined, detail: `${url} failed: ${error.message}` };
  }
};

/**
 * @returns {Promise<{ valid: boolean | undefined, detail: string }>}
 * `valid` is undefined when nuget.org could not answer, and also when no
 * version is published yet: then only the key itself can be checked, not
 * whether it may push this package.
 */
export const verifyApiKey = async ({
  packageId,
  publishedVersion,
  apiKey,
  galleryUrl = defaultGalleryUrl,
  fetchImpl = fetch,
}) => {
  if (!publishedVersion) {
    return { valid: undefined, detail: "no published version exists to check its package scope" };
  }

  const url = `${galleryUrl}/api/v2/verifykey/${encodeURIComponent(packageId)}/${encodeURIComponent(publishedVersion)}`;
  try {
    const response = await fetchImpl(url, {
      headers: { "X-NuGet-ApiKey": apiKey },
      redirect: "error",
      signal: AbortSignal.timeout(30_000),
    });
    await response.body?.cancel();
    return {
      valid: response.ok ? true : [401, 403].includes(response.status) ? false : undefined,
      detail: `NuGet verifykey returned HTTP ${response.status}`,
    };
  } catch {
    return { valid: undefined, detail: "NuGet verifykey could not be reached" };
  }
};

export const evaluateRelease = ({ published, githubToken, nugetToken, nugetUser, keyValid, keyDetail }) => {
  const failures = [];
  const warnings = [];

  if (!githubToken) {
    failures.push("GITHUB_TOKEN is unavailable");
  }
  if (published === undefined) {
    warnings.push(
      "nuget.org could not be queried; the push will run with --skip-duplicate",
    );
  }

  const publishRequired = published !== true;
  let auth = "none";
  if (nugetUser) {
    auth = "trusted-publishing";
  } else if (nugetToken) {
    auth = "api-key";
  }

  if (publishRequired && auth === "none") {
    failures.push(
      "The version is not on nuget.org but neither the NUGET_USER variable (trusted publishing) nor the NUGET_TOKEN secret is configured",
    );
  }
  if (publishRequired && auth === "api-key") {
    if (keyValid === false) {
      failures.push(
        `nuget.org rejected the NUGET_TOKEN secret (${keyDetail ?? "verification denied"}): it is invalid, expired, or not scoped to push this package. Create a new key at https://www.nuget.org/account/apikeys with push scope for the package and store it as the NUGET_TOKEN repository secret, or configure trusted publishing (https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) and set the NUGET_USER repository variable`,
      );
    } else if (keyValid === undefined) {
      const reason = keyDetail ? ` (${keyDetail})` : "";
      warnings.push(`nuget.org could not verify the NUGET_TOKEN secret${reason}; the push will show whether it is accepted`);
    }
  }

  return { passed: failures.length === 0, publishRequired, auth, failures, warnings };
};

const setOutput = (environment, name, value) => {
  console.log(`${name}=${value}`);
  if (environment.GITHUB_OUTPUT) {
    appendFileSync(environment.GITHUB_OUTPUT, `${name}=${value}\n`);
  }
};

const readIdentity = (environment) => {
  let packageId = environment.PACKAGE_ID;
  let version = environment.PACKAGE_VERSION;
  if (environment.CSPROJ) {
    const project = readCsproj(readFileSync(environment.CSPROJ, "utf8"));
    packageId ||= project.packageId;
    version ||= project.version;
  }
  if (environment.CPP_NUSPEC === "1") {
    const nuspec = readPackageInfo(readFileSync(nuspecPath, "utf8"));
    packageId ||= nuspec.id;
    version ||= nuspec.version;
  }
  return { packageId, version };
};

export const waitForPublication = async ({
  packageId,
  version,
  indexUrl,
  fetchImpl = fetch,
  delay = setTimeout,
}) => {
  let detail;
  for (let attempt = 0; attempt < 8; attempt += 1) {
    if (attempt > 0) {
      await delay(15_000);
    }
    const result = await fetchPublished({ packageId, version, indexUrl, fetchImpl });
    if (result.published === true) {
      return { published: true, detail: result.detail };
    }
    detail = result.detail;
  }
  return { published: false, detail };
};

export const run = async (environment = process.env, fetchImpl = fetch, wait = false) => {
  const verbose = environment.VERBOSE === "1" || environment.RUNNER_DEBUG === "1";
  const { packageId, version } = readIdentity(environment);
  if (!packageId || !version) {
    console.error("::error title=NuGet release preflight failed::Package id or version is unknown");
    return 1;
  }

  const indexUrl = environment.NUGET_INDEX_URL || defaultIndexUrl;
  if (wait) {
    const result = await waitForPublication({ packageId, version, indexUrl, fetchImpl });
    if (!result.published) {
      console.error(`::error title=NuGet publication unconfirmed::${packageId} ${version} is not visible anonymously (${result.detail}). Rerun the release once the nuget.org version index lists it.`);
      return 1;
    }
    console.log(`Confirmed that ${packageId} ${version} is visible anonymously on nuget.org.`);
    return 0;
  }

  const { published, latest, detail } = await fetchPublished({
    packageId,
    version,
    indexUrl,
    fetchImpl,
  });
  if (verbose) {
    console.log(`Version index: ${detail}`);
  }

  const nugetToken = environment.NUGET_TOKEN ?? "";
  const nugetUser = environment.NUGET_USER ?? "";
  let keyValid;
  let keyDetail;
  if (published !== true && nugetToken && !nugetUser) {
    const verification = await verifyApiKey({
      packageId,
      publishedVersion: latest,
      apiKey: nugetToken,
      galleryUrl: environment.NUGET_GALLERY_URL || defaultGalleryUrl,
      fetchImpl,
    });
    keyValid = verification.valid;
    keyDetail = verification.detail;
    if (verbose) {
      console.log(`API key verification: ${verification.detail}`);
    }
  }

  const result = evaluateRelease({
    published,
    githubToken: environment.GITHUB_TOKEN ?? "",
    nugetToken,
    nugetUser,
    keyValid,
    keyDetail,
  });

  for (const warning of result.warnings) {
    console.log(`::warning title=NuGet release preflight::${warning}`);
  }
  for (const failure of result.failures) {
    console.error(`::error title=NuGet release preflight failed::${failure}`);
  }

  if (!result.publishRequired) {
    console.log(`${packageId} ${version} is already on nuget.org; publishing will be skipped.`);
  } else if (result.passed) {
    const availability = published === false ? "is not on nuget.org yet" : "could not be checked";
    console.log(`${packageId} ${version} ${availability}; selected ${result.auth} for publication.`);
    if (result.auth === "api-key" && keyValid) {
      console.log("nuget.org accepted NUGET_TOKEN for the existing package.");
    }
  } else {
    console.error(`Publication of ${packageId} ${version} is blocked by release preflight.`);
  }

  setOutput(environment, "publish_required", String(result.publishRequired));
  setOutput(environment, "auth", result.auth);
  return result.passed ? 0 : 1;
};

if (process.argv[1] && import.meta.url === new URL(`file://${process.argv[1]}`).href) {
  process.exitCode = await run(process.env, fetch, process.argv.includes("--wait-for-publication"));
}
