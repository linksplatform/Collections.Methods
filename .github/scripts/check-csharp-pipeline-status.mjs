#!/usr/bin/env node

const allJobNames = [
  "test",
  "coverage",
  "treeValidation",
  "releasePreflight",
  "pushNuGetPackageToGitHubPackageRegistry",
  "pushToNuget",
  "publishRelease",
  "findChangedCsFiles",
  "generatePdfWithCode",
  "buildDocumentation",
  "publishDocumentation",
  "deployDocumentation",
];

export const evaluatePipeline = ({ csharpChanged, eventName, documentationChanged, releaseExpected, needs }) => {
  const required = new Set(["findChangedCsFiles"]);
  if (csharpChanged) {
    required.add("test");
    required.add("coverage");
    required.add("treeValidation");
  }

  if (documentationChanged) {
    required.add("generatePdfWithCode");
    required.add("buildDocumentation");
    required.add("publishDocumentation");
    if (eventName === "push") {
      required.add("deployDocumentation");
    }
  }

  if (releaseExpected) {
    required.add("releasePreflight");
    required.add("pushNuGetPackageToGitHubPackageRegistry");
    required.add("pushToNuget");
    required.add("publishRelease");
  }

  const failures = [];
  for (const name of allJobNames) {
    const result = needs[name]?.result;
    if (!result) {
      failures.push(`${name}: result is missing`);
    } else if (required.has(name) && result !== "success") {
      failures.push(`${name}: required job finished with ${result}`);
    } else if (!required.has(name) && result !== "skipped") {
      failures.push(`${name}: expected a skip, job finished with ${result}`);
    }
  }

  return { passed: failures.length === 0, failures };
};

export const run = (environment = process.env) => {
  if ([environment.CSHARP_CHANGED, environment.DOCUMENTATION_CHANGED, environment.RELEASE_EXPECTED]
    .some((value) => value !== "true" && value !== "false")) {
    console.error("::error title=C# pipeline status invalid::The CI plan did not provide every job selection.");
    return 1;
  }
  let needs;
  try {
    needs = JSON.parse(environment.NEEDS_JSON ?? "");
  } catch (error) {
    console.error(`::error title=C# pipeline status invalid::${error.message}`);
    return 1;
  }

  const result = evaluatePipeline({
    csharpChanged: environment.CSHARP_CHANGED === "true",
    eventName: environment.EVENT_NAME ?? "",
    documentationChanged: environment.DOCUMENTATION_CHANGED === "true",
    releaseExpected: environment.RELEASE_EXPECTED === "true",
    needs,
  });

  for (const failure of result.failures) {
    console.error(`::error title=C# pipeline failed::${failure}`);
  }
  if (result.passed) {
    console.log("Every selected C# pipeline job succeeded.");
  }
  return result.passed ? 0 : 1;
};

if (process.argv[1] && import.meta.url === new URL(`file://${process.argv[1]}`).href) {
  process.exitCode = run();
}
