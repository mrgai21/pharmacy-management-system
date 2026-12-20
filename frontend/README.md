# Frontend — React + Vite (plain JavaScript)

The pharmacy's screens in Arabic, right to left. The app is plain JavaScript: `.jsx` for components,
`.js` for everything else. There is no TypeScript, no tsconfig and no build-time type check; Vite
compiles and bundles.

```bash
npm install
npm run dev                    # http://localhost:5173
npm run build                  # production build into dist/
npm run preview                # serve the build (port 4173)
npm run lint                   # oxlint
```

## Layout

```
src/
  main.jsx            entry point
  App.jsx             routes
  api/client.js       fetch wrapper: token, errors, every endpoint the screens use
  auth/               sign-in and the session context
  components/         layout, sidebar, icons, route guard
  pages/              one file per screen
  index.css           design tokens and components (navy, white cards, pill inputs)
```

Screens: login, point of sale, sales history, purchases, suppliers, items and item form, the item's
stock batches, inventory, staff, and the users screen (by URL only).

## Notes

- The API base URL comes from `VITE_API_URL`; without it the app talks to `http://localhost:5251`,
  which is the port the API's `http` profile listens on
  (`backend/src/Pharmacy.Api/Properties/launchSettings.json`).
- If you create a `.env.local`, it wins over the default in `src/api/client.js`, and Vite only reads it
  when the dev server starts — so restart `npm run dev` after changing it.
- The API only accepts the origins listed in `Cors:AllowedOrigins`
  (`backend/src/Pharmacy.Api/appsettings.json`): `http://localhost:5173` and `http://127.0.0.1:5173`.
  Opening the dev server on another port means adding that origin there and restarting the API.
- Money is shown in ج.م. The mockups show ر.س; the pharmacy is in Egypt.
- Every screen is right to left (`dir="rtl"` on `<html>`), and the tables and forms follow the mockups'
  layout: sidebar on the right, white cards on a light grey page, navy headings.
