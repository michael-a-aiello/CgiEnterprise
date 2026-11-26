# 02 - React Foundation

Navigation: [Documentation Index](../README.md) | [Previous: 01 Environment And Solution](01-Environment-And-Solution.md) | [Next: 03 Backend Foundation](03-Backend-Foundation.md) (planned)

---

## 1. Purpose

This document creates the frontend project at `src/cgi-enterprise-ui` and ends with a working React shell in the browser. It sets up:

- React 19 with TypeScript
- Vite (dev server and build)
- Tailwind CSS v4
- shadcn/ui (Button, Card, Input)
- TanStack Router (file-based routes)
- TanStack Query
- Zustand
- A Vite proxy so the browser can call the API over HTTPS on `https://localhost:7116` without CORS issues

It does not add features, screens, or API calls. Those come later.

---

## 2. Concepts For A .NET Developer

| You know (.NET) | You will use (React/Node) | Notes |
|---|---|---|
| NuGet, `PackageReference` | npm, `package.json` `dependencies` | `npm install <pkg>` is like `dotnet add package`. |
| `packages.lock.json` | `package-lock.json` | Commit it. It pins exact versions, like a lock file should. |
| `.csproj` | `package.json` + `tsconfig.json` + `vite.config.ts` | `package.json` lists packages and scripts. Config files control compile and build. |
| `dotnet run` / Kestrel | `npm run dev` / Vite dev server | Vite serves the app with hot reload in the browser. |
| `dotnet build` | `npm run build` | Produces static files in `dist/`. |
| C# compiler | TypeScript compiler (type checking) | TypeScript is compiled to JavaScript. Types exist only at build time. |
| Razor component | React component (`.tsx` file) | A function that returns JSX (HTML-like markup in TypeScript). |
| ASP.NET routing / controllers | TanStack Router | The URL-to-screen map. With file-based routes, the file path is the URL. |
| `HttpClient` + caching layer | TanStack Query | Fetches server data and caches, refreshes, and retries it. |
| Singleton service holding state | Zustand store | Small shared client-side state (for example, "is the sidebar open"). Server data belongs in TanStack Query, not Zustand. |
| `appsettings.json` | Vite `.env` files | Config values. Only `VITE_*` variables reach the browser. Never put secrets here. |

Rule of thumb: **server data goes in TanStack Query, UI-only state goes in Zustand.**

---

## 3. Prerequisites

| Tool | Required | Check |
|---|---|---|
| Node.js LTS | Yes | `node -v` |
| npm | Yes (ships with Node) | `npm -v` |
| Rider | Yes (already installed) | Open the project from the `src/` folder or the solution |
| .NET dev HTTPS certificate | Needed for the proxy to work once the API runs (doc 03) | `dotnet dev-certs https --check` |

Verified on this machine during writing: Node `v26.2.0`, npm `11.13.0`.

If Node is missing or older than the current LTS, install it from <https://nodejs.org> (LTS installer) or with Homebrew: `brew install node`.

Check the version after installing:

```bash
node -v
npm -v
```

Expected: both print version numbers. Any Node 20.19+, 22.12+, or 24+ works with Vite 8. Node 26 is what this machine has.

---

## 4. Create The Frontend Project

Run from the repository root. The project goes in `src/` next to the .NET projects.

```bash
cd /Users/maiello/Dev/CgiEnterprise/src
npm create vite@latest cgi-enterprise-ui -- --template react-ts
```

When asked, accept the defaults. The scaffold creates `src/cgi-enterprise-ui/` with `index.html`, `package.json`, `vite.config.ts`, `tsconfig*.json`, and `src/`.

Install the scaffolded dependencies:

```bash
cd cgi-enterprise-ui
npm install
```

Expected: a `node_modules/` folder and `package-lock.json` appear. `node_modules/` is already ignored by the root `.gitignore`.

Verify the template runs before adding anything:

```bash
npm run dev
```

Expected output includes `VITE v8.x ready` and a local URL, usually `http://localhost:5173/`. Open it in a browser and confirm the Vite starter page appears. Stop the server with `Ctrl+C`.

---

## 5. Add Tailwind CSS v4

Tailwind v4 uses a Vite plugin. There is no `tailwind.config.js` in v4.

```bash
npm install tailwindcss @tailwindcss/vite
```

Edit `vite.config.ts` so it looks like this (the full file, including the TanStack Router plugin added in section 7):

```ts
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
})
```

Replace the contents of `src/index.css` with a single line:

```css
@import "tailwindcss";
```

Confirm `src/main.tsx` imports `./index.css`. The Vite template does this already.

---

## 6. Configure The Path Alias `@/`

shadcn/ui components use imports like `@/components/ui/button`. The alias must be set up in three places: TypeScript, Vite, and the shadcn tool.

Edit `tsconfig.app.json` and add these inside `compilerOptions`:

```json
"baseUrl": ".",
"paths": {
  "@/*": ["./src/*"]
}
```

Edit `vite.config.ts` to add `resolve` (full file shown in section 9):

```ts
import path from 'node:path'
```

and inside `defineConfig`:

```ts
resolve: {
  alias: {
    '@': path.resolve(__dirname, './src'),
  },
},
```

Note: `__dirname` works in Vite config files. If Rider marks it red, use `fileURLToPath(new URL('./src', import.meta.url))` instead.

---

## 7. Add TanStack Router (File-Based Routes)

File-based routing means every file under `src/routes/` becomes a URL. A generated file, `src/routeTree.gen.ts`, wires them together. You never edit that generated file.

```bash
npm install @tanstack/react-router
npm install -D @tanstack/router-plugin
```

Add the router plugin to `vite.config.ts`. It must come **before** `react()`:

```ts
import { tanstackRouter } from '@tanstack/router-plugin/vite'
```

```ts
plugins: [tanstackRouter({ target: 'react', autoCodeSplitting: true }), react(), tailwindcss()],
```

Create the root route at `src/routes/__root.tsx`:

```tsx
import { createRootRoute, Outlet } from '@tanstack/react-router'

export const Route = createRootRoute({
  component: () => <Outlet />,
})
```

Create the home route at `src/routes/index.tsx`:

```tsx
import { createFileRoute } from '@tanstack/react-router'

export const Route = createFileRoute('/')({
  component: HomePage,
})

function HomePage() {
  return <h1 className="p-8 text-2xl font-semibold">CgiEnterprise</h1>
}
```

Replace `src/main.tsx` with a router-based entry point:

```tsx
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { RouterProvider, createRouter } from '@tanstack/react-router'
import { routeTree } from './routeTree.gen'
import './index.css'

const router = createRouter({ routeTree })

declare module '@tanstack/react-router' {
  interface Register {
    router: typeof router
  }
}

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <RouterProvider router={router} />
  </StrictMode>,
)
```

Delete `src/App.tsx` and `src/App.css` (the template files, no longer used). Delete `src/assets/react.svg` only if nothing imports it.

Run `npm run dev` once. The plugin generates `src/routeTree.gen.ts`. Expected: the file appears and the home page shows "CgiEnterprise" in the browser.

---

## 8. Add shadcn/ui (Button, Card, Input)

shadcn/ui is not a package you import from. It copies component source code into your project under `src/components/ui/`. You own that code after it is copied.

Initialize it. The command asks questions about style, base color, and paths. Accept defaults except where noted below.

```bash
npx shadcn@latest init
```

Answers to use:
- Preset or style: default (any is fine, but stay consistent)
- Base color: neutral (or any, the owner decides at review)
- CSS file: `src/index.css`
- Import alias for components: `@/components`
- Import alias for utils: `@/lib/utils`

If the prompts differ from this list, stop and tell me before continuing. The tool may edit `tsconfig`, `vite.config.ts`, and `src/index.css`. Check those files after it finishes.

Add the three starter components:

```bash
npx shadcn@latest add button card input
```

Expected: files appear under `src/components/ui/` (`button.tsx`, `card.tsx`, `input.tsx`) and `src/lib/utils.ts`.

Use them on the home page to prove the import path works. Update `src/routes/index.tsx`:

```tsx
import { createFileRoute } from '@tanstack/react-router'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'

export const Route = createFileRoute('/')({
  component: HomePage,
})

function HomePage() {
  return (
    <main className="mx-auto max-w-md p-8">
      <Card>
        <CardHeader>
          <CardTitle>CgiEnterprise</CardTitle>
        </CardHeader>
        <CardContent className="flex flex-col gap-4">
          <Input placeholder="Search" />
          <Button>Continue</Button>
        </CardContent>
      </Card>
    </main>
  )
}
```

---

## 9. Add TanStack Query And Zustand

Install both:

```bash
npm install @tanstack/react-query zustand
```

Create the query client and provider in `src/main.tsx`. Add these imports and wrap the existing `RouterProvider`:

```tsx
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'

const queryClient = new QueryClient()
```

```tsx
<StrictMode>
  <QueryClientProvider client={queryClient}>
    <RouterProvider router={router} />
  </QueryClientProvider>
</StrictMode>
```

Create one example Zustand store at `src/stores/ui-store.ts` to show the pattern. It holds UI-only state:

```ts
import { create } from 'zustand'

type UiState = {
  sidebarOpen: boolean
  toggleSidebar: () => void
}

export const useUiStore = create<UiState>((set) => ({
  sidebarOpen: true,
  toggleSidebar: () => set((state) => ({ sidebarOpen: !state.sidebarOpen })),
}))
```

This store is not used by any screen yet. It exists so the pattern is in place. Feature work will decide what state lives here.

---

## 10. Configure The API Proxy

The browser must call the API on the same origin as the frontend. Vite forwards any request starting with `/api` to the backend, so `fetch('/api/...')` works from the browser without CORS setup.

Add `server` to `defineConfig` in `vite.config.ts`:

```ts
server: {
  proxy: {
    '/api': {
      target: 'https://localhost:7116',
      changeOrigin: true,
      secure: false,
    },
  },
},
```

Why `secure: false`: the .NET development certificate is self-signed on your machine. It is only relaxed for the local dev proxy. It is not a production setting.

Expected: nothing changes in the browser yet. The proxy only matters when the API is running (doc 03). Until then, requests to `/api` fail with a proxy error, which is correct at this stage.

---

## 11. Final `vite.config.ts`

For reference, after sections 5 through 10 the file should look like this:

```ts
import path from 'node:path'
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'
import { tanstackRouter } from '@tanstack/router-plugin/vite'

export default defineConfig({
  plugins: [tanstackRouter({ target: 'react', autoCodeSplitting: true }), react(), tailwindcss()],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    },
  },
  server: {
    proxy: {
      '/api': {
        target: 'https://localhost:7116',
        changeOrigin: true,
        secure: false,
      },
    },
  },
})
```

If shadcn added its own `resolve.alias` or `plugins` lines during init, merge them with this file. Do not keep two `resolve` or two `plugins` keys.

---

## 12. Verification

Run each command from `src/cgi-enterprise-ui`.

### 12.1 Type check and build

```bash
npm run build
```

Expected: ends with `built in ...` and creates `dist/`. No TypeScript errors.

### 12.2 Lint

The template includes ESLint:

```bash
npm run lint
```

Expected: no errors. Warnings about generated files (such as `routeTree.gen.ts`) are acceptable only if the template already lists them in its ESLint config. Tell me about any other warnings.

### 12.3 Dev server and page render

```bash
npm run dev
```

Open `http://localhost:5173/` in a browser.

Expected:
- A card titled "CgiEnterprise" with an input and a button.
- Browser console has no red errors.
- Stop the server with `Ctrl+C`.

### 12.4 Confirm generated and ignored files

```bash
cd /Users/maiello/Dev/CgiEnterprise
git status --short src/cgi-enterprise-ui
git check-ignore -v src/cgi-enterprise-ui/node_modules src/cgi-enterprise-ui/dist
```

Expected:
- `git status` lists source files and `package-lock.json`. It does not list `node_modules` or `dist`.
- `git check-ignore` prints a matching rule for both paths.
- `src/routeTree.gen.ts` is generated and should be committed (the app needs it to build).

---

## 13. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `Cannot find module '@/components/ui/button'` | Alias missing in one of the three places | Check section 6 (`tsconfig.app.json`) and section 11 (`vite.config.ts`). |
| Page is blank, no error | Route tree not generated | Stop `npm run dev` and start it again. Confirm `src/routeTree.gen.ts` exists. |
| Tailwind classes do nothing | `@import "tailwindcss";` missing or `index.css` not imported | Check section 5 and `src/main.tsx`. |
| `/api` requests return proxy errors | API not running | Expected until doc 03. Start the API later and retry. |
| Proxy error mentioning certificate | Dev cert not trusted | Run `dotnet dev-certs https --trust` once. |
| `node` or `npm` not found in Rider terminal | Rider started before Node was installed | Restart Rider. |

---

## 14. Owner Decisions

Decisions confirmed during planning:

| # | Decision | Choice |
|---|---|---|
| 1 | Package manager | npm |
| 2 | TanStack Router style | File-based routes under `src/routes/` |
| 3 | API proxy target | `https://localhost:7116` |
| 4 | Starter shadcn components | Button, Card, Input |
| 5 | Language and build tool | TypeScript and Vite |

---

## 15. Completion Checklist

- [ ] Node and npm versions printed.
- [ ] `src/cgi-enterprise-ui` created with Vite React TypeScript template.
- [ ] Tailwind v4 working (`@import "tailwindcss";`).
- [ ] `@/` alias works in TypeScript and Vite.
- [ ] TanStack Router file-based routes generate `routeTree.gen.ts`.
- [ ] shadcn/ui Button, Card, and Input imported on the home page.
- [ ] TanStack Query provider wraps the app.
- [ ] Zustand store file exists.
- [ ] Vite proxy configured for `/api` to `https://localhost:7116`.
- [ ] `npm run build` passes.
- [ ] `npm run lint` passes.
- [ ] `npm run dev` renders the home page with no console errors.
- [ ] `node_modules` and `dist` are ignored by Git.
- [ ] Doc 02 status set to Complete in the documentation index.
