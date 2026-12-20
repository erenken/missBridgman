# Miss Bridgman contributor guide

Keep the public site and API in MissBridgman.Web. Keep storage credentials and administrator
passwords out of the repository.

## Verification

Run `dotnet build MissBridgman.slnx -c Release -warnaserror` and
`dotnet test MissBridgman.slnx -c Release --no-build`. Validate infra/main.bicep separately. The
main workflow publishes the web app to Azure.

## Pull requests

Use a branch named `work/<description>` and target `main`. Dependabot may use its own branches. Keep
documentation and tests with the change. Run
`npx --yes markdownlint-cli2@0.25.0 "**/*.md" ".github/**/*.md"` before submitting. Wait for all
required checks and resolve review conversations. Leave merges, tags and production releases to the
maintainer and configured automation.
