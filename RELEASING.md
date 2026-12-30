# Releasing

Releases use GitHub Actions and [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing). NuGet.org exchanges the workflow's GitHub OIDC token for a temporary API key. No long-lived NuGet API key is stored in GitHub.

## One-time setup

1. In GitHub, create a `release` environment under **Settings → Environments**. Add required reviewers so publishing needs explicit approval.
2. In nuget.org, open **Trusted Publishing** and create a policy with:
   - **Repository Owner:** `ahmadtantowi`
   - **Repository:** `FetchData`
   - **Workflow File:** `release.yml`
   - **Environment:** `release`
3. Select the NuGet owner that owns the `FetchData` package. The workflow's `NuGet/login` step uses the NuGet profile name `ahmadtantowi`; change it if the package owner's profile name differs.
4. After a successful Trusted Publishing release, remove the obsolete `NUGET_API_KEY` GitHub secret and revoke its corresponding API key in nuget.org.

## Publish a release

1. Update `PackageVersion` in `FetchData/FetchData.csproj` and move the release notes in `CHANGELOG.md` from `Unreleased` to the new version through a reviewed pull request. Merge it into `master`.
2. Create and push a matching tag:

   ```bash
   git switch master
   git pull --ff-only origin master
   git tag 0.2.0
   git push origin 0.2.0
   ```

   Replace `0.2.0` with the new package version. Tags use no `v` prefix, matching the existing `0.1.0`, `0.1.1`, and `0.1.2` tags. The workflow rejects tags that do not exactly match `PackageVersion`.

3. Wait for restore, dependency audit, build, tests, and package generation to pass.
4. Approve the `release` environment deployment. The publish job then obtains a temporary NuGet API key and pushes the packaged artifact.

The workflow can also be run manually with **Actions → Release → Run workflow**, using an existing matching tag.

NuGet package versions are immutable. Never move or reuse a release tag; publish a new package version to correct a release.
