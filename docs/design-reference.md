# Design reference

The frontend follows the team's Figma file: <https://www.figma.com/design/Soicf2T36CrEnfN0iFqh7W/Untitled>
(one page, about sixty frames in four groups: login, new sale / point of sale, sales history, sales
returns).

## What the mockups show, and what was copied

- **Direction**: Arabic, right-to-left. The login frame puts the form on the right and the image on
  the left, which confirms RTL for the whole app.
- **Palette**: deep navy (`#0b2545` / `#12335c`) for brand and primary actions, white cards on a light
  grey page (`#f4f6fa`), thin grey borders, a green accent on the logo leaf, and a soft red
  (`#fdecec` / `#c0392b`) for the error state.
- **Shapes**: pill-shaped inputs and buttons, generous corner radius on cards (18–22px), soft
  shadows, thin line icons.
- **Login screen**: split card, logo above the title, title `نظام إدارة الصيدلية`, subtitle
  `تسجيل الدخول للمتابعة`, username and password fields with an icon inside, the error box with a
  bold line and a second explanatory line, and the primary button that reads `إعادة المحاولة` after a
  failed attempt. The frontend reproduces that structure and those states.
- **Typography**: Cairo, weights 400–800.

## What is not from the mockups

The mockups cover login, point of sale, sales history and sales returns. They do not contain item or
inventory management screens, so the items list, the item form and the stock batch screens reuse the
same tokens (navy headers, pill controls, card tables, status badges) rather than copying a frame.
When the POS and returns slices are built, their frames are the reference.

The items and inventory screens in this pass are a starting point for review against the mockups, not
a claim that they match a frame that does not exist yet.
