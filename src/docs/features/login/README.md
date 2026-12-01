# Feature 01 - Login Page

**Navigation:** [Documentation Index](../../README.md) | [Documentation Standard](../../Documentation-Standard.md) | [Master Handoff](../../CgiEnterprise_Master_Handoff_For_Claude.md)

---

## 1. Purpose

This folder documents how we build the login page, one piece at a time. It is the first feature in the new React app.

The header, footer, and theme are **shared components**, not login parts. They live in `src/docs/shared/` and the code lives in `src/components/layout/`. Any page can use them. The login feature only owns its form and its page layout. The login page does not own a header or a footer. The root layout (`__root.tsx`) places the shared header and footer around every page, and each page sets the props it needs.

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
Shared documents (in `src/docs/shared/`, used by every feature):

| # | Document | Covers | Status |
|---|---|---|---|
| 00 | [Theme Primer](../../shared/00-Theme-Primer.md) | CSS variables, Tailwind, and the theme file, from an empty file | Draft, awaiting owner walkthrough |
| 01 | [Navigation Bar](../../shared/01-Navigation-Bar.md) | Theme tokens, shared header, mobile menu | Draft, awaiting owner walkthrough |
| 02 | [Footer](02-Footer.md) | Shared footer with props | Draft, awaiting owner walkthrough |

Login feature documents (in this folder):

| # | Document | Covers | Status |
|---|---|---|---|
| 03 | [Login Form](03-Login-Form.md) | Form fields, validation, sign-in call | Draft, awaiting owner walkthrough |
| 04 | [Login Page Layout](04-Login-Page-Layout.md) | Route, root layout composition, end-to-end check | Draft, awaiting owner walkthrough |

Each document is a section. Owners can point to a section number when asking for a change.

---

## 4. Section Map

Use these section names when asking for changes. Each name matches a heading in one of the documents.

| Section | Document | Name |
|---|---|---|
| 1 | 01 (shared) | Navigation Bar |
| 1.1 | 00 and 01 (shared) | Theme tokens |
| 1.2 | 01 (shared) | Header layout |
| 1.3 | 01 (shared) | Mobile menu |
| 1.4 | 01 (shared) | Settings menu (gear icon, Theme submenu, User Settings) |
| 1.5 | 01 (shared) | Wire the header into the app |
| 1.1a | 00 (shared), Section 7.1 | Multiple themes (six themes, `default` rename, shadcn mapping) |
| 2 | 02 (shared) | Footer |
| 3 | 03 | Login Form |
| 4 | 04 | Login Page Layout |

---

## 5. All Files For This Feature

Paths are relative to `src/cgi-enterprise-ui/`. Each file is listed with the document that creates it.

| File | Action | Document |
|---|---|---|
| `src/index.css` | Changed (brand tokens, starter cleanup, shadcn mapping) | 00, 01 (shared) |
| `src/themes/*.css` | Created (six themes converted from SCSS, `k2` renamed `default`) | 00 (shared), Section 7.1 |
| `src/config/themes.ts` | Created (theme registry: id, label, mode) | 00 (shared), Section 7.1 |
| `src/components/theme/theme-provider.tsx` | Created (sets the `data-theme` attribute on the root element) | 00 (shared), Section 7.1 |
| `src/components/theme/use-theme.ts` | Created (hook for the provider) | 00 (shared), Section 7.1 |
| `src/components/ui/dropdown-menu.tsx` | Created by `shadcn add dropdown-menu` | 01 (shared), 6.4 |
| `src/components/layout/settings-menu.tsx` | Created (gear icon, Theme submenu, User Settings) | 01 (shared), 6.4 |
| `src/components/ui/sheet.tsx` | Created by `shadcn add sheet` | 01 (shared) |
| `src/config/nav-items.ts` | Created | 01 (shared) |
| `src/components/layout/site-header.tsx` | Created (shared, prop-driven) | 01 (shared) |
| `src/components/layout/mobile-nav.tsx` | Created (shared, prop-driven) | 01 (shared) |
| `src/components/ui/tooltip.tsx` | Created by `shadcn add tooltip` | 02 |
| `src/components/layout/site-footer.tsx` | Created (shared, prop-driven) | 02 |
| `src/config/env.ts` | Created (reads `VITE_` variables) | 02 (shared) |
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
| 01 (shared) | Header items shown before sign-in: decided, start empty | Resolved |
| 01 (shared) | Font: decided, Source Sans 3 | Resolved |
| 01 (shared) | Brand palette: decided, legacy colors | Resolved |
| 01 (shared) | Remove starter variables in `index.css`: decided, yes | Resolved |
| 00 (shared) | Remove `.dark` block and `@custom-variant dark` (see doc 00, Section 7.1, Step 8a) | Resolved: remove |
| 00 (shared) | Complete `ocean` (rename to match the others) | Resolved: complete |
| 00 (shared) | `cgi` line 150 `rgb(255 0 0)` is a leftover test value. Delete it and uncomment line 149. | Resolved: delete and uncomment |
| 00 (shared) | Remove the `.dark` block and `@custom-variant dark`. Remove the `dark:` classes from `button.tsx` and `input.tsx`. Every color comes from the theme. | Resolved: remove |
| 00 (shared) | Attribute name: decided `data-theme` (renamed from `data-bg-theme`) | Resolved |
| 00 (shared) | Gradient buttons: decided. Themes supply gradient colors, and one shared button component applies them. | Resolved |
| 01 (shared) | "User Settings" disabled until it has content | Resolved: disabled |
| 02 | Source of the environment label and bug report link | Section 2 |
| 03 | Validation messages and lockout message wording | Section 3 |
| 04 | Redirect after sign-in | Section 4 |

---

## 7. Status

| Item | State |
|---|---|
| Documents written | 01 to 04: Draft |
| Code written | None. Code starts after owner walkthrough of each document. |
