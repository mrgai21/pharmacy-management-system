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

## Point of sale and sales history

- **New sale group**: sidebar with the logo, the cashier chip, a prominent "+ بيع جديد" action and
  grouped navigation (المبيعات / المخزون / التقارير / المالية / العملاء); page title "بيع جديد" with the
  breadcrumb; a search card that returns matching items with their price and a "+" action; the
  invoice lines table (الصنف، السعر، الكمية، الخصم، الإجمالي، الوحدة); and a "ملخص البيع" panel with the
  item count, total quantity, total discount, final total, a segmented payment control (كاش / فيزا),
  the amount paid, the change, "إتمام البيع" and "إلغاء العملية". The confirmation dialog
  ("تأكيد البيع" with the total) is reproduced. The POS screen follows that structure.
- **Sales history group**: three summary cards (إجمالي المبيعات، عدد عمليات البيع، متوسط قيمة العملية),
  the "بحث وتصفية" card (search, date range, payment method), the table with the invoice number, date,
  customer, item count, payment, total and status, and a footer count. The history screen follows it,
  and the sale detail panel shows the batch each line came from.

Two deliberate differences from the mockups:

- The mockups print amounts in **ر.س** (Saudi riyal). The pharmacy is in Egypt, so the interface uses
  **ج.م**.
- The mockups' line table shows a batch/expiry column; the till does not choose a batch, the system
  does (first expiry, first out), so the POS hides it and the sale detail shows which batches were
  taken.

## What is not from the mockups

The mockups cover login, point of sale, sales history and sales returns. They do not contain item or
inventory management screens, so the items list, the item form and the stock batch screens reuse the
same tokens (navy headers, pill controls, card tables, status badges) rather than copying a frame.
The returns group is the reference for the returns slice, which is not built yet.

The items and inventory screens in this pass are a starting point for review against the mockups, not
a claim that they match a frame that does not exist yet.
