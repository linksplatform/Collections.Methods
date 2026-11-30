# NuGet scoped key evidence

Both release workflows reached NuGet, which rejected the configured API key.
The response does not distinguish an expired key from a key that lacks push
permission for the package. GitHub's secret metadata confirms the name and
last update date. The package owner can check the actual scope on NuGet.org.
[C# preflight log][csharp] · [C++ preflight log][cpp]

The repository uses one `NUGET_TOKEN` fallback. To replace it, a NuGet owner
can create a key for pushing new versions of both
`Platform.Collections.Methods` and `Platform.Collections.Methods.TemplateLibrary`
and store it in the GitHub repository's Actions secrets as `NUGET_TOKEN`.
The owner can also configure trusted publishing for each workflow and set
`NUGET_USER` to the NuGet username that created the policies.
[Repository release instructions][releasing]

See NuGet's [scoped API key guide][scoped-keys] for the supported package
selection, scope and expiry settings. The [source revision][nuget-source]
records the guidance reviewed during the investigation.

[csharp]: https://github.com/linksplatform/Collections.Methods/actions/runs/46367078629/job/141675147224
[cpp]: https://github.com/linksplatform/Collections.Methods/actions/runs/46367078652/job/141675147009
[releasing]: ../../../../../../../README.md#releasing
[scoped-keys]: https://learn.microsoft.com/en-us/nuget/nuget-org/scoped-api-keys
[nuget-source]: https://github.com/NuGet/docs.microsoft.com-nuget/blob/c6340daf6b80475dc1eedddd5363cc323ac25479/docs/nuget-org/scoped-api-keys.md
