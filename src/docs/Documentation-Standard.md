# Documentation Standard

**Navigation:** [Documentation Index](README.md) | [Master Handoff](CgiEnterprise_Master_Handoff_For_Claude.md)

This standard applies to every setup, architecture, and module document in this repository. Follow it when writing or revising any document. The owner should not have to ask for these elements.

---

## 1. Goals

- A reader can follow the document from top to bottom on a clean machine.
- Every step says what changes, why, how, and what the reader should see.
- Nothing is changed silently. Overwrites, deletions, and tool prompts are called out before they happen.
- Claims are verified or marked as unverified. Guesses are not written as facts.

---

## 2. File Naming And Location

- Setup documents: `src/docs/setup/NN-Short-Name.md` (two-digit number, hyphenated name).
- Documents are listed in `src/docs/README.md` in the same change that creates or changes them.
- Each document links to the index, the previous document, and the next document (or "planned").

---

## 3. Required Header

Every document starts with:

1. A navigation line with links to the index, this standard, and the previous and next documents.
2. A table with Document, Scope, Out of scope, and Status.

Status values: `Draft`, `Draft, awaiting owner walkthrough`, `Complete`. A document becomes `Complete` only after the owner walks through it and the commands have been run on the target machine.

---

## 4. Required Sections (in this order)

| # | Section | Content |
|---|---|---|
| 1 | Purpose | What the reader ends with. A table of every file created or changed, with the step that changes it. |
| 2 | Concepts or Why These Choices | Table of each choice and its reason. For .NET-to-React work, map the unfamiliar concept to the one the owner already knows. |
| 3 | Prerequisites | Tools and versions, with a command to check each one. |
| 4+ | Steps | One subsection per step, using the step format in section 5. |
| N-2 | Verification | Commands and the expected result of each. |
| N-1 | Troubleshooting | Symptom, likely cause, fix. |
| N | Owner Decisions | Each choice that the owner must make, with the options and the step that needs it. |
| N+1 | Source Control | Which files to commit, which to ignore, and why. |
| N+2 | Completion Checklist | Checkbox list that matches the steps. |

---

## 5. Step Format

Every step uses these labels, in this order:

- **What this step does:** the action, in one or two sentences.
- **Files changed:** each file, with "created", "changed", "replaced", or "deleted". Say what is not changed when that matters.
- **Why:** the reason for the step, in one or two sentences.
- **How:** the exact commands or edits, in order.
- **Expected result:** what the reader should see or check.
- **Result:** the state of the project after the step, in plain terms.

Rules for steps:

- If a tool or command will overwrite or delete a file, say so before the command, and say what the file contained.
- If a tool prompt differs from the document, the reader stops and asks the owner. The document must say so.
- If a choice belongs to the owner, put it in Owner Decisions and reference it from the step. Do not choose silently.
- If a claim has not been checked on the target machine, label it "not yet verified" and say how to check it.

---

## 6. Writing Style

- Plain language. Short sentences. One idea per sentence.
- Define each term the first time it appears.
- Explain the reason before the command, not after.
- No filler, no recaps of earlier sections, no repeated explanations. Link to the earlier section instead.
- Do not include secrets, passwords, or connection strings with credentials.

---

## 7. Index And Status Updates

When a document is added, renamed, or changes status, update `src/docs/README.md` in the same change.

---

## 8. Working Agreement (Pair Programming)

This agreement applies during setup. The owner makes every code change and runs every command that changes the machine or the repo, unless the owner explicitly asks the agent to do it.

- **Documents first.** The agent writes and maintains the implementation documents. The owner implements the steps and reports results.
- **Scope is the request.** When the owner asks for one change, make only that change. Do not change other files, do not run builds or package commands to "check" things, and do not start the next step on your own.
- **Explain, don't act.** When something fails, explain the cause and write the exact fix into the document. Show the owner how to apply it. Do not apply it to code or config.
- **No questions about code scope.** Do not use ask_user to request permission to change code. Documentation updates need no permission.
- **No code without approval.** The agent does not edit code or config files unless the owner says so in that message. Proposing a change is allowed. Making it is not.
- **Read-only checks are allowed.** Reading files, git status, and diagnostic commands that change nothing are fine.
- **One question at a time.** Ask one clear question, with choices when possible.
- **Short answers.** Lead with the answer or the next action. Avoid recaps.
- **Stop when told.** If the owner says stop or wait, make no changes and no tool calls until the next instruction.
- **Own mistakes.** Say what went wrong and what will change, in one or two sentences.
- **Keep the chat lean.** Point to file paths and log lines instead of pasting large output.
- **Session handoff.** At the end of a work session, the agent writes a short handoff (current step, verified results, open items) in the session folder. A new chat starts by reading this standard and the latest handoff.

