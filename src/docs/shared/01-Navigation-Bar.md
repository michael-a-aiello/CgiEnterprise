# 01 - Navigation Bar

**Navigation:** [Documentation Index](../README.md) | [Feature Index](../features/login/README.md) | [Documentation Standard](../Documentation-Standard.md) | Previous: [00 - Theme Primer](00-Theme-Primer.md) | Next: [02 - Footer](02-Footer.md)

| | |
|---|---|
| Document | Feature 01 - Login Page, document 01 - Navigation Bar |
| Scope | The theme tokens the header needs, the header bar with the brand, the navigation item list, and a mobile menu |
| Out of scope | Footer (document 02), the sign-in form (document 03), the login route (document 04), sign-in state and Logout (later feature) |
| Status | Draft, awaiting owner walkthrough |

---

## 1. Purpose

When this document is complete, every page in the React app shows a 48 pixel header with the red **CGI** brand. The header has a navigation list that is empty until features add items. On narrow screens, a menu button opens a side panel. The colors and font come from one place, `src/index.css`, so every later component uses the same theme.

### 1.1 Files Created Or Changed

Paths are relative to `src/cgi-enterprise-ui/`.

| File | Action | Step |
|---|---|---|
| `src/index.css` | Changed: brand tokens added, starter variables removed | 2 |
| `src/components/ui/sheet.tsx` | Created by `shadcn add sheet` | 3 |
| `src/config/nav-items.ts` | Created | 4 |
| `src/components/layout/site-header.tsx` | Created | 5 |
| `src/components/layout/mobile-nav.tsx` | Created | 6 |
| `src/routes/__root.tsx` | Changed: renders the header above the page | 7 |

Not changed: `src/routes/index.tsx` (the home page). Its card stays until document 04 decides what happens to it.

---

## 2. Why These Choices

The legacy navigation is a React app inside an MVC page. It uses Material UI (MUI). The new app uses Tailwind and shadcn/ui, as set in document 02. We copy the layout and the look. We do not copy the MUI code.

| Legacy (MUI) | New (Tailwind and shadcn) | Why |
|---|---|---|
| `AppBar` + `Toolbar` | `<header>` with Tailwind classes | A header is plain HTML. Tailwind sets the height and spacing. |
| `Drawer` | shadcn `Sheet` | `Sheet` is a side panel built on an accessible base. It handles focus and the Escape key. |
| `useMediaQuery` (JavaScript decides the layout) | `md:hidden` and `hidden md:flex` (CSS decides the layout) | Less code. No JavaScript runs on resize. |
| `createTheme` (JavaScript object) | CSS variables in `index.css` | One source of colors that Tailwind and shadcn both read. |
| `NavLink reloadDocument` (each click reloads the page) | TanStack Router `Link` (page changes without a reload) | The new app is a single page app. Document 04 explains this. |
| Items passed in as an array | Items passed in as an array | Same idea. The header does not know what the items are. |
| `Typography`, `Box`, `Stack` | Plain HTML elements with classes | Fewer wrapper components. |

### 2.1 Concepts For A .NET Developer

| React term | Closest .NET idea | What it means here |
|---|---|---|
| Component | Razor partial view or ViewComponent | A function that returns markup. `SiteHeader` returns the header. |
| Props | Constructor parameters or a record DTO | The data a component receives. `items` is a list of nav items. |
| Default value (`items = []`) | Optional parameter with a default | If the caller passes nothing, the list is empty. |
| JSX | Razor markup | Markup mixed with code. `{item.label}` writes a value, like `@item.Label`. |
| `.map(...)` | `foreach` that returns markup | One element is produced per item. Every item needs a unique `key`. |
| Tailwind class (`bg-white`) | Named style utility | A class name, not a stylesheet rule you write. The CSS is generated from the names you use. |
| `md:hidden` | `@media (min-width: 768px)` | Applies a style only at or above a breakpoint. |
| CSS variable in `@theme` | Shared constant in a ResourceDictionary | Defined once, used by name in any component. |
| `export` | `public` | Makes a function or type available to other files. |

**Rule for Tailwind class names:** write each class name in full in the source code. Tailwind finds classes by scanning the text, so `"text-" + color` does not work. Use `text-brand`, not a built string.

---

## 3. Legacy Reference

These values come from the legacy files in `K2.Presentation/wwwroot/react/apps/navigation/`. They are the starting point for the look. The owner decides the final palette (see Section 9).

| Part | Legacy value | Source |
|---|---|---|
| Header height | 48 px | `navigation.scss`, `TicketNavigation.tsx` |
| Horizontal padding | 16 px below 600 px wide, 24 px above | `TicketNavigation.tsx` |
| Brand text | "CGI", 24 px, weight 800, red `#e2001a` | `TicketNavigation.tsx` |
| Link text | `#1B2733`, weight 500 | `nav-index.tsx` (`text.secondary`) |
| Link hover | Underline, background `#edf1f7` | `TicketNavigation.tsx` |
| Active link | Weight 700, 2 px red bottom border, background `#dce7f5` | `TicketNavigation.tsx` |
| Mobile breakpoint | Below 768 px (Tailwind `md`) | Tailwind default. Shadcn components and every `md:` class share it. Confirm the nav fits at 768 px once items exist. |
| Mobile panel | Left side, 280 px wide | `TicketNavigation.tsx` |
| Font | "Source Sans 3", fallback Source Sans Pro, sans-serif | `nav-index.tsx` |
| Nav items | Home, Tickets, Timesheet, Inquiries, Assignments, Reports, Swivel, Admin (Admin needs the Admin role) | `model/navigation.types.ts` |

**Legacy issues found while reading (not carried forward):**

- `TicketNavigation.tsx` and `navigation.interfaces.ts` import from `../types/navigation.types`. The folder is `model/`, not `types/`. The legacy build must work around this.
- The nav items point to MVC pages such as `/Tickets` and `/TimeKeeping/Index`. None of these pages exist in the new app yet. Per the master handoff, features are designed one at a time, so this document does not invent them (see Section 9, Decision 1).

---

## 4. Prerequisites

| Requirement | Check | Expected |
|---|---|---|
| Document 02 complete | Open [02-React-Foundation](../setup/02-React-Foundation.md) | Status Complete |
| `@/` alias works | `grep -n "@/" tsconfig.json` in `src/cgi-enterprise-ui` | Shows the `paths` entry |
| Dev server starts | `npm run dev` in `src/cgi-enterprise-ui` | Home page loads at `http://localhost:5173/` |
| Build passes | `npm run build` | Ends with no errors |

---

## 5. Current State Of The Theme (Read Before Step 2)

`src/index.css` currently has three parts:

1. `@import` lines for Tailwind, `tw-animate-css`, shadcn, and the Geist font. The Geist font is the shadcn default.
2. A `:root` block with shadcn's neutral colors (`--background`, `--primary`, and so on). Tailwind and shadcn read these.
3. A block of **starter variables** left over from the Vite template: `--text`, `--text-h`, `--bg`, `--code-bg`, `--accent`, `--accent-bg`, `--accent-border`, `--social-bg`, `--shadow`, `--sans`, `--heading`, `--mono`. These use purple (`170, 59, 255`). Nothing in shadcn reads them.

Document 02 said the starter colors were removed. They were not removed completely. Step 2 removes them. Step 2 checks that nothing still uses them first.

---

## 6. Steps

### 6.1 Theme Tokens

#### Step 1: Confirm The Font And Starting Palette

**What this step does:** The owner confirms the two theme choices in Section 9 (Decisions 2 and 3). Step 2 uses the answers.

**Files changed:** None.

**Why:** Colors and fonts are the first things users see. Every later component reads them, so they are decided first.

**How:** Answer Decisions 2 and 3 in Section 9.

**Expected result:** Both decisions show a choice in the Status column.

**Result:** The theme inputs are known.

---

#### Step 2: Add Brand Tokens And Remove The Starter Variables

**What this step does:** Adds the brand colors and font to Tailwind's `@theme inline` block. Removes the unused starter variables.

**Files changed:** `src/index.css` (changed). The shadcn `:root` block is not changed. The `.dark` block is removed in doc 00, Section 5.6.

**Why:** Tailwind v4 reads `@theme inline` and creates a class for each token. A token named `--color-brand` creates `text-brand`, `bg-brand`, and `border-brand`. Putting the colors here means the header, footer, and login page all use one source.

**How:** Follow [00 - Theme Primer](00-Theme-Primer.md) in this order:

1. Section 6.1: run the starter-token check. Expected result: no output.
2. Section 6.2: remove the starter element rules (`#root`, `h1`, `p`, `code`, and so on).
3. Section 6.3: remove the starter block in `:root` and the OS dark-mode block.
4. Section 6.4: apply the font decision (Source Sans 3, Decision 2 in Section 9).
5. Sections 6.5 and 7: add the brand tokens inside the existing `@theme inline` block.

Each group is checked before the next. The primer explains what every line does.

**Expected result:** `grep -n "brand" src/index.css` shows the new tokens. The starter purple does not appear anywhere. The file still starts with the Tailwind import.

**Result:** Tailwind creates the classes `text-brand`, `bg-brand`, `bg-card`, `bg-accent`, `text-foreground`, `border-border`, and `bg-footer`. The header uses these theme-aware names instead of fixed colors so text stays readable in dark themes. The font is set for the whole page.

---

### 6.2 Header Layout

#### Step 3: Add The shadcn Sheet Component

**What this step does:** Adds the side panel component used by the mobile menu.

**Files changed:** `src/components/ui/sheet.tsx` (created by the shadcn CLI).

**Why:** The mobile menu needs a panel that slides in from the left, traps focus, and closes on Escape. `Sheet` already does this. Writing it by hand would be error-prone.

**How:** In `src/cgi-enterprise-ui`, run:

```bash
npx shadcn@latest add sheet
```

**Expected result:** The command prints `src/components/ui/sheet.tsx`. The file exists.

**Result:** `Sheet`, `SheetTrigger`, `SheetContent`, and `SheetClose` can be imported from `@/components/ui/sheet`.

---

#### Step 4: Create The Navigation Item List

**What this step does:** Creates one file that lists the nav items. The file is empty at first.

**Files changed:** `src/config/nav-items.ts` (created).

**Why:** The header renders whatever list it is given. The list lives in one place, so adding a feature means adding one line here. The legacy list is not copied (see Section 3, issues).

**How:** Create `src/config/nav-items.ts` with this content:

```ts
// One entry per page in the app. Each feature adds its own entry when it is built.
import type { LucideIcon } from 'lucide-react'

export type NavItem = {
  label: string
  href: string
  icon?: LucideIcon
  // Set true to hide the item unless the user has the Admin role
  requiresAdmin?: boolean
}

export const navItems: NavItem[] = []
```

**Expected result:** The file exists. `npm run build` still passes.

**Result:** The list exists and is empty. The header shows only the brand until a feature adds an entry. Section 9, Decision 1 controls this.

---

#### Step 5: Create The Header Component

**What this step does:** Creates the header with the brand on the left and the nav links next to it. The links are shown only on wide screens.

**Files changed:** `src/components/layout/site-header.tsx` (created).

**Why:** The header is the top of every page. Its layout is simple, so it is one component with no state. The mobile menu is a separate component (Step 6) so the header stays readable.

**How:** Create `src/components/layout/site-header.tsx` with this content:

```tsx
import { Link } from '@tanstack/react-router'
import { MobileNav } from '@/components/layout/mobile-nav'
import { SettingsMenu } from '@/components/layout/settings-menu'
import type { NavItem } from '@/config/nav-items'

type SiteHeaderProps = {
    items?: NavItem[]
    userName?: string
    showSettings?: boolean
}

export function SiteHeader({
    items = [],
    userName,
    showSettings = false,
}: SiteHeaderProps) {
    return (
        <header className="sticky top-0 z-40 flex h-12 items-center border-b border-border bg-card px-4">
            <MobileNav items={items} showSettings={showSettings} />

            <Link to="/" className="ml-2 text-xl font-extrabold text-brand md:ml-0">
                CGI
            </Link>

            <nav className="ml-6 hidden items-center gap-1 md:flex">
                {items.map((item) => (
                    <Link
                        key={item.href}
                        to={item.href}
                        className="flex h-12 items-center border-b-2 border-transparent px-3 font-semibold text-foreground hover:bg-accent"
                        activeProps={{ className: 'border-brand bg-accent font-bold' }}
                    >
                        {item.label}
                    </Link>
                ))}
            </nav>

            <div className="ml-auto flex items-center gap-2 text-sm text-foreground">
                {userName && <span className="hidden sm:inline">Welcome, {userName}</span>}
                {showSettings && <SettingsMenu />}
            </div>
        </header>
    )
}
```

Notes on the code:

- `h-12` is 48 pixels. It matches the legacy header.
- `hidden md:flex` means the nav is hidden below 768 pixels and shown above it. The mobile menu takes over below that width.
- `activeProps` applies its classes when the link matches the current page. It replaces the legacy `isPathActive` function.
- The two class strings are written out in full on purpose (see Section 2.1).

**Expected result:** The file exists. `npm run build` shows an error only about the missing `mobile-nav` file. That error goes away in Step 6.

**Result:** The header is ready. It is not yet shown on any page.

---

### 6.3 Mobile Menu

#### Step 6: Create The Mobile Menu

**What this step does:** Creates a menu button for narrow screens. It opens a panel with the same nav items.

**Files changed:** `src/components/layout/mobile-nav.tsx` (created).

**Why:** Below 768 pixels there is no room for the nav links. A menu button keeps them reachable. The legacy app used the same approach at 900 pixels. This app uses 768 pixels, Tailwind's default, so the whole codebase uses one breakpoint.

**How:** Create `src/components/layout/mobile-nav.tsx` with this content:

```tsx
import { Link } from '@tanstack/react-router'
import { Menu } from 'lucide-react'
import { Button } from '@/components/ui/button'
import {
    Sheet,
    SheetClose,
    SheetContent,
    SheetTitle,
    SheetTrigger,
} from '@/components/ui/sheet'
import type { NavItem } from '@/config/nav-items'
import { useTheme } from '@/components/theme/use-theme'
import { THEMES, type ThemeId } from '@/config/themes'

type MobileNavProps = {
    items: NavItem[]
    showSettings: boolean
}

export function MobileNav({ items, showSettings }: MobileNavProps) {
    const { theme, setTheme } = useTheme()

    if (items.length === 0 && !showSettings) return null

    return (
        <Sheet>
            <SheetTrigger
                render={
                    <Button variant="ghost" size="icon" className="md:hidden" aria-label="Open menu" />
                }
            >
                <Menu />
            </SheetTrigger>
            <SheetContent side="left">
                <SheetTitle className="px-4 pt-4 text-foreground">Menu</SheetTitle>
                <nav className="flex flex-col gap-1 p-2">
                    {items.map((item) => (
                        <SheetClose
                            key={item.href}
                            render={
                                <Link
                                    to={item.href}
                                    className="flex items-center gap-2 rounded-md px-3 py-2 text-foreground hover:bg-accent"
                                    activeProps={{ className: 'font-bold bg-accent' }}
                                />
                            }
                        >
                            {item.icon && <item.icon className="size-4" />}
                            {item.label}
                        </SheetClose>
                    ))}
                </nav>
                {showSettings && (
                    <div className="flex flex-col gap-1 border-t border-border p-2">
                        <span className="px-3 py-1 text-xs font-semibold text-muted-foreground">Theme</span>
                        {THEMES.map((t) => (
                            <button
                                key={t.id}
                                type="button"
                                onClick={() => setTheme(t.id as ThemeId)}
                                aria-pressed={theme === t.id}
                                className={`flex items-center gap-2 rounded-md px-3 py-2 text-left text-foreground hover:bg-accent ${theme === t.id ? 'font-bold bg-accent' : ''}`}
                            >
                                {t.label}
                            </button>
                        ))}
                        <span className="mt-2 flex cursor-not-allowed items-center rounded-md px-3 py-2 text-muted-foreground opacity-50">
                            User Settings
                        </span>
                    </div>
                )}
            </SheetContent>
        </Sheet>
    )
}
```

Notes on the code:

- `if (items.length === 0 && !showSettings) return null` means nothing renders. A component that returns `null` renders nothing, like an empty Razor partial.
- The button's `aria-label` is "Open menu". The panel title is a `SheetTitle` reading "Menu". The panel uses the shadcn default width, so no width is set here.
- The Theme list in the panel reuses `useTheme()` from the theme primer (document 00). Each theme is a button with `aria-pressed` set to the active theme. Choosing a theme changes the page immediately and is remembered between visits.
- "User Settings" is a greyed-out `span` with `cursor-not-allowed`. It is not a menu item and does nothing when clicked.
- `SheetClose render={<Link/>}` makes each link close the panel when tapped. This project's shadcn components are built on Base UI, so they use `render` instead of Radix's `asChild`.
- `lucide-react` provides the icon. It is already installed by shadcn.

**Expected result:** The file exists. With `items` empty, no menu button appears.

**Result:** The mobile menu is ready. It appears once an item exists or when `showSettings` is true. When `showSettings` is true, the panel also lists the Theme choices and a greyed-out User Settings entry, so small-screen users can reach the same settings as the gear.

---

### 6.4 Settings Menu (Gear Icon)

**What this step does:** Adds a gear icon next to the user's name. It opens a menu with a Theme submenu and a display-only User Settings item.

**Concepts for a .NET developer:** A React component receives its inputs as props, the same way a Razor partial receives a model. The header does not know what the settings menu does. It only passes the props it was given.

#### Step 1: Add The Header Props

| Prop | Type | Default | Meaning |
|---|---|---|---|
| `userName` | `string \| undefined` | `undefined` | Name shown next to the gear. If empty, no gear is shown. |
| `showSettings` | `boolean` | `false` | Shows the gear and its menu. |

Both are optional. A page that does not pass them gets the plain header, so the header stays shared and reusable.

#### Step 2: Build The Menu Component

Use shadcn's `DropdownMenu` (install with `npx shadcn@latest add dropdown-menu`). The gear icon comes from `lucide-react`, which shadcn already uses.

The menu has two items:
1. **Theme** (submenu). Radio items for each theme in `src/config/themes.ts`. Selecting one calls the theme provider.
2. **User Settings** (display only). No action yet. Shown disabled so it is clearly a placeholder.

#### Step 3: Place The Gear In The Header

The gear sits to the right of the user name, in the header's right-hand group. On small screens the gear is still shown, and the same Theme list and User Settings entry also appear at the bottom of the mobile menu (Step 6).

**Result:** A gear icon appears next to the name when `showSettings` is true. Clicking it opens the menu.

**Decided:** "User Settings" is disabled until it has content.

---

### 6.5 Wire The Header Into The App

#### Step 7: Show The Header On Every Page

**What this step does:** Puts the header above the page content in the root route.

**Files changed:** `src/routes/__root.tsx` (changed).

**Why:** The root route wraps every page. Putting the header here means every page gets it with no extra code.

**How:** Replace the contents of `src/routes/__root.tsx` with:

```tsx
import { createRootRoute, Outlet } from '@tanstack/react-router'
import { SiteHeader } from '@/components/layout/site-header'
import { navItems } from '@/config/nav-items'

export const Route = createRootRoute({
  component: () => (
    <div className="flex min-h-screen flex-col">
      <SiteHeader items={navItems} showSettings />
      <Outlet />
    </div>
  ),
})
```

Notes on the code:

- `items={navItems}` passes the nav list from Step 4. `showSettings` turns on the gear icon and the Theme list in the mobile menu.
- `min-h-screen` makes the layout at least the height of the window. Document 02 adds the footer to the same layout with `mt-auto`.
- `<Outlet />` is where the current page appears. It is the same role as `@RenderBody()` in a Razor layout.

**Expected result:** Run `npm run dev`. Open `http://localhost:5173/`. The header shows the red **CGI** brand on the left and the gear icon on the right. The home card appears under it.

**Result:** The header shows on every page.

---

## 7. Verification

Run these in `src/cgi-enterprise-ui` unless stated otherwise.

| Check | Command or action | Expected result |
|---|---|---|
| Build | `npm run build` | Ends with no errors |
| Starter variables gone | `grep -rn "var(--accent\|var(--text\|var(--sans" src` | No output |
| Header height | Open the dev server. In browser dev tools, select the `header` element. | Computed height is 48 px |
| Brand color | Inspect the "CGI" text | Color is `rgb(226, 0, 26)` |
| Font | Inspect the body | Font family starts with the chosen font |
| Empty nav | Look at the header on a wide window | The brand and gear icon are shown. No nav links. |
| Mobile menu (test only) | Temporarily add two items to `navItems` (for example `{ label: 'Test', href: '/' }` and `{ label: 'Test 2', href: '/' }`). Resize the window below 768 pixels. | Menu button appears. Panel opens from the left with the default shadcn width and a "Menu" title. Clicking an item closes the panel. With `showSettings` set, the panel also lists all six themes; choosing one changes the page. User Settings is greyed out and not clickable. |
| Active link (test only) | With the two test items, open `/` | "Test" is bold on a light background (`bg-accent`). The wide-screen nav link has a red bottom border. The mobile link does not. |
| Remove test items | Set `navItems` back to `[]` | Menu button and links disappear again. |

The mobile and active-link checks use test items on purpose. The real list stays empty until a feature adds one.

---

## 8. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `text-brand` has no effect | Token name wrong | The token must be `--color-brand` inside `@theme inline`. Check spelling. |
| Header scrolls away | A parent element has `overflow: hidden` | Check `__root.tsx`. The header has `sticky`, so its parent must not clip it. |
| Active link is not bold | `activeProps` not set, or the path does not match | Confirm the `to` value equals the route path. |
| `Cannot find module '@/components/ui/sheet'` | Step 3 not run | Run `npx shadcn@latest add sheet`. |
| `Cannot find module '@/config/nav-items'` | Alias missing | See document 02, Step 6. |
| Font looks like the system font | Font package not imported, or `--font-sans` not set | Check Step 2, item 4. Restart `npm run dev`. |
| `Each child in a list should have a unique "key" prop` | Two items share a `to` value | Give each nav item a unique `to`. |

---

## 9. Owner Decisions

| # | Decision | Options | Recommended | Needed before | Status |
|---|---|---|---|---|---|
| 1 | Which nav items exist, and which show before sign-in | (a) Start empty. Each feature adds its item. (b) Copy the legacy list. | (a). Legacy pages do not exist in the new app. Showing them would lead to pages that do not work. | Step 4 | Decided: (a) |
| 2 | Font | (a) Source Sans 3, matches K2 users. (b) Geist, the shadcn default. | (a) | Step 2 | Decided: (a) |
| 3 | Starting palette | (a) Legacy colors (red `#e2001a`, slate text). (b) shadcn neutral palette, change later. | (a). Matches legacy. The full custom palette is still open in document 02, Decision 2. | Step 2 | Decided: (a) |
| 4 | Remove the starter variables in `index.css` | (a) Remove, after the grep check. (b) Keep. | (a) | Step 2 | Decided: (a) |

---

## 10. Source Control

| File or folder | Commit? | Why |
|---|---|---|
| `src/index.css` | Yes | Theme source |
| `src/components/ui/sheet.tsx` | Yes | Generated shadcn component. The project owns it. |
| `src/config/nav-items.ts` | Yes | App config |
| `src/components/layout/*.tsx` | Yes | App components |
| `src/routes/__root.tsx` | Yes | App route |
| `node_modules/` | No | Ignored by the root `.gitignore` |

---

## 11. Completion Checklist

- [ ] Decisions 1 to 4 answered in Section 9.
- [ ] Step 1: Font and palette confirmed.
- [ ] Step 2: Brand tokens added. Starter variables removed. The grep in Step 2 prints nothing.
- [ ] Step 3: `sheet.tsx` created.
- [ ] Step 4: `nav-items.ts` created with an empty list.
- [ ] Step 5: `site-header.tsx` created.
- [ ] Step 6: `mobile-nav.tsx` created.
- [ ] Step 7: `__root.tsx` shows the header. `npm run dev` shows the CGI brand.
- [ ] Verification table in Section 7 passed, including the test-item checks.
- [ ] Test items removed from `navItems`.

When every box is checked, continue to [02 - Footer](02-Footer.md).
