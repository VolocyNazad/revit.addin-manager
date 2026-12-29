# Branching policy

Paths mentioned in this policy are relative to the repository root unless a Markdown link specifies otherwise.

Read when: creating a branch, merging it, tagging a release, or changing branch protection.

The repository follows [Git Flow](https://nvie.com/posts/a-successful-git-branching-model/).
`main` always reflects the released product state and any immediately published repository
maintenance, `dev` integrates the changes for the next release, and every other branch is
short-lived. Branch names, base branches and merge targets are a contract: the publish
workflows, the tag-based versioning and the changelog policy depend on them.

Where a repository still names its main branch `master`, read `main` as that branch.
The integration branch is always `dev`.

## Branches

| Branch | Created from | Merged into | Lifetime | Purpose |
| --- | --- | --- | --- | --- |
| `main` | - | - | permanent | Released product state plus immediately published repository maintenance; product releases are tagged on their merge commits. |
| `dev` | `main` | - | permanent | Integration branch: the state of the next release. |
| `feature/<ticket>-<slug>` | `dev` | `dev` | days | New behaviour. |
| `fix/<ticket>-<slug>` | `dev` | `dev` | days | Defect that is not urgent in production. |
| `chore/<slug>` | `dev` (or `main` for a repository-wide process or documentation change that must reach `main` first) | `dev` (or `main`, then back into `dev`) | days | Maintenance that changes neither product behaviour nor in-app text: tooling, CI, documentation, wiki, policy and dependency bumps. |
| `release/<version>` | `dev` | `main` and `dev` | hours | Release preparation: changelog, final fixes. |
| `hotfix/<version>` | `main` | `main` and `dev` | hours | Urgent production defect. |

`<ticket>` is the issue number when the repository has an issue tracker and is omitted
otherwise. `<slug>` is a short lowercase kebab-case description, for example
`feature/123-parameter-dependency-creator`, `fix/207-null-selection` or
`chore/ci-action-pins`. No other prefixes (`bugfix/`, `topic/`, `wip/`): review and
tooling expect the seven branch kinds above.

A documentation-only change — `README.md`, a policy or guide under `docs/`, or a page in
`wiki/` — is repository maintenance and normally uses a `chore/<slug>` branch cut from
`dev` and merged into `dev`. Its commits use the `docs` type as the
[commit message policy](commits.md) requires.

A repository-wide process or documentation change that must reach `main` before the next
release — for example a policy, pull-request template, branch contract, release workflow or
wiki publication — is a `chore/<slug>` branch cut from `main`. It is merged into `main` by
a pull request with a merge commit, then back-merged into `dev` with a pull request from
`main`, so both permanent branches carry the change and newer `dev` rules are not rolled
back. It is not a release: it carries no release tag and no changelog fragment unless it
changes user-visible product behaviour.

`main` and `dev` are permanent; every other branch is deleted after it is merged,
locally and on the remote.

## Rules

- Never commit to `main` or `dev` directly. Both branches are protected: a change
  arrives only through a pull request that passes review and CI.
- Merge with a merge commit (`--no-ff`), not with squash or rebase. The merge commit
  keeps the branch as one unit, so `git revert -m 1 <merge>` reverts the whole change.
  In the GitHub interface choose **Create a merge commit**.
- Keep one topic per branch. A branch that grows into a second unrelated change is
  split before review.
- Update a branch by merging its target branch into it. Do not rebase a branch that has
  been pushed and reviewed, and never force-push `main` or `dev`.
- Commit messages follow Conventional Commits, as described in the
  [commit message policy](commits.md).
- `dev` stays buildable. A change that breaks the build or the tests is fixed or
  reverted immediately, not at the end of the release.
- Update [CHANGELOG.md](../../CHANGELOG.md) as the [changelog policy](changelog.md)
  requires, in the same branch as the change.

## Feature and fix branches

```powershell
git switch dev
git pull --ff-only
git switch -c feature/123-parameter-dependency-creator
# work and commit
git push -u origin feature/123-parameter-dependency-creator
```

Open a pull request into `dev` and merge it with a merge commit. Then delete the branch:

```powershell
git branch -d feature/123-parameter-dependency-creator
git push origin --delete feature/123-parameter-dependency-creator
```

`fix/` and `chore/` branches targeted at `dev` work the same way and differ only in intent.

## Main-based maintenance branches

A repository-wide process or documentation change that must reach `main` before the next
release uses a `chore/<slug>` branch cut from `main`:

1. Create `chore/<slug>` from `main`.
2. Make the policy, template, workflow, documentation or wiki change. Do not add a product
   changelog fragment unless the change affects user-visible product behaviour.
3. Open a pull request into `main` and merge it with a merge commit. Do not create a release
   tag for this merge; a push to `main` still triggers the wiki publication when the change
   touches `wiki/`.
4. Back-merge `main` into `dev` with a pull request from `main` (template
   `main-to-dev.md`), resolving conflicts in favour of newer `dev` text where it supersedes
   `main`. Without this step the next release would roll the change back.
5. Delete the branch.

## Release branches

A release branch is cut when `dev` contains everything that should ship.

1. Create `release/<version>` from `dev`.
2. Prepare the release in it: compose the changelog section and commit it, as described
   in the [changelog policy](changelog.md). Only fixes are
   allowed here; new features wait for the next release.
3. Open a pull request into `main` and merge it with a merge commit.
4. Tag the merge commit on `main` with the release version and push the tag. The publish
   workflow requires exactly one stable tag on the selected commit and refuses to run
   without it; the tag format is the one the repository already uses.
5. Merge `release/<version>` back into `dev`, so the release fixes are not lost, then
   delete the branch.

## Hotfix branches

Besides a main-based maintenance branch, a hotfix is the only way to change `main` outside
a release. The branch lives minutes, but it keeps the fix traceable, revertable and present
in the next release.

1. Create `hotfix/<version>` from `main`.
2. Fix the defect and compose the changelog entry.
3. Open a pull request into `main`, merge it, tag the merge commit, publish.
4. Merge the branch into `dev` as well. Without this step the next release silently
   drops the fix or reintroduces the defect when `dev` is merged into `main`.
5. Delete the branch.

If a release branch is still open, merge the hotfix into it instead of `dev`; the fix
reaches `dev` when the release is finished.

## Protected branches

`main` and `dev` are protected in the repository settings:

- no direct pushes, no force-push, no deletion;
- a pull request with at least one approval is required;
- the `CI gate` job of the `build-and-test` workflow and the `repository-policy` workflow must
  pass; a documentation-only pull request keeps `CI gate` green while its Windows jobs are skipped;
- only maintainers merge into `main`.

Release and hotfix pull requests keep the same checks but may use a single reviewer, so
the urgent path stays short. Main-based maintenance pull requests into `main` keep the
same checks and also use the pull request into `dev` to align the permanent branches.

## Adopting the policy

A repository that has only `main` gets its integration branch once:

```powershell
git switch main
git pull --ff-only
git switch -c dev
git push -u origin dev
```

Then protect both branches as described above.
