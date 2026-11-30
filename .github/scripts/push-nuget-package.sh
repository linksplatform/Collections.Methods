#!/usr/bin/env bash
# Push one package to nuget.org, or skip when the release preflight found the
# version already published. A rejected key only surfaced as a bare
# "403 (The specified API key is invalid, has expired, ...)" line (linksplatform/Interfaces#150);
# this prints what the maintainer has to change instead.
#
# Usage: push-nuget-package.sh <package.nupkg>
# Environment:
#   NUGET_OIDC_KEY     short-lived key from NuGet/login (preferred)
#   NUGET_TOKEN        legacy API key, used only for an authentication fallback
#   NUGET_USER         username configured for trusted publishing, when set
#   PUBLISH_REQUIRED   output of preflight-nuget-release.mjs (default: true)
#   VERBOSE=1 or RUNNER_DEBUG=1 prints diagnostics without credentials
set -euo pipefail

package="${1:?Usage: push-nuget-package.sh <package.nupkg>}"
if [ "${PUBLISH_REQUIRED:-true}" != true ]; then
  echo "$(basename "$package") is already on nuget.org; nothing to publish."
  exit 0
fi
if [ ! -s "$package" ]; then
  echo "::error title=NuGet push failed::$package does not exist"
  exit 1
fi
log="$(mktemp)"
trap 'rm -f "$log"' EXIT

push_package() {
  if [ "${VERBOSE:-}" = 1 ] || [ "${RUNNER_DEBUG:-}" = 1 ]; then
    echo "Pushing $(basename "$package") to nuget.org with duplicate handling enabled."
  fi
  DOTNET_CLI_UI_LANGUAGE=en-US dotnet nuget push "$package" \
    --source https://api.nuget.org/v3/index.json \
    --api-key "$1" \
    --skip-duplicate 2>&1 | tee "$log"
}

auth_rejected() {
  grep -qiE 'Response status code does not indicate success: (401|403)([^[:digit:]]|$)' "$log"
}

if [ -n "${NUGET_OIDC_KEY:-}" ]; then
  if push_package "$NUGET_OIDC_KEY"; then
    exit 0
  fi
  if ! auth_rejected; then
    exit 1
  fi
  workflow_ref=${GITHUB_WORKFLOW_REF:-the release workflow}
  policy_hint="Check the trusted publishing policy's package owner and push scope for ${workflow_ref%@*}."
  if [ -z "${NUGET_TOKEN:-}" ]; then
    echo "::error title=nuget.org rejected the trusted publishing key::$policy_hint Configure NUGET_TOKEN if API-key fallback is needed."
    exit 1
  fi
  echo "::warning title=NuGet authentication fallback::The trusted publishing key was rejected. Trying NUGET_TOKEN. $policy_hint"
elif [ -n "${NUGET_USER:-}" ] && [ -n "${NUGET_TOKEN:-}" ]; then
  echo "::warning title=NuGet authentication fallback::Trusted publishing login did not return a key. Trying NUGET_TOKEN."
fi

if [ -z "${NUGET_TOKEN:-}" ]; then
  echo "::error title=NuGet push failed::No API key. Configure the nuget.org trusted publishing policy and set NUGET_USER to its creator's username, or configure NUGET_TOKEN with push scope for this package."
  exit 1
fi
if push_package "$NUGET_TOKEN"; then
  exit 0
fi

if auth_rejected; then
  echo "::error title=nuget.org rejected NUGET_TOKEN::Create a new key at https://www.nuget.org/account/apikeys with push scope for the package and store it as the NUGET_TOKEN repository secret, or configure trusted publishing (https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) and set NUGET_USER to the policy creator's username."
fi
exit 1
