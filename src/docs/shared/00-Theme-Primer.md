# 00 - Theme Primer: CSS Variables, Tailwind, And The Theme File

**Navigation:** [Documentation Index](../README.md) | [Feature Index](../features/login/README.md) | [Documentation Standard](../Documentation-Standard.md) | Previous: none | Next: [01 - Navigation Bar](01-Navigation-Bar.md)

| | |
|---|---|
| Document | Feature 01 - Login Page, document 00 - Theme Primer |
| Scope | What CSS variables, Tailwind v4, and shadcn theme tokens are. A line-by-line guide to `src/index.css`. The clean-up plan for the starter code. |
| Out of scope | Header and footer layout (document 01 and 02). Dark mode design (document 02, Decision 3). |
| Status | Draft, awaiting owner walkthrough |

---

## 1. Purpose

Document 01 asks you to change `src/index.css`. That file mixes three kinds of code: Tailwind setup, shadcn theme settings, and leftover starter styles from the Vite template. This document explains each kind, so you know what every line does before you touch it.

The method is to start from an empty file and add one idea at a time. Section 6 gives the clean-up plan for the current file.

---

## 2. Glossary

Read this first. The rest of the document uses these words.

| Term | Plain meaning | .NET comparison |
|---|---|---|
| CSS | The language that sets how HTML looks (color, size, spacing) | Like the style sheet of a Razor page, but global |
| Rule | A selector plus its declarations, for example `h1 { color: red; }` | A method that applies to every matching element |
| Selector | The part that says which elements a rule applies to (`h1`, `.dark`, `#root`) | A `where` clause |
| Declaration | One `property: value;` pair | One assignment |
| CSS variable | A named value that starts with `--`. Read with `var(--name)`. | A `const` or a value in `appsettings.json` that many places read |
| Token | A named design value (a color, font, or radius). Tokens are CSS variables with a clear purpose. | A named constant in a shared `Theme` class |
| Utility class | A small class such as `bg-brand` or `md:hidden`. Tailwind generates it for you. | A pre-built helper method, for example `Styles.Muted()` |
| Tailwind | A CSS framework. You write class names; it generates the matching CSS. | Like a source generator for style classes |
| shadcn/ui | Copy-in component code built on Tailwind. It expects the theme tokens listed in Section 4. | Like a shared component library you own the source of |
| Layer | A group of CSS with a priority (`@layer base`) | Like inheritance order: base defaults can be overridden by utilities |
| `@apply` | Copies utility classes into a CSS rule | Like calling a helper inside another helper |

---

## 3. Start From An Empty File

Imagine a new, empty `src/index.css`. Add one piece at a time, and check the result each time. This is how the file works, from first line to last.

### 3.1 Step A: Turn On Tailwind

```css
@import "tailwindcss";
```

**What it does:** Loads Tailwind. Tailwind v4 has no `tailwind.config.js`. All Tailwind setup lives in CSS. This one line gives the app every utility class (`flex`, `p-4`, `text-red-600`, and so on).

**Check:** Put `<p class="text-red-600">Test</p>` in any page. The text turns red.

### 3.2 Step B: Define A CSS Variable

```css
:root {
  --brand-red: #e2001a;
}
```

**What it does:** `:root` means the whole page. `--brand-red` is a variable. Any CSS rule can read it with `var(--brand-red)`.

```css
h1 {
  color: var(--brand-red);
}
```

**Why it matters:** If the brand color changes, you change it in one place.

### 3.3 Step C: Make Tailwind Create Classes From Variables

```css
@theme {
  --color-brand: #e2001a;
}
```

**What it does:** `@theme` is Tailwind's list of design tokens. A variable named `--color-<name>` creates classes for that name:

| Token | Classes created |
|---|---|
| `--color-brand` | `text-brand`, `bg-brand`, `border-brand`, `ring-brand` |
| `--font-sans` | `font-sans` |
| `--radius-lg` | `rounded-lg` |

**Why it matters:** You write `text-brand` in a component and never write a color value there. Changing the token in `@theme` changes every use.

**Difference from Step B:** `:root` variables are plain CSS variables. `@theme` variables also generate utility classes.

### 3.4 Step D: `@theme inline` (Used By shadcn)

```css
@theme inline {
  --color-background: var(--background);
}
```

**What it does:** It is the same as `@theme`, with one change. The generated class points at the variable (`var(--background)`) instead of copying the value. The browser then reads the variable at run time.

**Why it matters:** The value of `--background` can change at run time (light or dark mode). Copying the value at build time would lock it to one mode.

**Rule of thumb:** If the token's value refers to another variable (`var(...)`), use `@theme inline`.

### 3.5 Step E: Two Layers Of Tokens (shadcn Pattern)

shadcn uses two layers:

```css
:root {
  --background: oklch(1 0 0);        /* layer 1: the value */
}

@theme inline {
  --color-background: var(--background);  /* layer 2: the Tailwind class */
}
```

Layer 1 is the value. Layer 2 creates `bg-background`, `text-background`, and so on. shadcn components use `bg-background` and `text-foreground`. Changing the look means changing layer 1 only.

**Why two layers:** The names describe the role ("card", "primary", "muted"), not a color. A button uses `bg-primary`. Whether primary is black or red is a theme decision, not a component decision.

### 3.6 Step F: Dark Mode

Two rules control dark mode:

```css
@custom-variant dark (&:is(.dark *));

.dark {
  --background: oklch(0.145 0 0);
  --foreground: oklch(0.985 0 0);
}
```

**What they do:**

- `@custom-variant dark (...)` tells Tailwind what `dark:` means. Here, `dark:` applies when an element is inside an element with the class `dark`.
- `.dark { ... }` overrides the values from `:root` when the class is present.

So `bg-background` is white in light mode and near-black in dark mode, with no change to the component code.

The `dark:` styles are removed in Section 7.1, Step 8a. Once they are gone, the `.dark` block below is removed too.

### 3.7 Step G: Default Styles With `@layer base`

```css
@layer base {
  * {
    @apply border-border outline-ring/50;
  }
  body {
    @apply bg-background text-foreground;
  }
  html {
    @apply font-sans;
  }
}
```

**What it does:**

- `@layer base` holds default styles for all elements.
- `@apply` copies utility classes into the rule. The first rule means: every element gets the `border-border` color and the `outline-ring/50` outline color.
- `body` gets the page background and text color.
- `html` gets the `font-sans` font. This is where the font choice from document 01 takes effect.

**Why it matters:** Pages get consistent defaults without a class on every element.

### 3.8 Step H: Imports That Add Features

```css
@import "tw-animate-css";
@import "shadcn/tailwind.css";
@import "@fontsource-variable/geist";
```

| Import | What it adds |
|---|---|
| `tw-animate-css` | Animation classes (`animate-in`, `fade-in`) used by shadcn components such as Sheet |
| `shadcn/tailwind.css` | The shadcn token setup and helper classes |
| `@fontsource-variable/geist` | The Geist font files. Defines the font family name `Geist Variable`. |

Every font needs an import like this. Fonts are files, not system settings. Document 01, Step 2, Item 4 describes the swap to Source Sans 3.

### 3.9 Step I: Colors In oklch

```css
--background: oklch(1 0 0);
```

`oklch(lightness chroma hue)` is a color format.

- `1 0 0` is white (lightness 1, no color).
- `0.145 0 0` is near-black.
- A non-zero chroma adds color. The shadcn neutrals all have chroma 0 (gray).

You can use hex (`#e2001a`) or oklch. Both work. Document 01 uses hex for the brand colors because the legacy app used hex.

---

## 4. Tokens The shadcn Components Need

shadcn components read these tokens by name. If one is missing, the component loses that color. Keep these names exactly.

| Token group | Tokens | Used for |
|---|---|---|
| Page | `--background`, `--foreground` | Page background and text |
| Cards and popups | `--card`, `--card-foreground`, `--popover`, `--popover-foreground` | Card, dialog, dropdown, Sheet |
| Buttons | `--primary`, `--primary-foreground`, `--secondary`, `--secondary-foreground` | Button variants |
| Quiet areas | `--muted`, `--muted-foreground` | Helper text, disabled areas |
| Hover | `--accent`, `--accent-foreground` | Ghost button hover, menu items |
| Danger | `--destructive` | Error messages and delete buttons |
| Form fields | `--input`, `--ring` | Field borders and focus ring |
| Edges | `--border`, `--radius` | Borders and corner rounding |
| Charts | `--chart-1` to `--chart-5` | Charts (not used yet) |
| Sidebar | `--sidebar-*` | Sidebar component (not used yet) |

**Important:** `--accent` is a shadcn token, not a starter token. It is used by ghost buttons (Document 01, Step 6). Do not delete it.

---

## 5. Line-By-Line Guide To The Current File

This is the current `src/cgi-enterprise-ui/src/index.css`, grouped by purpose. The Keep or Remove column is the decision for Section 6.

### 5.1 Imports

| Line | Purpose | Keep or Remove |
|---|---|---|
| `@import "tailwindcss";` | Turns on Tailwind | Keep |
| `@import "tw-animate-css";` | Animations for shadcn | Keep |
| `@import "shadcn/tailwind.css";` | shadcn setup | Keep |
| `@import "@fontsource-variable/geist";` | Geist font | Keep for now. Replace only if Decision 2 chooses Source Sans 3. |
| `@custom-variant dark (&:is(.dark *));` | Makes `dark:` work | Remove (Section 7.1, Step 8a) |

### 5.2 Starter Block In `:root`

The first `:root` block mixes two things. The Vite template put starter values in it. shadcn added its own values below them.

| Lines (summary) | Purpose | Keep or Remove |
|---|---|---|
| `--text`, `--text-h`, `--bg`, `--code-bg`, `--accent-bg`, `--accent-border`, `--social-bg`, `--shadow`, `--sans`, `--heading`, `--mono` | Starter tokens from the Vite template. Nothing in shadcn uses them. | **Remove** |
| `--border: oklch(0.922 0 0);` | shadcn border color | Keep |
| `--accent: oklch(0.97 0 0);` | shadcn hover color | **Keep** (sits in the starter area, but shadcn needs it) |
| `font: 18px/145% var(--sans);` | Sets 18px text on the whole page | **Remove.** Section 3.7 sets the base font. |
| `letter-spacing: 0.18px;` | Starter text spacing | **Remove** |
| `color: var(--text);` and `background: var(--bg);` | Starter text and background | **Remove.** `body` in `@layer base` sets these. |
| `color-scheme: light dark;` | Lets the browser follow the OS for form controls | **Remove.** Dark mode uses `.dark`. |
| `font-synthesis`, `text-rendering`, `-webkit-font-smoothing`, `-moz-osx-font-smoothing` | Starter text rendering tweaks | **Remove** |
| `@media (max-width: 1024px) { font-size: 16px; }` | Starter font size | **Remove** |
| All `--background` to `--sidebar-ring` lines | shadcn tokens (light mode) | Keep |

**Note on the last line:** `--sidebar-ring: oklch(0.708 0 0)` has no semicolon. It is the last line, so the file still parses. Add `;` when you touch that block.

### 5.3 `@media (prefers-color-scheme: dark)` Block

This block switches starter colors when the operating system is in dark mode. It also styles `#social`, which does not exist in this app.

**Remove the whole block.** Dark mode in this app comes from the theme (Section 7.1), not the OS setting.

### 5.4 `#root`, `body`, `h1`, `h2`, `p`, `code`

These are starter element rules from the Vite template.

| Rule | Effect | Keep or Remove |
|---|---|---|
| `#root { width: 1126px; text-align: center; border-inline ...; }` | Makes the whole app a centered, 1126px column with centered text | **Remove.** This would break the header and footer layout. |
| `body { margin: 0; }` | Removes body margin | Remove. Tailwind's reset already does this. |
| `h1, h2 { font-family; color; }` | Starter heading styles | **Remove.** Headings get classes later. |
| `h1 { font-size: 56px; ... }` and `h2 { ... }` | Starter heading sizes | **Remove** |
| `p { margin: 0; }` | Removes paragraph margin | Remove. Tailwind's reset already does this. |
| `code, .counter { ... }` and `code { ... }` | Styles all `code` elements | **Remove** |

**Why these are removed:** Element rules apply to every element of that type. Tailwind's approach is to style each element with classes, so the rules are not needed. Removing them also stops the starter sizes from leaking into shadcn components.

### 5.5 `@theme inline` Block

| Lines | Purpose | Keep or Remove |
|---|---|---|
| `--font-heading: var(--font-sans);` | Heading font follows the body font | Keep |
| `--font-sans: 'Geist Variable', sans-serif;` | Body font | **Change** if Decision 2 chooses Source Sans 3. Set it to `"Source Sans 3", "Source Sans Pro", sans-serif`. |
| `--color-*` lines | Make `bg-primary`, `text-muted-foreground`, and so on | Keep |
| `--color-sidebar-*` lines | Sidebar classes | Keep |
| `--radius-*` lines | `rounded-sm` to `rounded-4xl` | Keep |
| `--color-brand`, `--color-nav-hover`, and other brand tokens | Added for this feature | **Add** (Section 7) |

### 5.6 `.dark` Block

**Remove the whole block.** It holds dark mode values for the shadcn tokens. Dark colors now come from the theme (Section 7.1, Step 8a), so this block does nothing useful.

### 5.7 `@layer base` Block

Keep. It sets the default border color, page background, text color, and font (Section 3.7).

---

## 6. Clean-Up Plan

Do the clean-up in this order. Check the app after each group, so a break points to one cause.

### 6.1 Check Nothing Uses The Starter Tokens

Run this in `src/cgi-enterprise-ui`:

```bash
grep -rn "var(--text\|var(--bg)\|var(--bg,\|var(--accent-bg\|var(--accent-border\|var(--social\|var(--code\|var(--sans\|var(--heading\|var(--mono\|var(--shadow" src --exclude=index.css
```

Expected result: no output.

**Why `--exclude=index.css`:** The starter tokens appear in `index.css` itself. Excluding it looks only for uses in components. The check in document 01 earlier did not exclude `index.css`, and it would have matched `--color-accent: var(--accent)` falsely. This version has a narrower pattern (`var(--accent-bg` and `var(--accent-border`, not `var(--accent`).

### 6.2 Remove The Starter Element Rules

Delete the rules in Section 5.4: `#root`, `body`, `h1`, `h2`, `p`, `code`, `.counter`.

**Check:** Reload `/`. The home page content is no longer centered in a 1126px column. Shadcn components still look right.

### 6.3 Remove The Starter Block In `:root`

Delete the lines marked **Remove** in Section 5.2, and the `@media (prefers-color-scheme: dark)` block in Section 5.3.

**Check:** Build with `npm run build`. It passes. `grep -n "170, 59, 255" src/index.css` prints nothing.

### 6.4 Replace The Font Line

The font change is in document 01, Step 2, Item 4. It installs the package, changes the import, and changes `--font-sans`.

### 6.5 Add The Brand Tokens

Add the tokens in Section 7 inside the existing `@theme inline` block.

**Why `@theme inline` and not `@theme`:** The brand tokens hold hex values, so either block works. Keep them in the same block as the other tokens so the file has one list of Tailwind tokens.

---

## 7. Brand Tokens To Add

Add these inside the existing `@theme inline { ... }` block:

```css
--color-brand: #e2001a;
--color-brand-ink: #1b2733;
--color-nav-hover: #edf1f7;
--color-nav-active: #dce7f5;
--color-divider: #c6d6e9;
--color-footer: #f8f9fa;
```

**What each one is for:**

| Token | Class created | Used by |
|---|---|---|
| `--color-brand` | `text-brand`, `bg-brand`, `border-brand` | "CGI" brand and active link border |
| `--color-brand-ink` | `text-brand-ink` | Nav link text |
| `--color-nav-hover` | `bg-nav-hover` | Nav link hover background |
| `--color-nav-active` | `bg-nav-active` | Active nav link background |
| `--color-divider` | `border-divider` | Header and footer edges |
| `--color-footer` | `bg-footer` | Footer background |

### 7.1 Multiple Themes (From k2-storybook)

The owner has six themes in `k2-storybook/src/themes`. Each one is a block of CSS variables that is active only when a matching attribute is on the page.

**Step 1 - Understand the pattern.** Each theme file looks like this:

```css
:root[data-bg-theme="cgi"] {
  --cgi-surface: #ffffff;
  --btn-primary-mid: #e2001a;
  /* ... about 130 more ... */
}
```

`:root` is the `<html>` element. The selector means "when `<html>` has `data-bg-theme="cgi"`, these variables apply." Switching themes means changing that one attribute. No Tailwind class changes.

**Step 2 - Catalog the themes.**

| File | Token count | Mode | Notes |
|---|---|---|---|
| `k2.scss` | 134 | Light | Renamed to `default` (owner request) |
| `cgi.scss` | 133 | Light | Line 149 uses `//` (SCSS only, see Step 4) |
| `cgi-dark.scss` | 134 | Dark | |
| `midnight.scss` | 133 | Dark | |
| `nimbus.scss` | 134 | Light | |
| `ocean.css` | 88 | Light | Complete. All tokens match the storybook values. |

**Step 3 - Rename `k2` to `default`.** Rename the file to `default.css`, change the selector to `data-theme="default"`, and use `default` everywhere else. The other names stay as they are.

**Step 4 - Convert from SCSS to CSS.** The project has no Sass. Rename the files to `.css` and fix these lines:
- `cgi.scss` line 149 `//--select-panel-shadow: ...` must become `/* ... */`. Plain CSS does not support `//` comments.
- `cgi.scss` line 150 `--select-panel-shadow: rgb(255 0 0);` is a leftover test value. It makes the dropdown shadow bright red. Line 149 holds the real value, `rgba(0, 0, 0, 0.16)`, commented out. **Decided:** delete line 150 and uncomment line 149.

**Step 5 - Fix `ocean`.** `ocean` is the weakest file:
- It uses unprefixed names (`--primary-text`, `--background`, `--surface`) that do not match the other five. Rename them to the generic and `--btn-*` names.
- `--background` is a gradient. shadcn also uses `--background` for a plain color, so the two clash. Rename it to `--cgi-background`.
- It has 88 tokens, while the others have about 133. The missing tokens fall back to nothing. **Owner decision:** complete it or drop it.

**Step 6 - Keep the `--color-` names.** Tailwind v4 reserves `--color-*` for its theme namespace. Every theme file sets `--color-border`, and `ocean` also sets `--color-text`, `--color-text-muted`, and others. Decided: keep these names in the theme files. `index.css` maps only the Tailwind names it needs (Step 7), so the theme values are read through that mapping and no generic rename is needed. Check in the browser that `border-border` and `text-foreground` show the theme colors (Section 8). `ocean.scss` line 34 `--btn-border: var(--color-border)` also stays as written.

**Step 7 - Map shadcn tokens to the theme.** Keep shadcn's semantic names in `index.css` and point them at the theme variables:

| shadcn token | Points to | Text color on it |
|---|---|---|
| `--background` | `--cgi-surface` | `--color-text` (as `--foreground`) |
| `--card` | `--surface` | `--foreground` |
| `--primary` | `--btn-primary-mid` | `--btn-primary-text` |
| `--secondary` | `--btn-light-mid` | `--btn-light-text` |
| `--muted` | `--surface-hover-soft` | `--color-text-muted` |
| `--accent` | `--select-option-hover` | `--foreground` |
| `--destructive` | `--btn-error-mid` | `--btn-error-text` |
| `--border` | `--cgi-color-border` | n/a |
| `--ring` | `--focus-ring` | n/a |

The page background uses `--cgi-background` on `body` as a `background-image`, because it is a gradient.

**Step 8 - Set the attribute from React.** Do not hard-code `data-theme`. A small provider sets it:
- A registry file (`src/config/themes.ts`) lists `{ id, label, mode }` for each theme. `mode` is `light` or `dark`.
- The provider sets `data-theme` on `<html>`. That is the only change needed to switch themes. The `dark` class is not used.
- Dark mode is the CGI Dark theme, selected like any other theme.
- The choice is saved in `localStorage` under one key (for example `cgi-theme`).
- An inline script in `index.html` reads that key before React starts. This prevents a flash of the wrong theme on load.

**Step 9 - Gradient buttons.** Each theme already defines the gradient colors for buttons: `--btn-*-top`, `--btn-*-mid`, and `--btn-*-bottom`. Decided: buttons use the gradients. Each theme keeps its own gradient colors, so the same button shape changes color with the theme. The gradient structure (top to mid to bottom) lives in one shared button component, so no theme repeats the layout logic.

**Decision needed:** Confirm the six-theme plan, the `default` rename, and the `data-theme` attribute name before the code is written.

---

## 8. Verification

| Check | How | Expected |
|---|---|---|
| Build | `npm run build` in `src/cgi-enterprise-ui` | Passes |
| Starter tokens gone | The grep in Section 6.1 | No output |
| No element rules | Look at `index.css` for `h1 {`, `p {`, `code {`, `#root {` | None found |
| Tailwind classes work | Put `<p className="text-brand">Test</p>` in a page, check, then remove it | Text is red. Remove the test line afterward. |
| Home page | Open `http://localhost:5173/` | The home card is left aligned, not centered in a 1126px column |

---

## 9. Owner Decisions

| # | Decision | Options | Recommended | Status |
|---|---|---|---|---|
| 1 | Remove the starter tokens and element rules in Section 6 | (a) Remove now. (b) Keep until the header is built. | (a). Starter layout rules affect the header and the home page. | Decided: (a) |
| 2 | Remove the `.dark` block and `@custom-variant dark` | (a) Remove, and remove the `dark:` classes from shadcn components. (b) Keep `.dark`. | (a). Every color must come from the theme, so the `dark:` classes and `.dark` do nothing useful. | Decided: (a). Open: `src/components/ui/dropdown-menu.tsx` still has a `dark:` class from shadcn (see Section 10). |
| 3 | Theme token names in the theme files (`--color-*`) | (a) Rename to generic names (`--cgi-*`). (b) Keep `--color-*` names. | (a). Avoids any overlap with Tailwind's `--color-*` namespace. | Decided: keep names |

---

## 10. Completion Checklist

- [ ] Sections 2 to 5 read. Every line in `index.css` has a keep or remove decision.
- [x] Section 6.1 grep prints nothing.
- [ ] Section 6.2 element rules removed. Home page checked.
- [x] Section 6.3 starter `:root` block and dark media block removed. Build passes.
- [x] Section 6.4 font decision applied.
- [x] Section 6.5 and Section 7 brand tokens added.
- [ ] Section 8 verification passed.
- [ ] Open item for owner review (Decision 2): `src/components/ui/dropdown-menu.tsx` still has a `dark:` class from shadcn (`dark:data-[variant=destructive]:focus:bg-destructive/20`). Remove it or accept it, as the owner decides under Decision 2.

When every box is checked, return to [01 - Navigation Bar](01-Navigation-Bar.md), Step 2 (now updated to point here).
