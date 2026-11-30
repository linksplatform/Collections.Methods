#!/usr/bin/env node

import assert from "node:assert/strict";
import { mkdtempSync, readFileSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import path from "node:path";
import test from "node:test";
import { nuspecPath } from "./pack-cpp-nuget.mjs";
import {
  evaluateRelease,
  fetchPublished,
  readCsproj,
  run,
  verifyApiKey,
  versionIndexUrl,
} from "./preflight-nuget-release.mjs";

const respond = (status, body = {}) => async () => ({
  ok: status >= 200 && status < 300,
  status,
  json: async () => body,
});

test("reads the C# package identity from the project file", () => {
  const csproj = readFileSync(
    new URL("../../csharp/Platform.Collections.Methods/Platform.Collections.Methods.csproj", import.meta.url),
    "utf8",
  );
  const project = readCsproj(csproj);
  assert.equal(project.packageId, "Platform.Collections.Methods");
  assert.match(project.version, /^\d+\.\d+\.\d+$/);
});

test("queries the lower-case flat-container index", () => {
  assert.equal(
    versionIndexUrl("Platform.Collections.Methods.TemplateLibrary"),
    "https://api.nuget.org/v3-flatcontainer/platform.collections.methods.templatelibrary/index.json",
  );
});

test("reads the C++ package identity before building its package", async () => {
  const { calls, fetchImpl } = gallery({
    "GET https://api.nuget.org/v3-flatcontainer/platform.collections.methods.templatelibrary/index.json": [200, { versions: ["0.3.0"] }],
  });
  assert.equal(await run({ NUSPEC: nuspecPath }, fetchImpl, "check-version"), 0);
  assert.equal(calls.length, 1);
});

test("detects published, unpublished, unknown and unreachable packages", async () => {
  const query = (fetchImpl) =>
    fetchPublished({ packageId: "P", version: "1.0.0-Beta", fetchImpl });
  assert.equal((await query(respond(200, { versions: ["1.0.0-beta"] }))).published, true);
  assert.equal((await query(respond(200, { versions: ["0.9.0"] }))).published, false);
  assert.equal((await query(respond(404))).published, false);
  assert.equal((await query(respond(503))).published, undefined);
  assert.equal((await query(respond(200, { versions: "invalid" }))).published, undefined);
  assert.equal(
    (await query(async () => {
      throw new Error("offline");
    })).published,
    undefined,
  );
});

test("skips publishing an existing version without NuGet credentials", () => {
  assert.deepEqual(
    evaluateRelease({ published: true, githubToken: "g", nugetToken: "", nugetUser: "" }),
    { passed: true, publishRequired: false, auth: "none", failures: [], warnings: [] },
  );
});

test("fails before pushing when an unpublished version has no credentials", () => {
  const result = evaluateRelease({ published: false, githubToken: "", nugetToken: "", nugetUser: "" });
  assert.equal(result.passed, false);
  assert.equal(result.publishRequired, true);
  assert.deepEqual(result.failures.length, 2);
  assert.match(result.failures[1], /NUGET_USER .* NUGET_TOKEN/);
});

test("prefers trusted publishing over the long-lived API key", () => {
  const result = evaluateRelease({ published: false, githubToken: "g", nugetToken: "k", trustedAvailable: true });
  assert.equal(result.auth, "trusted-publishing");
  assert.equal(result.passed, true);
});

test("still publishes with --skip-duplicate when nuget.org is unreachable", () => {
  const result = evaluateRelease({ published: undefined, githubToken: "g", nugetToken: "k", nugetUser: "" });
  assert.equal(result.passed, true);
  assert.equal(result.publishRequired, true);
  assert.equal(result.auth, "api-key");
  assert.equal(result.warnings.length, 2);
  assert.match(result.warnings[1], /could not verify the NUGET_TOKEN/);
});

test("says why the API key could not be verified", () => {
  const result = evaluateRelease({
    published: false,
    githubToken: "g",
    nugetToken: "k",
    nugetUser: "",
    keyValid: undefined,
    keyDetail: "no published version exists to check its package scope",
  });
  assert.equal(result.passed, true);
  assert.match(result.warnings[0], /NUGET_TOKEN secret \(no published version exists .*\); the push/);
});

// Answers each request from a "METHOD url" -> [status, body] table and records the calls.
const gallery = (routes) => {
  const calls = [];
  const fetchImpl = async (url, options = {}) => {
    const request = `${options.method ?? "GET"} ${url}`;
    calls.push({ request, key: options.headers?.["X-NuGet-ApiKey"] });
    const route = routes[request];
    if (!route) {
      throw new Error(`unexpected ${request}`);
    }
    return respond(...route)();
  };
  return { calls, fetchImpl };
};
const createUrl = "POST https://www.nuget.org/api/v2/package/create-verification-key/Platform.Collections.Methods";
const verifyUrl = "GET https://www.nuget.org/api/v2/verifykey/Platform.Collections.Methods/0.5.0";

test("verifies the original key and its package glob without publishing", async () => {
  const { calls, fetchImpl } = gallery({
    [verifyUrl]: [200],
  });
  const result = await verifyApiKey({
    packageId: "Platform.Collections.Methods",
    publishedVersion: "0.5.0",
    apiKey: "secret",
    fetchImpl,
  });
  assert.equal(result.valid, true);
  assert.deepEqual(calls, [
    { request: verifyUrl, key: "secret" },
  ]);
});

test("rejects an invalid or expired API key (linksplatform/Interfaces#150)", async () => {
  for (const status of [401, 403]) {
    const { calls, fetchImpl } = gallery({ [verifyUrl]: [status] });
    const result = await verifyApiKey({
      packageId: "Platform.Collections.Methods",
      publishedVersion: "0.5.0",
      apiKey: "expired",
      fetchImpl,
    });
    assert.equal(result.valid, false);
    assert.equal(calls.length, 1);
  }
});

test("rejects an API key that is not scoped to the package", async () => {
  const { fetchImpl } = gallery({
    [verifyUrl]: [403],
  });
  const result = await verifyApiKey({
    packageId: "Platform.Collections.Methods",
    publishedVersion: "0.5.0",
    apiKey: "other-glob",
    fetchImpl,
  });
  assert.equal(result.valid, false);
});

test("does not claim a package scope it cannot check for a package that was never published", async () => {
  const { calls, fetchImpl } = gallery({ [createUrl]: [200, { Key: "one-time" }] });
  const result = await verifyApiKey({ packageId: "Platform.Collections.Methods", apiKey: "k", fetchImpl });
  assert.equal(result.valid, undefined);
  assert.match(result.detail, /no published version/);
  assert.equal(calls.length, 1);
});

test("reports an unknown key state when nuget.org cannot answer", async () => {
  const verify = (fetchImpl) =>
    verifyApiKey({ packageId: "Platform.Collections.Methods", publishedVersion: "0.5.0", apiKey: "k", fetchImpl });
  assert.equal((await verify(gallery({ [verifyUrl]: [503] }).fetchImpl)).valid, undefined);
  assert.equal(
    (await verify(gallery({ [createUrl]: [200, { Key: "one-time" }], [verifyUrl]: [500] }).fetchImpl)).valid,
    undefined,
  );
  assert.equal((await verify(gallery({}).fetchImpl)).valid, undefined);
});

test("fails before pushing when nuget.org rejects NUGET_TOKEN", () => {
  const result = evaluateRelease({
    published: false,
    githubToken: "g",
    nugetToken: "expired",
    nugetUser: "",
    keyValid: false,
  });
  assert.equal(result.passed, false);
  assert.match(result.failures[0], /rejected the NUGET_TOKEN secret/);
});

test("does not verify NUGET_TOKEN when nothing has to be published", async () => {
  const { calls, fetchImpl } = gallery({
    "GET https://api.nuget.org/v3-flatcontainer/platform.collections.methods/index.json": [200, { versions: ["0.5.0"] }],
  });
  const exitCode = await run(
    { PACKAGE_ID: "Platform.Collections.Methods", PACKAGE_VERSION: "0.5.0", GITHUB_TOKEN: "g", NUGET_TOKEN: "expired" },
    fetchImpl,
  );
  assert.equal(exitCode, 0);
  assert.equal(calls.length, 1);
});

test("fails the preflight with an expired NUGET_TOKEN for an unpublished version", async () => {
  const { calls, fetchImpl } = gallery({
    "GET https://api.nuget.org/v3-flatcontainer/platform.collections.methods/index.json": [200, { versions: ["0.4.0", "0.5.0"] }],
    [verifyUrl]: [403],
  });
  const exitCode = await run(
    { PACKAGE_ID: "Platform.Collections.Methods", PACKAGE_VERSION: "0.6.1", GITHUB_TOKEN: "g", NUGET_TOKEN: "expired" },
    fetchImpl,
  );
  assert.equal(exitCode, 1);
  assert.equal(calls.length, 2);
});

test("verifies the package scope against the newest published version", async () => {
  const { calls, fetchImpl } = gallery({
    "GET https://api.nuget.org/v3-flatcontainer/platform.collections.methods/index.json": [200, { versions: ["0.4.0", "0.5.0"] }],
    [verifyUrl]: [200],
  });
  const exitCode = await run(
    { PACKAGE_ID: "Platform.Collections.Methods", PACKAGE_VERSION: "0.6.1", GITHUB_TOKEN: "g", NUGET_TOKEN: "valid" },
    fetchImpl,
  );
  assert.equal(exitCode, 0);
  assert.equal(calls.at(-1).request, verifyUrl);
});

test("writes the decision to GITHUB_OUTPUT", async () => {
  const directory = mkdtempSync(path.join(tmpdir(), "preflight-"));
  const output = path.join(directory, "output");
  try {
    const exitCode = await run(
      {
        PACKAGE_ID: "Platform.Collections.Methods",
        PACKAGE_VERSION: "0.5.0",
        GITHUB_TOKEN: "g",
        GITHUB_OUTPUT: output,
      },
      respond(200, { versions: ["0.5.0"] }),
    );
    assert.equal(exitCode, 0);
    assert.equal(readFileSync(output, "utf8"), "publish_required=false\nauth=none\n");
  } finally {
    rmSync(directory, { recursive: true, force: true });
  }
});

const pendingRelease = {
  PACKAGE_ID: "Platform.Collections.Methods",
  PACKAGE_VERSION: "0.6.1",
  PUBLISHED_STATE: "false",
  PUBLISHED_VERSION: "0.5.0",
  GITHUB_TOKEN: "g",
  NUGET_USER: "policy-creator",
};

test("preflights the short-lived key without using the fallback", async () => {
  const { calls, fetchImpl } = gallery({ [verifyUrl]: [200] });
  assert.equal(await run({ ...pendingRelease, NUGET_OIDC_KEY: "oidc", NUGET_TOKEN: "fallback" }, fetchImpl), 0);
  assert.deepEqual(calls, [{ request: verifyUrl, key: "oidc" }]);
});

test("preflights the fallback when exchange fails or the short-lived key is denied", async () => {
  for (const oidcKey of ["", "oidc"]) {
    const keys = [];
    const fetchImpl = async (_url, options) => {
      const key = options.headers["X-NuGet-ApiKey"];
      keys.push(key);
      return respond(key === "oidc" ? 403 : 200)();
    };
    assert.equal(await run({ ...pendingRelease, NUGET_OIDC_KEY: oidcKey, NUGET_TOKEN: "fallback" }, fetchImpl), 0);
    assert.deepEqual(keys, oidcKey ? ["oidc", "fallback"] : ["fallback"]);
  }
});

test("fails preflight when a configured trusted publisher does not return a key and fallback is missing", async () => {
  const { calls, fetchImpl } = gallery({});
  assert.equal(await run(pendingRelease, fetchImpl), 1);
  assert.deepEqual(calls, []);
});

test("makes the version check available to the workflow before any credentials are used", async () => {
  const directory = mkdtempSync(path.join(tmpdir(), "preflight-"));
  const output = path.join(directory, "output");
  try {
    const { calls, fetchImpl } = gallery({
      "GET https://api.nuget.org/v3-flatcontainer/platform.collections.methods/index.json": [200, { versions: ["0.5.0"] }],
    });
    assert.equal(await run({ ...pendingRelease, GITHUB_OUTPUT: output }, fetchImpl, "check-version"), 0);
    assert.equal(readFileSync(output, "utf8"), "published_state=false\npublished_version=0.5.0\n");
    assert.equal(calls.length, 1);
    assert.equal(calls[0].key, undefined);
  } finally {
    rmSync(directory, { recursive: true, force: true });
  }
});

test("waits for an anonymously downloadable and listed package", async () => {
  const keylessRequests = [];
  let indexRequests = 0;
  let registrationRequests = 0;
  let waits = 0;
  const fetchImpl = async (url, options) => {
    keylessRequests.push(options.headers);
    if (url.includes("/v3-flatcontainer/")) {
      indexRequests += 1;
      return respond(200, { versions: indexRequests === 1 ? ["0.5.0"] : ["0.5.0", "0.6.1"] })();
    }
    assert.match(url, /\/registration5-gz-semver2\/platform\.collections\.methods\/0\.6\.1\.json$/);
    registrationRequests += 1;
    return respond(200, { listed: registrationRequests > 1 })();
  };
  assert.equal(await run(pendingRelease, fetchImpl, "wait-for-package", async () => { waits += 1; }), 0);
  assert.equal(waits, 2);
  assert.equal(indexRequests, 3);
  assert.equal(registrationRequests, 2);
  assert.ok(keylessRequests.every((headers) => headers === undefined));
});

test("fails when the public registry still has no listed package after the polling budget", async () => {
  let waits = 0;
  assert.equal(await run(pendingRelease, respond(404), "wait-for-package", async () => { waits += 1; }), 1);
  assert.equal(waits, 30);
});
