# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Status

Past the initial scaffolding stage: routing lives in `src/routes.tsx` as a `createBrowserRouter` route-object array (MSAL-gated via `RequireAuth`, `AppLayout` shell, pages lazy-loaded per route) — `App.tsx` just renders `<RouterProvider router={router} />`. `main.tsx` wraps `App` in `MsalClientProvider` and `QueryProvider`. A few directories under `src/` still exist only as empty placeholder files staking out an intended structure (see "Scaffolded but empty" below) — don't assume those specific files contain working code.

This `Frontend/` directory is one part of the larger `IncidentIQ` repo, which also contains a `Backend/` (.NET 10 Clean Architecture API — see `../Backend/.claude/guidelines/architecture.md`) and a root `docker-compose.yml` for local orchestration.

## Guidelines

The following guidelines provide standards and conventions for development in this project — check them before adding structure or picking a pattern, since several codify intended direction (e.g. tech not yet installed) rather than what's already in use:

- [Architecture Guidelines](./.claude/guidelines/architecture.md) — folder structure (`pages`, `components`, `features`, `providers`, `lib`) and where new code goes
- [Coding Standards](./.claude/guidelines/coding-standards.md) — TypeScript/React conventions and the intended tech stack (axios, TanStack Query, Redux Toolkit, shadcn)
- [Styling Guidelines](./.claude/guidelines/styling.md) — theme file layout (`palette`, `tokens`), light/dark theming, and which color tokens/Tailwind classes to use

**DO NOT** add test cases for now

<!--
- [Unit Testing Guidelines](./.claude/guidelines/unit-testing.md)
- [Integration Testing Guidelines](./.claude/guidelines/integration-testing.md)
-->

## Commands

Run from this `Frontend/` directory:

- `npm run dev` — start the Vite dev server with HMR
- `npm run build` — type-check via project references (`tsc -b`) then production-build with Vite
- `npm run lint` — run ESLint over the whole project
- `npm run preview` — serve the production build locally

There is no test runner configured yet — see [Unit Testing Guidelines](./.claude/guidelines/unit-testing.md) and [Integration Testing Guidelines](./.claude/guidelines/integration-testing.md) for intended direction.

## Toolchain notes

- **Vite + Rolldown**: `vite.config.ts` uses `@vitejs/plugin-react` together with `@rolldown/plugin-babel` running the `reactCompilerPreset()` — the React Compiler is active (see [Coding Standards](./.claude/guidelines/coding-standards.md) for what that means for your code).
- **TypeScript project references**: `tsconfig.json` has no compiler options itself and just references `tsconfig.app.json` (for `src/`, DOM lib, bundler resolution) and `tsconfig.node.json` (for `vite.config.ts`, Node lib) — see [Coding Standards](./.claude/guidelines/coding-standards.md) for the strictness flags this enables and what they require of your code.
- **Docker/nginx**: `Dockerfile` and `nginx.conf` exist for containerized production serving (SPA fallback to `index.html`), but `Dockerfile` is currently empty.

## Structure

`src/main.tsx` mounts `App` (`src/App.tsx`) into `#root`, wrapped in `MsalClientProvider` and `QueryProvider`. `App.tsx` renders the router from `src/routes.tsx`. See [Architecture Guidelines](./.claude/guidelines/architecture.md) for the full intended folder layout (`pages`, `components`, `features`, `providers`, `lib`, `config`) and the routing convention.

`@azure/msal-browser`, `@azure/msal-react`, `@tanstack/react-query`, `axios`, and `react-router` are now in `package.json` and in use (`RequireAuth`, `authConfig.ts`, `msal-provider.tsx`, `query-provider.tsx`, `httpClient.ts`). `@reduxjs/toolkit` and `shadcn` are still not installed — those tech-stack choices in the coding standards remain placeholders.

### Scaffolded but empty

These files still exist as 0-byte placeholders with no implementation yet: `src/features/feature1/api.ts`, `src/features/feature1/IFeature1.ts`, `src/lib/utils.ts`, `.env`. (`src/pages/Home.tsx` has been removed in favor of `src/pages/Dashboard.tsx`; `src/config/authConfig.ts`, `src/lib/api/httpClient.ts`, `src/providers/msal-provider.tsx`, `src/providers/query-provider.tsx`, `Dockerfile`, and `.env.local` are now implemented.)
