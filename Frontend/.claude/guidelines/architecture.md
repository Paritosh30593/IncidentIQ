# Frontend Architecture Guidelines

## Status

Early scaffolding. Treat anything below as intended direction, not an established pattern to imitate blindly — verify a file has real content before copying its shape.

## Structure

The IncidentIQ frontend follows a layered architecture pattern:

```plaintext
src/
├── pages/          # Page route-level components. Pages load asynchronously for routing and bundle splitting
|   └── <PageName>/
|       ├── index.ts            # export { <PageName> } from './<PageName>' — same convention as components/
|       ├── <PageName>.tsx
|       └── <PageName>.route.ts   # RouteObject(s) for this page: path(s) + `lazy` loader. Must NOT statically import the page component — only dynamically via `import()` inside `lazy` — so routes.tsx can import this file eagerly without pulling in the page's code.
├── components/      # Shared and UI components
|   ├── common/      # Shared common components used across pages (Navbar, Footer, Sidebar, etc.) — **only** this category goes here.
|   |   └── <ComponentName>/
|   |       ├── index.ts
|   |       ├── <ComponentName>.tsx
|   |       └── <ComponentName>.module.css
|   └── ui/          # Reusable, generic UI primitives (buttons, inputs, modals, etc.) — **only** this category goes here.
|       └── <ComponentName>/
|           ├── index.ts
|           ├── <ComponentName>.tsx
|           └── <ComponentName>.module.css
├── features/                   # Feature-specific modules, each containing API calls, types, and hooks
|   └── <FeatureName>/
|       ├── api.ts              # All API calls for the feature using axios (Endpoint function naming convention: <type><Entity><Action|Params> e.g., getUserAll, getUserByIdAndName, createUser, updateUser, deleteUser, ...). Should use the shared axios instance from `src/lib/api/httpClient.ts`.
|       ├── I<FeatureName>.ts   # Entity Type definitions for the feature (e.g., IUser, IPost corresponds to backend DTO models)
|       ├── components/         # Feature-specific components used only within this feature.
|       |   └── <ComponentName>/
|       |       ├── index.ts
|       |       ├── <ComponentName>.tsx
|       |       └── <ComponentName>.module.css
|       ├── lib/                # (optional) Feature-specific library code (helpers, utilities, etc.)
|       |   └── <HelperName>.ts
|       └── hooks/              # TanStack Query hooks for the feature.
|           └── use<FeatureName><Action>.ts # Hook naming convention: use<Entity><Action|Endpoint Params>.ts e.g., useUserAll, useUserByIdAndName, useCreateUser, useUpdateUser, useDeleteUser, ...
├── providers/              # app-wide context providers, one file per concern (auth, query client, etc.).
├── lib/                    # Shared, cross-feature library code (e.g., API instances, utility helpers)
|   ├── api/                # Shared global API instances
|   |   └── httpClient.ts
|   └── utils.ts            # Shared, cross-feature utility helpers. Feature-specific helpers stay inside the feature folder.
├── config/                 # App configuration (e.g., MSAL)
└── routes.tsx              # Route tree: createBrowserRouter route-object array, rendered via <RouterProvider> in App.tsx
```

## Principles

- Keep feature code self-contained under `src/features/<feature>/`; avoid cross-feature imports where a shared abstraction in `src/lib/` would do instead.
- Route-level concerns (data fetching orchestration, layout) belong in `src/pages/`; presentational/reusable pieces belong in `src/components/` or the owning feature.
- This app talks to the `Backend/` .NET API — see `../Backend/.claude/guidelines/architecture.md` for the server-side shape.

## Routing

- `src/routes.tsx` owns the overall route *tree shape* (which pages sit under which guard/layout) as a `createBrowserRouter` route-object array (not JSX `<Routes>/<Route>`). `App.tsx` only renders `<RouterProvider router={router} />` — it has no route definitions of its own.
- Each page owns its own route config, colocated inside its folder as `<PageName>.route.ts` (see Structure above), exporting a `RouteObject` (or `RouteObject[]` if the page answers multiple paths) with its `path` and a `lazy` loader: `lazy: async () => { const { X } = await import('./X'); return { Component: X }; }`. This keeps the page's path and lazy-loading next to the page itself as the page count grows, instead of every page's wiring piling up inside `routes.tsx`.
- Critical constraint: a `<PageName>.route.ts` file must only reference its page component through the dynamic `import()` inside `lazy` — never a static `import { X } from './X'` at the top of the file, and never via the folder's `index.ts` (which re-exports the component eagerly). A static import would pull the page's code into whatever imports the route file (i.e. `routes.tsx`), defeating the code-splitting the `lazy` field exists for.
- `routes.tsx` imports each page's exported route(s) directly from `<PageName>/<PageName>.route` and composes them into the tree — nesting auth/layout wrapping as parent routes with `children` (`RequireAuth` wraps `AppLayout` wraps the page routes), same effect as the old nested `<Route>` elements, expressed as the object form. Adding a new page is then: add a `<PageName>/` folder with `<PageName>.tsx` + `<PageName>.route.ts` + `index.ts`, then one import + one entry in `routes.tsx`'s children array.

See [Coding Standards](./coding-standards.md) for the tech choices (axios, TanStack Query, Redux Toolkit) and code style used within this structure.
