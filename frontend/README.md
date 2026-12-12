# Frontend — React + Vite (plain JavaScript)

The pharmacy's screens in Arabic, right to left, styled after the team's Figma mockups. The app is
plain JavaScript: `.jsx` for components, `.js` for everything else. There is no TypeScript, no tsconfig
and no build-time type check; Vite compiles and bundles.

```bash
npm install
cp .env.example .env.local     # VITE_API_URL, defaults to http://localhost:5199
npm run dev                    # http://localhost:5173
npm run build                  # production build into dist/
npm run preview                # serve the build
npm run lint                   # oxlint
```

## Layout

```
src/
  main.jsx            entry point
  App.jsx             routes
  api/client.js       fetch wrapper: token, errors, every endpoint the screens use
  auth/               sign-in and the session context
  components/         layout, sidebar, shift context and indicator, icons, route guard
  pages/              one file per screen
  index.css           design tokens and components (navy, white cards, pill inputs)
```

Screens: dashboard, items and item form, stock batches, inventory, point of sale, sales history,
prescriptions, patients (list and registration/edit with the chronic diseases), purchases, returns,
shifts and the drawer handover, reports, activity log, backup, staff, login.

## Notes

- The API base URL comes from `VITE_API_URL`; without it the app talks to `http://localhost:5199`.
- Money is shown in ج.م. The mockups show ر.س; the pharmacy is in Egypt.
- Every screen is right to left (`dir="rtl"` on `<html>`), and the tables and forms follow the mockups'
  layout: sidebar on the right, white cards on a light grey page, navy headings.
