**Navigation:** [Documentation Index](../../README.md) | [Documentation Standard](../../Documentation-Standard.md) | [Login Feature](README.md) | Previous: [04 Login API](04-Login-API.md) | Next: planned (next feature)

| Field | Value |
|---|---|
| Document | 05 Login Task List |
| Scope | An ordered list of small tasks that build the login feature, from start to finish. Each task says what to read, what to do, how to know it is done, and what it teaches. |
| Out of scope | The detailed steps. Those live in 03 and 04. This list points to them. |
| Status | Draft, awaiting owner walkthrough |

---

## 1. Purpose

You finish the login feature by completing the tasks below in order. Each task is small enough to finish in one sitting. Do not start a task until the one before it is done and its "Done when" check passes.

### Files created or changed

This document creates no code. The tasks change the files listed in 03 and 04.

---

## 2. How To Use This List

1. Work on one task at a time. Open the task's "Read first" docs before you touch code.
2. Do the steps in the referenced doc. Do not improvise beyond them. If a step is unclear, stop and ask.
3. Run the "Done when" check. If it fails, fix it before moving on.
4. Run the "Done when" check. If it fails, fix it before moving on.
5. Commit the task's changes with a message that names the task ID (for example, "T4: change sign-in contract"). Do not start the next task with uncommitted work.
6. Tick the box in the tracker (Section 3).
7. Read the "Learn" note. It maps the React or tooling idea to a .NET idea you already know.

Rule of thumb: one task per session. If a task takes more than one session, that is fine. Stop at a task boundary, not in the middle of one.

---

## 3. Tracker

| Done | ID | Task | Phase |
|---|---|---|---|
| [ ] | T0 | Owner walks through docs 03 and 04 | Gate |
| [ ] | T1 | Check the toolchain and run both apps | Setup |
| [ ] | T2 | Confirm the baseline builds and tests pass | Setup |
| [ ] | T3 | Add sign-in status types (04, Step 1) | Backend |
| [ ] | T4 | Change the sign-in contract end to end (04, Step 2) | Backend |
| [ ] | T5 | Add the lockout test (04, Step 3) | Backend |
| [ ] | T6 | Verify and commit the backend | Backend |
| [ ] | T7 | Verify the API with curl | Backend |
| [ ] | T8 | Add shadcn field and label components, and form libraries | Frontend |
| [ ] | T9 | Define the form types | Frontend |
| [ ] | T10 | Define the validation rules | Frontend |
| [ ] | T11 | Write the sign-in call | Frontend |
| [ ] | T12 | Build the login form | Frontend |
| [ ] | T13 | Split the layout into a pathless shell | Frontend |
| [ ] | T14 | Add the standalone login route | Frontend |
| [ ] | T15 | Verify the login page in the browser | Frontend |
| [ ] | T16 | Close out the docs and checklists | Close |

---

## 4. Tasks

### T0. Owner walks through docs 03 and 04

- **Read first:** [README](README.md), [03 Login Form](03-Login-Form.md), [04 Login API](04-Login-API.md), [Documentation Standard](../../Documentation-Standard.md).
- **Do:** Review each section. Answer any open question, one at a time. Ask for changes to the docs, not to the code.
- **Done when:** Both docs say "Complete" or the owner has approved them in writing. Open owner decisions are recorded in the docs.
- **Learn:** A spec you can review is the cheapest way to avoid rework. The same habit applies to tickets.
- **Blocks:** Everything below.

### T1. Check the toolchain and run both apps

- **Read first:** The setup docs in `src/docs/setup/`, especially 01 (Environment) and 05 (Foundation Validation).
- **Do:** Run the version checks in each setup doc's prerequisites. Start the API, then the UI. Open the UI in a browser.
- **Done when:** The API responds on its dev URL, and the UI home page loads with the header and footer.
- **Learn:** The UI calls `/api` through a Vite proxy (`vite.config.ts`). In .NET terms, the dev server plays the role of a reverse proxy in front of Kestrel.

### T2. Confirm the baseline builds and tests pass

- **Read first:** Setup 05 (Foundation Validation).
- **Do:** Run the .NET build and tests from the solution folder. Run the UI build and lint scripts listed in `package.json`.
- **Done when:** All commands exit with success before you change any code. Write down any failures and stop. Do not continue on a broken baseline.
- **Learn:** A known-good baseline makes every later failure easy to trace to your change.

### T3. Add sign-in status types

- **Read first:** [04 Login API](04-Login-API.md), Step 1.
- **Do:** Follow 04, Step 1. Create `SignInStatus.cs` and `SignInAttemptResult.cs`. Nothing else changes.
- **Done when:** `dotnet build` succeeds for the whole solution and `dotnet test` still passes. Commit with a message naming T3.
- **Learn:** An `enum` is like a closed set of named constants, similar to a C# enum. A `record` is an immutable data class, similar to a positional C# record.

### T4. Change the sign-in contract end to end

- **Read first:** 04, Step 2.
- **Do:** Follow 04, Step 2. It changes the gateway, use case, controller, fakes, and the two existing tests in each of `AuthControllerTests.cs` and `AuthUseCaseTests.cs`. These files depend on each other, so do them in one pass.
- **Done when:** `dotnet build` and `dotnet test` both pass. Commit with a message naming T4.
- **Learn:** This is the adapter pattern. The Infrastructure layer translates ASP.NET Identity's types into the Application's own types, so Application code does not depend on Identity.

### T5. Add the lockout test

- **Read first:** 04, Step 3.
- **Do:** Follow 04, Step 3. Add `Login_Returns423WithRetryAfter_WhenAccountIsLockedOut` to `AuthControllerTests.cs`.
- **Done when:** `dotnet test` passes, including the new test. Commit with a message naming T5.
- **Learn:** A test that covers a new branch is how you prove the branch works. Write it before you trust the code.

### T6. Verify and commit the backend

- **Read first:** 04, Section 5 (Verification).
- **Do:** Run `dotnet build` and `dotnet test` once more from the solution folder. Check that the controller and gateway code matches 04, Step 2.
- **Done when:** Both commands pass with no warnings from the login files. Commit any leftover changes with a message naming T6.
- **Learn:** A final full run catches anything a single-project build missed.

### T7. Verify the API with curl

- **Read first:** 04, Section 5 (Verification).
- **Do:** Run each curl command in 04, Section 5 against the running API. Check each status code. Each failed sign-in counts toward lockout (5 attempts locks the account for 5 minutes). Use a test account for these checks, or wait 5 minutes before T15 so the lockout check starts clean.
- **Done when:** Each command returns the expected status and body in 04.
- **Learn:** curl is a fast way to test an endpoint without a UI, similar to an HTTP file in Visual Studio.

### T8. Add shadcn field and label components, and form libraries

- **Read first:** 03, Step 1.
- **Do:** Run the commands in 03, Step 1. Check the generated files in `src/components/ui/`.
- **Done when:** `field.tsx` and `label.tsx` exist. `package.json` lists `react-hook-form`, `zod`, and `@hookform/resolvers`. The UI build still passes.
- **Learn:** shadcn copies component source into your repo. You own that code, unlike a NuGet package.

### T9. Define the form types

- **Read first:** 03, Step 2.
- **Do:** Create the types file exactly as in 03, Step 2.
- **Done when:** The UI builds and the types compile.
- **Learn:** TypeScript types are compile-time only. They do not exist at runtime, which is different from a C# class.

### T10. Define the validation rules

- **Read first:** 03, Step 3.
- **Do:** Create the zod schema from 03, Step 3. Use the messages the doc gives.
- **Done when:** The UI builds. The schema rejects an empty user name and an empty password when you test it in a small check.
- **Learn:** zod is a runtime validator. It plays the role of Data Annotations, but runs in the browser.

### T11. Write the sign-in call

- **Read first:** 03, Step 4. Also read [TanStack Query mutations](https://tanstack.com/query/latest/docs/framework/react/guides/mutations) (short).
- **Do:** Create the `useSignIn` mutation and the `SignInError` type from 03, Step 4. `QueryClientProvider` already exists in `main.tsx`.
- **Done when:** The UI builds.
- **Learn:** A mutation is a function that changes server state, like a POST. A hook is a function that uses React state or context. This one calls the API and tracks pending and error state.

### T12. Build the login form

- **Read first:** 03, Step 5.
- **Do:** Create the form component from 03, Step 5. Disable the button while the request is pending.
- **Done when:** The form renders. Empty submit shows validation messages. The button is disabled while a request is pending. The form uses theme tokens only (no hard-coded colors) and looks right in the `cgi` and `cgi-dark` themes.
- **Learn:** React Hook Form manages field state, so you do not wire every input by hand. Think of it as the form equivalent of model binding.

### T13. Split the layout into a pathless shell

- **Read first:** 03, Step 6.
- **Do:** Follow 03, Step 6 exactly. Create the `_shell/` folder, create `_shell.tsx`, move `index.tsx` into `_shell/`, and trim `__root.tsx`.
- **Done when:** The home page still shows the header and footer. The UI builds.
- **Learn:** A pathless layout route wraps child routes without adding a URL segment. It is like a shared layout in ASP.NET Razor (`_Layout.cshtml`), but chosen per route.

### T14. Add the standalone login route

- **Read first:** 03, Step 7.
- **Do:** Create `routes/login.tsx` from 03, Step 7. The login page must not use the shell.
- **Done when:** `/login` shows the form with no header or footer. `/` still shows the shell.
- **Learn:** Route files define the URL tree. TanStack Router generates the route tree from these files.

### T15. Verify the login page in the browser

- **Read first:** 03, Section 5 (Verification) and Section 6 (Troubleshooting).
- **Do:** Run each check in 03, Section 5. Sign in with a valid user, an invalid user, and a locked-out user (after 5 failures).
- **Done when:** Each case shows the behavior listed in 03 and 04. Success redirects to `/`. Lockout shows the wait time.
- **Learn:** Testing the failure paths is where most of the real learning happens.

### T16. Close out the docs and checklists

- **Read first:** [Documentation Standard](../../Documentation-Standard.md), Section 3 (status values).
- **Do:** Tick the completion checklists in 03 and 04. Update the status rows in the README and the docs index. Update this tracker.
- **Done when:** Every checklist item is ticked, and the status is "Complete" only after the owner's walkthrough.
- **Learn:** A feature is done when its docs match the running code. That is the standard you are holding every future feature to.

---

## 5. Owner Decisions

No new decisions. Open decisions for this feature are in [README](README.md), Section 6.

---

## 6. Source Control

Commit this file with the login docs. Do not commit `.env.local` or any secrets created during setup.

---

## 7. Completion Checklist

- [ ] Every task in Section 3 is ticked.
- [ ] Each task's "Done when" check passed when it was ticked.
- [ ] Docs 03 and 04 are updated to "Complete" after the owner walkthrough.
