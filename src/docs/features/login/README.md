# Feature 01 - Login Page

**Navigation:** [Documentation Index](../../README.md) | [Documentation Standard](../../Documentation-Standard.md) | [Master Handoff](../../CgiEnterprise_Master_Handoff_For_Claude.md)

---

## 1. Purpose

This folder documents how we build the login page, one piece at a time. It is the first feature in the new React app. The pieces are built top to bottom, the same order a user sees them on screen.

When this folder is complete, a user opens the app, sees the header, the sign-in form, and the footer, signs in through `POST /api/auth/login`, and lands on the next page.

This folder is a design and build record. Code is written by the owner, one step at a time, after each document is approved.

---

## 2. Page Layout

```
+--------------------------------------------------------------+
| HEADER (Section 1)   brand "CGI"                 [nav later] |
+--------------------------------------------------------------+
|                                                              |
|              MAIN BODY (Sections 3 and 4)                    |
|                                                              |
|              +------------------------------+                |
|              |  Sign in                     |                |
|              |  User name  [__________]     |                |
|              |  Password   [__________]     |                |
|              |  [ Sign in ]                 |                |
|              +------------------------------+                |
|                                                              |
+--------------------------------------------------------------+
| FOOTER (Section 2)   copyright   environment   Report Bug    |
+--------------------------------------------------------------+
```

---

## 3. Documents In This Folder

| # | Document | Covers | Status |
|---|---|---|---|
| 01 | [Navigation Bar](01-Navigation-Bar.md) | Theme tokens, header, mobile menu | Draft, awaiting owner walkthrough |
| 02 | [Footer](02-Footer.md) | Footer bar, environment label, Report Bug | Draft, awaiting owner walkthrough |
| 03 | [Login Form](03-Login-Form.md) | Form fields, validation, sign-in call | Draft, awaiting owner walkthrough |
| 04 | [Login Page Layout](04-Login-Page-Layout.md) | Route, root layout, assembly, end-to-end check | Draft, awaiting owner walkthrough |

Each document is a section. Owners can point to a section number when asking for a change.

---

## 4. Section Map

Use these section names when asking for changes. Each name matches a heading in one of the documents.

| Section | Document | Name |
|---|---|---|
| 1 | 01 | Navigation Bar |
| 1.1 | 01 | Theme tokens |
| 1.2 | 01 | Header layout |
| 1.3 | 01 | Mobile menu |
| 2 | 02 | Footer |
| 3 | 03 | Login Form |
| 4 | 04 | Login Page Layout |

---

## 5. All Files For This Feature

Paths are relative to `src/cgi-enterprise-ui/`. Each file is listed with the document that creates it.

| File | Action | Document |
|---|---|---|
| `src/index.css` | Changed (brand tokens, starter cleanup) | 01 |
| `src/components/ui/sheet.tsx` | Created by `shadcn add sheet` | 01 |
| `src/config/nav-items.ts` | Created | 01 |
| `src/components/layout/site-header.tsx` | Created | 01 |
| `src/components/layout/mobile-nav.tsx` | Created | 01 |
| `src/components/ui/tooltip.tsx` | Created by `shadcn add tooltip` | 02 |
| `src/components/layout/site-footer.tsx` | Created | 02 |
| `src/config/env.ts` | Created (reads `VITE_` variables) | 02 |
| `src/components/ui/form.tsx`, `label.tsx` | Created by `shadcn add form label` | 03 |
| `src/features/login/login-form.tsx` | Created | 03 |
| `src/features/login/use-sign-in.ts` | Created | 03 |
| `src/features/login/login-schema.ts` | Created | 03 |
| `src/features/login/types.ts` | Created | 03 |
| `src/routes/login.tsx` | Created | 04 |
| `src/routes/__root.tsx` | Changed (adds header and footer) | 04 |
| `src/routes/index.tsx` | Changed or removed (see Owner Decisions in 04) | 04 |

Packages added during this feature are listed in each document's Prerequisites and Steps. Each one comes from a shadcn CLI command or an `npm install` command.

---

## 6. Open Decisions

The decisions that block work are listed in the Owner Decisions section of each document. Summary:

| Document | Decision | Needed before |
|---|---|---|
| 01 | Header items shown before sign-in: decided, start empty | Resolved |
| 01 | Font: decided, Source Sans 3 | Resolved |
| 01 | Brand palette: decided, legacy colors | Resolved |
| 01 | Remove starter variables in `index.css`: decided, yes | Resolved |
| 02 | Source of the environment label and bug report link | Section 2 |
| 03 | Validation messages and lockout message wording | Section 3 |
| 04 | Redirect after sign-in | Section 4 |

---

## 7. Status

| Item | State |
|---|---|
| Documents written | 01 to 04: Draft |
| Code written | None. Code starts after owner walkthrough of each document. |
