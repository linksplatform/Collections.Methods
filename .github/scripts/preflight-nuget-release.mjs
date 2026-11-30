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
 * GET /api/v2/verifykey/<id>/<published version> with the original key checks
 * the push scope for an existing package. The verification key returned by
 * the symbol-package endpoint does not retain the original package glob.
 *
 * Environment: PACKAGE_ID, PACKAGE_VERSION (or CSPROJ or NUSPEC to read both),
 * GITHUB_TOKEN, NUGET_TOKEN, NUGET_USER, NUGET_OIDC_KEY, NUGET_INDEX_URL and
 * NUGET_GALLERY_URL and NUGET_REGISTRATION_URL (tests), VERBOSE=1 or
 * RUNNER_DEBUG=1 for diagnostic output.
 * Run check-version before requesting credentials, and wait-for-package after
 * publishing to verify public availability and listing without credentials.
 */

import { appendFileSync, readFileSync } from "node:fs";
import { setTimeout as delay } from "node:timers/promises";
import { readPackageInfo } from "./pack-cpp-nuget.mjs";

const defaultIndexUrl = "https://api.nuget.org/v3-flatcontainer";
const defaultGalleryUrl = "https://www.nuget.org";
const defaultRegistrationUrl = "https://api.nuget.org/v3/registration5-gz-semver2";
const registryRequest = () => ({ cache: "no-store", signal: AbortSignal.timeout(10_000) });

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
    const response = await fetchImpl(url, registryRequest());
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

const checkListing = async ({ packageId, version, registrationUrl, fetchImpl }) => {
  const url = `${registrationUrl}/${packageId.toLowerCase()}/${version.toLowerCase()}.json`;
  try {
    const response = await fetchImpl(url, registryRequest());
    if (!response.ok) return `${url} returned ${response.status}`;
    if ((await response.json()).listed === true) return undefined;
    return `${url} did not report a listed package`;
  } catch (error) {
    return `${url} failed: ${error.message}`;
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
  const id = encodeURIComponent(packageId);
  const url = publishedVersion
    ? `${galleryUrl}/api/v2/verifykey/${id}/${encodeURIComponent(publishedVersion)}`
    : `${galleryUrl}/api/v2/package/create-verification-key/${id}`;
  try {
    const response = await fetchImpl(url, {
      method: publishedVersion ? "GET" : "POST",
      headers: { "X-NuGet-ApiKey": apiKey },
      body: publishedVersion ? undefined : "",
      redirect: "error",
      signal: AbortSignal.timeout(30_000),
    });
    if (response.status === 401 || response.status === 403) {
      return { valid: false, detail: `${url} returned ${response.status}` };
    }
    if (!response.ok) {
      return { valid: undefined, detail: `${url} returned ${response.status}` };
    }
    if (!publishedVersion) {
      const { Key: verificationKey } = await response.json();
      const detail = verificationKey
        ? `${url} accepted the key, but no published version is available to check its package scope`
        : `${url} returned no verification key`;
      return { valid: undefined, detail };
    }
    return { valid: true, detail: `${url} returned ${response.status}` };
  } catch (error) {
    return { valid: undefined, detail: `${url} failed: ${error.message}` };
  }
};

export const evaluateRelease = ({ published, githubToken, nugetToken, trustedAvailable, keyValid, keyDetail }) => {
  const failures = [];
  const warnings = [];

  if (!githubToken) {
    failures.push("GITHUB_TOKEN is unavailable");
  }
  if (published === undefined) {
    warnings.push(
      "nuget.org could not be queried. If credentials are available, the push will use --skip-duplicate",
    );
  }

  const publishRequired = published !== true;
  let auth = "none";
  if (publishRequired && trustedAvailable) {
    auth = "trusted-publishing";
  } else if (publishRequired && nugetToken) {
    auth = "api-key";
  }

  if (publishRequired && auth === "none") {
    failures.push(
      "No NuGet publishing credential is available. Configure the nuget.org trusted publishing policy and set NUGET_USER to its creator's username, or configure the NUGET_TOKEN secret with push scope for this package",
    );
  }
  if (publishRequired && auth === "api-key") {
    if (keyValid === false) {
      failures.push(
        "nuget.org rejected the NUGET_TOKEN secret: it is invalid, expired, or not scoped to push this package. Create a new key at https://www.nuget.org/account/apikeys with push scope for the package and store it as the NUGET_TOKEN repository secret, or configure trusted publishing (https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) and set the NUGET_USER repository variable",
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

const readPackage = (environment) => {
  let packageId = environment.PACKAGE_ID;
  let version = environment.PACKAGE_VERSION;
  if (environment.CSPROJ) {
    const project = readCsproj(readFileSync(environment.CSPROJ, "utf8"));
    packageId ||= project.packageId;
    version ||= project.version;
  }
  if (environment.NUSPEC) {
    const project = readPackageInfo(readFileSync(environment.NUSPEC, "utf8"));
    packageId ||= project.id;
    version ||= project.version;
  }
  return { packageId, version };
};

export const run = async (environment = process.env, fetchImpl = fetch, command, wait = delay) => {
  const verbose = environment.VERBOSE === "1" || environment.RUNNER_DEBUG === "1";
  const { packageId, version } = readPackage(environment);
  if (!packageId || !version) {
    console.error("::error title=NuGet release preflight failed::Package id or version is unknown");
    return 1;
  }

  const query = () => fetchPublished({
    packageId,
    version,
    indexUrl: environment.NUGET_INDEX_URL || defaultIndexUrl,
    fetchImpl,
  });
  if (command === "wait-for-package") {
    const registrationUrl = environment.NUGET_REGISTRATION_URL || defaultRegistrationUrl;
    for (let attempt = 0; attempt <= 30; attempt += 1) {
      const { published, detail } = await query();
      if (published) {
        const listingProblem = await checkListing({ packageId, version, registrationUrl, fetchImpl });
        if (!listingProblem) {
          console.log(`${packageId} ${version} is listed and available anonymously from nuget.org.`);
          return 0;
        }
        if (verbose) console.log(`Registration: ${listingProblem}`);
      }
      if (verbose) console.log(`Version index: ${detail}`);
      if (attempt < 30) await wait(30_000);
    }
    console.error(`::error title=NuGet indexing failed::${packageId} ${version} was not verified as available and listed on nuget.org. Check its listing and rerun the failed job.`);
    return 1;
  }

  const { published, latest, detail } = environment.PUBLISHED_STATE && command !== "check-version"
    ? { published: { true: true, false: false }[environment.PUBLISHED_STATE], latest: environment.PUBLISHED_VERSION }
    : await query();
  if (verbose && detail) {
    console.log(`Version index: ${detail}`);
  }
  if (command === "check-version") {
    setOutput(environment, "published_state", published === undefined ? "unknown" : String(published));
    setOutput(environment, "published_version", latest ?? "");
    return 0;
  }

  const nugetToken = environment.NUGET_TOKEN ?? "";
  const verify = (apiKey) => verifyApiKey({
    packageId,
    publishedVersion: latest,
    apiKey,
    galleryUrl: environment.NUGET_GALLERY_URL || defaultGalleryUrl,
    fetchImpl,
  });
  let trustedAvailable = false;
  if (published !== true && environment.NUGET_USER) {
    if (environment.NUGET_OIDC_KEY) {
      const verification = await verify(environment.NUGET_OIDC_KEY);
      trustedAvailable = verification.valid !== false;
      if (verification.valid === undefined) {
        console.log(`::warning title=NuGet release preflight::Trusted publishing exchanged an OIDC token, but package push scope is unverified (${verification.detail})`);
      } else if (verification.valid === false) {
        console.log(`::warning title=NuGet release preflight::NuGet rejected the trusted publishing key (${verification.detail}). Check the policy's package owner and push scope.`);
      }
    } else {
      console.log("::warning title=NuGet release preflight::Trusted publishing login did not return a key. Check the policy's repository and workflow file and set NUGET_USER to the policy creator's username.");
    }
  }
  let keyValid;
  let keyDetail;
  if (published !== true && nugetToken && !trustedAvailable) {
    const verification = await verify(nugetToken);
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
    trustedAvailable,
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
    console.log(`Publishing ${packageId} ${version} has an available credential: ${result.auth}.`);
  }

  setOutput(environment, "publish_required", String(result.publishRequired));
  setOutput(environment, "auth", result.auth);
  return result.passed ? 0 : 1;
};

if (process.argv[1] && import.meta.url === new URL(`file://${process.argv[1]}`).href) {
  process.exitCode = await run(process.env, fetch, process.argv[2]);
}
