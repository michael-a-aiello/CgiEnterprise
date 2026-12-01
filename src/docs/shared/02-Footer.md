# 02 - Footer

**Navigation:** [Documentation Index](../README.md) | [Feature Index](../features/login/README.md) | [Documentation Standard](../Documentation-Standard.md) | Previous: [01 - Navigation Bar](01-Navigation-Bar.md) | Next: [03 - Login Form](../features/login/03-Login-Form.md) (planned)

| | |
|---|---|
| Document | Feature 01 - Login Page, document 02 - Footer |
| Scope | A shared footer bar with a copyright line, an environment label, and a list of links. Each link has a label, a URL, and an optional icon. Every prop is optional, so each page can customize it. |
| Out of scope | The header (document 01), the sign-in form (document 03), the login route (document 04) |
| Status | Draft, awaiting owner walkthrough |

---

## 1. Purpose

When this document is complete, every page in the app shows a footer at the bottom. The footer is one shared component, `SiteFooter`, in `src/components/layout/`. Each page can change its text by passing props. For example, a test environment can show "TEST" in the middle. The footer uses the theme tokens from document 00, so it changes color with the theme.

### 1.1 Files Created Or Changed

Paths are relative to `src/cgi-enterprise-ui/`.

| File | Action | Step |
|---|---|---|
| `src/config/env.ts` | Created: reads the environment label and Report Bug URL from `VITE_` variables | 2 |
| `.env.local` | Created on each developer machine. Git-ignored. Holds the local values. | 2 |
| `src/themes/*.css` (all six) | Changed: each theme gets a `--footer` token | 3 |
| `src/index.css` | Changed: `--color-footer` now points to `--footer` | 3 |
| `src/components/layout/site-footer.tsx` | Created: the shared footer | 4 |
| `src/routes/__root.tsx` | Changed: renders the footer below the page (same file as doc 01, Step 5) | 5 |

---

## 2. Why These Choices

| Choice | Reason | Familiar .NET idea |
|---|---|---|
| A component with props | The footer does not know which page it is on. The page passes in what it needs. | A Razor partial or a `ViewComponent` with parameters |
| Optional props with defaults | A page that passes nothing still gets a valid footer. | Optional method parameters with default values |
| `VITE_` environment variables | Vite only exposes variables that start with `VITE_` to the browser. Values live in a file, not in code. | `appsettings.json` read through `IConfiguration` |
| `.env.local` for local values | Vite ignores this file in Git by default, like `appsettings.Development.local.json`. | The git-ignored local settings file from document 03 of setup |
| Colors from theme tokens | Every color comes from the active theme. This is the rule from document 00. | CSS classes instead of hard-coded colors in markup |
| Three-column layout that stacks on phones | Matches the legacy footer. Stacking keeps text readable on narrow screens. | A Bootstrap grid with `col-sm-*` |

### 2.1 Concepts For A .NET Developer

**Props** are the inputs to a component. They work like constructor parameters. The component reads them and returns markup. It does not change them.

```tsx
// Shape of the inputs. This is documentation, not code to add yet.
import type { LucideIcon } from 'lucide-react'

type FooterLink = {
  label: string        // text shown for the link
  href: string         // URL to open
  icon?: LucideIcon    // optional icon component, for example Bug
  external?: boolean   // opens in a new tab when true (default true for http URLs)
}

type SiteFooterProps = {
  copyrightText?: string      // text after the year
  environmentLabel?: string   // shown in the middle, hidden when empty
  links?: FooterLink[]        // zero or more links, shown on the right
}
```

A page can pass any number of links. Each one can have an icon, so a Report Bug link is just one entry in the list. The footer does not know what the link is for.

**Optional props** end with `?`. If the page does not pass one, the component uses a default or hides that part.

**Environment variables** are values set outside the code. Vite reads them from `.env.local` at build time. Code reads them with `import.meta.env.VITE_NAME`. Reading them in one file (`src/config/env.ts`) keeps the rest of the app from knowing where the values come from.

**`--footer`** is a CSS variable. Each theme file sets its own value. The footer uses `bg-footer`, which Tailwind turns into `background-color: var(--color-footer)`. This is the same chain as `bg-surface` in document 00, Section 5.

---

## 3. Legacy Reference

These values come from `K2.Presentation/wwwroot/react/apps/navigation/components/TicketFooter.tsx` unless noted.

| Part | Legacy value | Notes for the new footer |
|---|---|---|
| Background | `#f8f9fa` | Moves to `--footer` per theme (Decision 3) |
| Top border | 1 px, theme border color | Uses `border-border` from the theme tokens |
| Vertical padding | 12 px (`py: 1.5`) | Same |
| Horizontal padding | 16 px below 600 px, 32 px above | Same |
| Copyright text | "© CGI Inc. \| {year} - K2", secondary text color, 13 px | Same text, year computed at render time |
| Environment label | Centered, bold (600), primary text color | Only shown when a value is set |
| Report Bug | Red bug icon button and red "Report Bug" link | Becomes a normal entry in the `links` prop, so the footer has no built-in bug behavior. |
| Layout | Three equal columns side by side. Stacked and centered on phones. | Same |

**Legacy issues found while reading (not carried forward):**

- The legacy footer reads the Report Bug URL from a `data-` attribute on the mount element. The new app passes that URL as a link in the `links` prop, sourced from `VITE_REPORT_BUG_URL` in `env.ts`.
- The legacy footer has an empty `Stack` child at the end of the markup. The new one will not repeat that.
- The Report Bug icon has a tooltip. The tooltip needs a second shadcn component. It is left out for now.

---

## 4. Prerequisites

| Requirement | Check | Expected |
|---|---|---|
| Document 01 Step 2 complete | `grep -n "\-\-color-footer" src/index.css` in `src/cgi-enterprise-ui` | One line that shows the `--color-footer` mapping |
| Dev server starts | `npm run dev` in `src/cgi-enterprise-ui` | Home page loads at `http://localhost:5173/` |
| Build passes | `npm run build` | Ends with no errors |
| `.env.local` is ignored | `git check-ignore -v src/cgi-enterprise-ui/.env.local` | Prints a matching rule |

---

## 5. Current State (Read Before Step 1)

- The header from document 01 is built in the shared layout area. The footer goes below the page, so the two do not overlap.
- Six theme files exist in `src/themes/`. None of them has a `--footer` token yet.
- `src/index.css` maps `--color-footer` to the fixed value `#f8f9fa`. Step 3 changes that.
- `src/config/` exists from document 01. `env.ts` is new.

---

## 6. Steps

### 6.1 Step 1: Decide What The Footer Shows

**What this step does:** writes down the props that the footer accepts, so the rest of the steps have a fixed target.

**Files changed:** none.

**Why:** Props are the contract between the footer and each page. Settling them first prevents rework.

**How:** Read Section 2.1 above. Confirm the three props match what you want. The owner decisions in Section 9 can change them.

**Expected result:** You can say what each prop does without looking at the code.

**Result:** The props are fixed. Step 4 builds them.

---

### 6.2 Step 2: Read The Environment Values

**What this step does:** creates the `env.ts` file that reads two values, and creates a local `.env.local` file with their values for your machine.

**Files changed:**

- `src/config/env.ts`: created.
- `src/cgi-enterprise-ui/.env.local`: created locally. Not committed.

**Why:** The environment label and the Report Bug URL differ between machines and between test and production. Keeping them out of the code means no rebuild is needed to change them.

**How:**

1. Create `src/config/env.ts`. It exports one object with two fields: `environmentLabel` and `reportBugUrl`. Each field reads `import.meta.env.VITE_ENVIRONMENT_LABEL` or `import.meta.env.VITE_REPORT_BUG_URL`. An empty string means "not set".
2. Create `.env.local` in `src/cgi-enterprise-ui/` with two lines:

   ```
   VITE_ENVIRONMENT_LABEL=DEV
   VITE_REPORT_BUG_URL=
   ```

3. Confirm Git ignores `.env.local` with the check in Section 4.

**Expected result:** `npm run dev` starts. The footer does not exist yet, so nothing visible changes.

**Result:** The app can read the two values from one place.

---

### 6.3 Step 3: Give Each Theme A Footer Color

**What this step does:** adds a `--footer` token to each of the six theme files, and points `--color-footer` at it.

**Files changed:**

- `src/themes/default.css`, `cgi.css`, `cgi-dark.css`, `midnight.css`, `nimbus.css`, `ocean.css`: each gets one new line in its `[data-theme]` block.
- `src/index.css`: `--color-footer` changes from `#f8f9fa` to `var(--footer)`.

**Why:** Document 00 says every color comes from the theme. A fixed footer color would stay light in CGI Dark and Midnight. Each theme needs its own value.

**How:**

1. In each theme file, add one line in the same block as the other theme tokens:

   | Theme | Value to use | Reason |
   |---|---|---|
   | default | `#f8f9fa` | Same as the legacy footer |
   | cgi | `#f8f9fa` | Light theme, same as legacy |
   | cgi-dark | Dark value from the cgi-dark file's surface token | Keeps the footer dark |
   | midnight | Dark value from the midnight file's surface token | Keeps the footer dark |
   | nimbus | Same as its surface token | Light or dark, to be checked |
   | ocean | `#eef3f9` (matches `--surface-ghost`) | Ocean blue tint |

2. In `src/index.css`, inside `@theme inline`, change `--color-footer: #f8f9fa;` to `--color-footer: var(--footer);`.

**Expected result:** Each theme file has a `--footer` line. The `@theme` line refers to it.

**Result:** The footer color follows the active theme. Decision 3 asks you to confirm the values.

---

### 6.4 Step 4: Build The Footer Component

**What this step does:** creates `SiteFooter`, a component with three areas: copyright, environment label, and links.

**Files changed:** `src/components/layout/site-footer.tsx` is created.

**Why:** This file is the one shared footer. Every page uses it, and the props decide what each page shows.

**How:** The component does five things, in this order.

1. Accepts the three props from Section 2.1 (`copyrightText`, `environmentLabel`, `links`). `copyrightText` defaults to `© CGI Inc. | {year} - K2`. `links` defaults to an empty list.
2. Computes the year at render time, so the year is always current.
3. Lays out a `footer` element with a top border, padding, and the background token. It uses `flex-col` on small screens and `sm:flex-row` on wider ones.
4. Maps over `links`. Each item renders as an anchor with its icon (if any) before the label. Items with `external` open in a new tab with `rel="noopener noreferrer"`.
5. Skips the environment label when it is empty, and skips the links area when the list is empty. The footer still renders its copyright.

Tailwind classes to use, from the theme tokens in document 00:

| Need | Class |
|---|---|
| Background | `bg-footer` |
| Top border | `border-t border-border` |
| Text | `text-muted-foreground` for the copyright, `text-foreground` for the label |
| Link color | `text-brand` with `hover:underline` |
| Icon size | `size-4` next to the label |

**Expected result:** The file exists. It has no errors when the dev server reloads.

**Result:** The footer component can be used on any page. The footer still renders with no links.

---

### 6.5 Step 5: Place The Footer On Every Page

**What this step does:** adds `SiteFooter` below the page in the root layout, next to the header from document 01.

**Files changed:** `src/routes/__root.tsx` is changed. This is the same file that document 01, Step 5 changes. The two additions should go in the same edit.

**Why:** The root layout wraps every page. Adding the footer there means each page gets it without repeating it.

**How:**

1. In `__root.tsx`, render `SiteFooter` after the page content.
2. Pass `environmentLabel` from `env.ts`.
3. Pass a `links` list from the root layout. Include the Report Bug entry only when `reportBugUrl` is set, so an empty variable hides the link. The footer itself has no default links. Any page that needs different links passes its own list.
4. Keep the header from document 01 above the page content.

**Expected result:** The footer appears at the bottom of the home page.

**Result:** Every page shows the footer. Pages can change the props later.

---

## 7. Verification

| Check | Command or action | Expected result |
|---|---|---|
| Build passes | `npm run build` in `src/cgi-enterprise-ui` | Ends with no errors |
| Footer shows | `npm run dev`, open `http://localhost:5173/` | Footer at the bottom with the copyright and "DEV". Report Bug appears only if `VITE_REPORT_BUG_URL` is set. |
| Environment label hidden | Set `VITE_ENVIRONMENT_LABEL=` in `.env.local`, restart `npm run dev` | The middle area is empty. No error. |
| Themes change the footer | Switch themes in the gear menu (document 01, Section 6.4) | Background changes with each theme. CGI Dark and Midnight stay dark. |
| Phone layout | Narrow the browser below 600 px | The three areas stack vertically and center |
| Links render | Pass a test `links` list with one entry that has an icon and one without | Both show. The icon entry shows the icon before its label. |
| Link opens | Click a link with `external` set | A new tab opens to that URL |
| Report Bug | Set `VITE_REPORT_BUG_URL` to a test URL, restart | The Report Bug link appears on the right and opens that URL |
| Git ignores | `git check-ignore -v src/cgi-enterprise-ui/.env.local` | Prints a matching rule |

---

## 8. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| Environment label does not appear | `.env.local` changed but dev server not restarted | Stop and start `npm run dev`. Vite reads env files at startup. |
| `undefined` appears as the label | The variable name is missing the `VITE_` prefix | Rename it to start with `VITE_`. Vite ignores other names. |
| Footer background is white in every theme | Step 3 not applied, or `--color-footer` still has the fixed value | Check `src/index.css` for `var(--footer)` |
| Report Bug link missing | `VITE_REPORT_BUG_URL` is empty | Set the URL and restart. An empty URL hides the link. |
| Icon does not appear | Icon passed as a string or a rendered element | Pass the component itself, for example `Bug`, not `<Bug />` or `'Bug'`. |
| Footer overlaps page content | Page has a fixed height | Remove the fixed height from the page, or add bottom padding to the page |

---

## 9. Owner Decisions

| # | Decision | Options | Recommendation | Needed in step |
|---|---|---|---|---|
| 1 | Where the environment label comes from | (a) `VITE_ENVIRONMENT_LABEL` in `.env.local`. (b) Hard-coded text in the footer. | (a). A test server can show "TEST" without a code change. | Step 2 |
| 2 | Report Bug | (a) Pass it as a `links` entry from `env.ts`, shown only when the URL is set. (b) Drop it. | (a). It needs no special code in the footer, and the same pattern works for Help or Privacy links. | Step 5 |
| 5 | Default links | (a) The footer ships with no default links. Each page or the root layout passes its own list. (b) The footer has built-in links. | (a). Confirmed by the owner. The footer stays generic, and the app decides what to show. | Step 4 (decided) |
| 3 | Footer background | (a) One `--footer` token per theme (recommended). (b) One fixed color for all themes. | (a). Document 00 says every color comes from the theme. A fixed light footer breaks CGI Dark and Midnight. | Step 3 |
| 4 | Copyright text | (a) Keep "CGI Inc. \| {year} - K2" from legacy. (b) Make it a prop with that as the default. | (b). The default matches legacy, and a page can change it later. | Step 4 |

---

## 10. Source Control

| File | Commit? | Reason |
|---|---|---|
| `src/cgi-enterprise-ui/src/config/env.ts` | Yes | Shared code that reads the values |
| `src/cgi-enterprise-ui/src/components/layout/footer-link.ts` | Optional | Only if the `FooterLink` type is shared outside the footer file |
| `src/cgi-enterprise-ui/src/components/layout/site-footer.tsx` | Yes | Shared footer component |
| `src/cgi-enterprise-ui/src/themes/*.css` | Yes | Theme changes |
| `src/cgi-enterprise-ui/src/index.css` | Yes | Token mapping |
| `src/cgi-enterprise-ui/src/routes/__root.tsx` | Yes | Footer placement |
| `src/cgi-enterprise-ui/.env.local` | No | Local values. Git-ignored. |
| `src/cgi-enterprise-ui/.env.example` | Optional | A template with the two names and no values, if you want one. Not created by this document. |

---

## 11. Completion Checklist

- [ ] Step 1: Props agreed, including the `links` prop (Section 9 decisions answered).
- [ ] Step 2: `env.ts` created. `.env.local` created and git-ignored.
- [ ] Step 3: `--footer` added to all six themes. `--color-footer` points to it.
- [ ] Step 4: `site-footer.tsx` created with the decided controls.
- [ ] Step 5: Footer placed in `__root.tsx`.
- [ ] Section 7: Every verification check passed.
- [ ] Owner walkthrough complete. Status changed to Complete.
