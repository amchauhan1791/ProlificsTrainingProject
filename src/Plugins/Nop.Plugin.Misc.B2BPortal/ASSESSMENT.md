# Final assessment: B2B Portal 2.00 "Quick order"

Day 10 of the HSOP nopCommerce 4.70 developer training.

Work alone or in pairs on your own copy of the `Day-10` branch. Time: about 3 hours. At the end, each person or pair gets 10 minutes to demo and walk through the code.

## The business need

HSOP buyers often know exactly what they want: a list of SKUs and quantities from their own system or an e-mail. Searching for each product one by one is slow. They want to paste the list once and have it added to the cart.

## What to build

Add a **Quick order** page to the B2B Portal plugin and raise the version to **2.00**.

### Part A: core (must have)

1. **Page.** Add a public page at `b2b-portal/quick-order` with its own route in `RouteProvider`. Only customers who can open the portal may use it; reuse `IB2BAccountService.CanAccessPortalAsync`. Guests are sent to the login page.
2. **Input.** Add a text area with one line per product in the form `SKU, quantity` (for example `AP_MBP_13, 2`). If a line has no quantity, use 1.
3. **Processing.** For each line:
   - find the product by SKU with `IProductService`;
   - check that the product is published, visible in the **current store** (store mapping) and allowed for the **current customer** (ACL), using the core services;
   - add it to the cart with `IShoppingCartService.AddToCartAsync` and show any warnings it returns, such as minimum quantity or out of stock.
4. **Result.** Show a table with one row per line: SKU, product name, quantity, unit price (the price the customer really pays, including contract prices from Day 6) and status (`Added` or the reason it was not added). Add a link to the cart.
5. **Settings.** Add `MaxQuickOrderLines` (default 50) to `B2BPortalSettings`. It must work per store, so the B2B Store can allow more lines than the Main Store. Show it on the Configure page with the store selector.
6. **Upgrade.** Raise `plugin.json` to 2.00. Add the new settings and locale resources in `UpdateAsync` (and `InstallAsync`) so an existing 1.90 installation upgrades without being reinstalled.

### Part B: pick at least two

- **Saved lists.** Add a `B2BQuickOrderList` entity (customer, store, name, lines, created on) with an `UpgradeTo200Migration`. Let the buyer save the pasted list and reorder it with one click.
- **Header link.** Add a link to Quick order in the portal widget, shown only to customers who can open the portal (Day 5).
- **Permission.** Add a new permission, "Use quick order", and map it to the HSOP B2B Buyer role on install (Day 7).
- **ERP stock check.** Before adding to the cart, ask the ERP for stock and show it in the result table. Use the typed `HttpClient` pattern from Day 8. If the ERP is down, still add the products and show "stock unknown".
- **Diagnostics.** Add a check to the Diagnostics page, for example "Quick order used in the last 24 h", or a warning when `MaxQuickOrderLines` is higher than 500.
- **Logging.** Log one information entry per quick order (customer, store, lines added and lines rejected), starting with the `B2B Portal` prefix so System > Log can filter on it.

## Rules

- Do not change nopCommerce core code (`Libraries`, `Presentation`). Everything goes in the plugin.
- Use nopCommerce services (`IProductService`, `IStoreMappingService`, `IAclService`, `IShoppingCartService`, `IPriceCalculationService`, `IWorkContext`, `IStoreContext`). Do not write your own SQL for things these services already do.
- Use no hard-coded text in views. Use locale resources with the `Plugins.Misc.B2BPortal.` prefix.
- Load data in bulk. For example, use `GetProductsBySkuAsync` for the whole list, not one query per line.

## How it is assessed

| Area | What we look at | Points |
| --- | --- | --- |
| Works | Part A works in both stores, for a buyer, a guest and a customer without access | 30 |
| Correct use of nopCommerce | Store mapping, ACL, contract price and cart warnings come from core services; settings are per store | 20 |
| Plugin lifecycle | Upgrade 1.90 to 2.00 works without a reinstall; uninstall removes what install added | 15 |
| Part B | Two or more items, each working end to end | 15 |
| Code quality | Plugin conventions (folders, `B2BPortalDefaults`, async, DI); no N+1 queries; no hard-coded text | 10 |
| Demo and explanation | Can explain why the code is written this way and how to troubleshoot it | 10 |
| **Total** | | **100** |

Pass mark: 60.

## Test data

- Sample customers use the password `123456`.
- Products limited to one store: `AP_MBP_13` (Main Store only) and `M8_HTC_5L` (B2B Store only). Paste both in each store and check that the result differs.
