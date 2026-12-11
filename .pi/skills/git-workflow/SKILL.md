---
name: git-workflow
description: Manage the project's Git workflow, including branch preparation, change validation, commits, pushes and Pull Requests. Use whenever a task involves Git operations or preparing work for integration.
---

# Git Workflow

## Purpose

Follow a consistent and safe Git workflow for all development tasks in this repository.

Automate repetitive Git operations while keeping the user in control of commits, publishing branches and merging Pull Requests.

## Branch Strategy

- `main` contains stable, release-ready versions.
- `dev` is the integration branch.
- Feature and fix branches must originate from `dev`.
- Feature branches follow `feature/<name>`.
- Fix branches follow `fix/<name>`.
- Feature and fix branches are merged into `dev` through Pull Requests.
- Releases are merged from `dev` into `main` through Pull Requests.
- Never commit directly to `main` or `dev`.
- Never merge a Pull Request without explicit user approval.
- Never change the repository's default branch without explicit approval.

## Starting a Task

Before modifying files:

1. Check the current branch and working tree.
2. Identify existing changes that do not belong to the current task.
3. Preserve unrelated modifications and untracked files.
4. Consult the task's Issue and approved implementation plan when available.
5. Ensure the task is being developed on an appropriate feature or fix branch originating from `dev`.

Do not discard, overwrite, reset, stash or include unrelated user changes without explicit approval.

If the current branch is incorrect, explain the situation and propose the appropriate action before switching branches or creating another one.

## Before Committing

After implementation and independent review:

1. Run the relevant tests and build.
2. Inspect `git status`.
3. Inspect the complete diff against the task's base branch.
4. Check for accidental changes, generated files, secrets, credentials and unrelated modifications.
5. Run `git diff --check`.
6. Stage only files that belong to the current task.
7. Inspect the staged diff using `git diff --cached`.

Never use `git add .` or `git add -A` as a substitute for reviewing and selecting files.

Never stage:
- `.env` files or credentials.
- IDE-specific user settings unless explicitly required.
- Unrelated modifications.
- Temporary files, build outputs or generated artifacts that should not be versioned.

If unrelated changes cannot be confidently separated, stop and ask the user.

## Commit Authorization

- Prepare the proposed commit message using Conventional Commits.
- Present the staged files, a concise summary and the proposed commit message to the user.
- Do not create a commit until the user explicitly authorizes it.
- After authorization, commit only the reviewed staged changes.
- Never amend, rewrite or delete existing commits without explicit approval.

## Push Authorization

- Never push automatically.
- Before pushing, verify the current branch and its upstream.
- Present the commits that will be published.
- Ask for explicit user authorization.
- Push only the intended feature or fix branch.
- Never force-push unless explicitly authorized.

## Pull Requests

A Pull Request may be prepared only after the branch has been pushed and the user has authorized its creation.

Before creating it:

1. Verify the source branch and target branch.
2. Feature and fix branches must target `dev`.
3. Include the relevant Issue using `Closes #<number>` when appropriate.
4. Summarize the objective, implementation, tests and relevant decisions.
5. Report known limitations or outstanding issues.
6. Verify that no unrelated changes are included.

Use GitHub CLI (`gh`) when available.

Creating a Pull Request requires explicit user authorization.

Never approve or merge a Pull Request on behalf of the user.

## Pull Request Review

When reviewing a Pull Request:

- Inspect the complete diff.
- Check architecture, project conventions and the approved implementation plan.
- Verify build and test results.
- Address review findings before requesting another review.
- Do not claim that a review or test passed unless it was actually executed.

The user makes the final decision to merge.

## Reporting

After Git operations, provide a concise report containing:

- Current branch.
- Commits created, if any.
- Files included in the commit.
- Push status.
- Pull Request URL and target branch, if created.
- Build and test results.
- Any outstanding issues.

Keep explanations concise. Explain each command's purpose when asking the user to execute commands manually.

## General Rules

- Prefer safe, explicit Git commands.
- Never use destructive commands to clean up a working tree without approval.
- Never assume all changes belong to the current task.
- Never bypass repository rules or branch protection.
- Do not perform additional Git operations beyond the user's authorization.
- If an operation could overwrite user work, change shared history or integrate code, stop and ask first.
