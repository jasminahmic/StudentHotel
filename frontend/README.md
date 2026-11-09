# Student Hotel – frontend

Angular 21 + Angular Material. See the [main README](../README.md) for the whole project and how to start it.

## Commands

```bash
npm install
npm start            # ng serve, http://localhost:4200 (API: https://localhost:7260)
npm run build        # production build into dist/
npm run build:pwa    # same production build, used for the PWA demo
npm run serve:pwa    # serves the build on http://localhost:4200 with the service worker
```

## Structure (src/app)

| Folder | Contents |
| --- | --- |
| `core/` | Auth (facade, storage, guard), interceptors (auth, loading bar, offline cache, error logging), offline/PWA services, base classes for lists and forms |
| `api-services/` | One service + models per backend controller |
| `modules/` | Lazy-loaded areas: `public` (landing page), `auth`, `admin`, `reception`, `student`, `kitchen`; `accommodation` = pages shared by admin and reception; `shared` = shared components (role shell, confirm dialog, paginator, language switcher) |

## Conventions

- Texts are translated: `public/i18n/en.json` and `bs.json` (ngx-translate).
- Colours: teal `#1f5b6b` + amber `#f2a541`. The Material theme is in `src/_theme-colors.scss` + `src/styles.scss`.
- Keep component styles under 4 kB: share colours/mixins through a partial, split big pages into child components.
- The root `AppModule` stays small (only the loading bar); everything else is in the lazy areas.
