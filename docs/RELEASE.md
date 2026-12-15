# Release process

Use [the prepared release notes](RELEASE-NOTES-1.0.0.md) for the GitHub release body. Leave the changelog marked `Unreleased` until the actual release date is known.

## First push

Create an empty [GitHub repository](https://github.com/mohamm4dx/SilverBullet.Extras/) and use `main` as the default branch for the documentation links. From a **new** extracted source tree, after reviewing licensing and checking for secrets:

```sh
git init -b main
git remote add origin https://github.com/mohamm4dx/SilverBullet.Extras/
git add .
git diff --cached --stat
git commit -m "Prepare SilverBullet.Extras 1.0.0"
git push -u origin main
```

For an existing clone, inspect `git remote -v` instead of reinitializing it. Enable private vulnerability reporting and review [Actions](https://github.com/mohamm4dx/SilverBullet.Extras/actions) before tagging.

## Publish

1. Verify ownership and licensing of all source files and confirm MIT and the authors field. Check the exact package ID on nuget.org again. Search availability does not grant ownership. Use a distinctive owner prefix if necessary and update the installation commands.
2. Review Windows and Ubuntu CI, including both assembly checks. Review changes to persisted JSON. Confirm the version in `src/SilverBullet.Extras.csproj` and date the changelog.
3. Run the README build locally. Inspect the `.nupkg` metadata, framework dependency groups, README, LICENSE and icon. Confirm the `.snupkg` contains both PDBs. Smoke-test an installation from a local feed before publishing. The benchmark workflow is manual and not a release gate.
4. Create a protected GitHub environment `nuget`, require reviewer approval and add `NUGET_API_KEY` scoped to the package. Do not commit credentials. Restrict release creation and protect version tags.
5. [Publish a non-prerelease GitHub release](https://github.com/mohamm4dx/SilverBullet.Extras/releases/new) from the reviewed commit with tag `v1.0.0`. Publishing the release triggers the NuGet job, not merely pushing the tag. The job checks tag/version equality, rebuilds, retests, uploads Actions artifacts and pushes to nuget.org. Attach artifacts to the GitHub release manually if desired.
6. Check indexing, symbol availability and clean-project installation. Never reuse a published version; unlist broken releases and issue a patch.
