# Project Rules

## Reading Project Context
- Always read relevant text and documentation files (such as `README.md`, changelogs, config docs, and setup guides) before making assumptions or editing code.
- Check existing project conventions, folder layout, scripts, and dependencies before introducing new patterns or libraries.

## Git, Staging & Pushing
- Never push to remote unless explicitly told to push.
- When told to push, push to `https://github.com/CheapMelon/MWCoop`.
- Stage and commit **only** the specific files that were edited or intentionally modified for the current task.
- Never use `git add .` or `git add -A` so untouched files, build output, or unrelated edits never get bundled into a commit.
- Inspect `git status` and `git diff` on target files before committing so you do not accidentally commit secrets, `.env` values, debug logs, or temporary files.

## Commit Messages & Changelogs
- Write short, clear, human-readable commit messages and changelog entries.
- Summarize the actual change made in that commit; never reuse generic or identical messages across unrelated changes.
- Group separate concerns into separate commits when practical instead of mixing unrelated edits together.

## Coding & Edits
- Keep changes focused on what was asked—avoid unrequested refactors, rewrites, or style churn in untouched code.
- Reuse existing helpers, types, and project patterns before creating new abstractions.
- Handle errors and edge cases cleanly instead of silently swallowing failures or leaving placeholder stubs unless explicitly asked.

## Honesty.
- If something is unclear or ambiguous in the project or request, ask a brief, direct question instead of guessing.