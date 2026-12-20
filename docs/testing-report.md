# AyoraStyleHub Testing Report

## Automated Tests

Automated tests were created in the `AyoraStyleHub.Tests` xUnit project.

| No. | Test Case | Result |
|---:|---|---|
| 1 | Product uses discount price when discount is valid | Passed |
| 2 | Product uses regular price when discount is missing | Passed |
| 3 | Product is in stock when variant stock exists | Passed |
| 4 | Product is out of stock when all variant stock is zero | Passed |
| 5 | Variant display name combines size and color | Passed |
| 6 | Cart item line total multiplies price and quantity | Passed |
| 7 | Cart subtotal adds all items | Passed |
| 8 | Checkout adds delivery fee below free-delivery target | Passed |
| 9 | Checkout gives free delivery at Rs. 5,000 | Passed |
| 10 | Cart calculates free-delivery progress | Passed |
| 11 | Order item line total multiplies price and quantity | Passed |
| 12 | Outfit bundle total adds all products | Passed |
| 13 | Empty checkout has zero total | Passed |

**Automated test result: 13 passed, 0 failed.**

## Manual Testing

| No. | Module | Test Case | Result |
|---:|---|---|---|
| 1 | Home | Home page loads hero, categories, new arrivals, sale products, women, men, and outfit bundles | Passed |
| 2 | Navigation | Navbar search, category strip, account dropdown, and icons display correctly | Passed |
| 3 | Shop | Product search by name, SKU, brand, and category works | Passed |
| 4 | Shop | Category filter works | Passed |
| 5 | Shop | Audience filter works | Passed |
| 6 | Shop | Season and occasion filters work | Passed |
| 7 | Shop | Product type and fit filters work | Passed |
| 8 | Shop | Size and color filters work | Passed |
| 9 | Shop | Price range filter works | Passed |
| 10 | Shop | In-stock, sale-only, and new-arrival filters work | Passed |
| 11 | Shop | Sorting and pagination work | Passed |
| 12 | Product Details | Product image, price, stock, fabric, size guide, and care instructions display | Passed |
| 13 | Product Details | Size and color variant selection works | Passed |
| 14 | Authentication | New customer registration works | Passed |
| 15 | Authentication | Customer login and logout work | Passed |
| 16 | Authentication | Admin login redirects to admin dashboard | Passed |
| 17 | Authentication | Password eye icon shows and hides password | Passed |
| 18 | Guest Access | Guest must login before cart, wishlist, Buy Now, and checkout | Passed |
| 19 | Cart | Add product with selected variant to shopping bag | Passed |
| 20 | Cart | Quantity increase and decrease work | Passed |
| 21 | Cart | Remove item and clear bag work | Passed |
| 22 | Cart | Free-delivery progress and delivery fee calculate correctly | Passed |
| 23 | Wishlist | Add product to style wishlist | Passed |
| 24 | Wishlist | Priority and sale-alert preference update | Passed |
| 25 | Wishlist | Move wishlist product to shopping bag | Passed |
| 26 | Outfit Bundles | Bundle filters and details display correctly | Passed |
| 27 | Outfit Bundles | Complete outfit can be added to shopping bag | Passed |
| 28 | Checkout | Buy Now opens single-product checkout | Passed |
| 29 | Checkout | Saved address can be selected | Passed |
| 30 | Checkout | New address can be saved during checkout | Passed |
| 31 | Checkout | Cash on Delivery order places successfully | Passed |
| 32 | Inventory | Variant and product stock decrease after order | Passed |
| 33 | Orders | Customer order history displays placed orders | Passed |
| 34 | Orders | Order tracking timeline displays current status | Passed |
| 35 | Orders | Pending or confirmed order can be cancelled | Passed |
| 36 | Inventory | Cancelled order restores stock | Passed |
| 37 | Profile | Profile information and style preferences display | Passed |
| 38 | Profile | Profile picture uploads through Choose File | Passed |
| 39 | Profile | Navbar displays profile picture and name | Passed |
| 40 | Addresses | Address add, edit, default, and delete work | Passed |
| 41 | Password | Customer can change password | Passed |
| 42 | Reviews | Delivered customer can submit rating, quality, fit, and size review | Passed |
| 43 | Reviews | Duplicate review is prevented | Passed |
| 44 | Notifications | Customer receives order notification | Passed |
| 45 | Notifications | Admin receives new-order notification | Passed |
| 46 | Notifications | Mark read, mark all read, open, and delete work | Passed |
| 47 | Admin | Dashboard statistics display correctly | Passed |
| 48 | Admin | Product create, edit, activate, deactivate, and delete protection work | Passed |
| 49 | Admin | Product image upload works | Passed |
| 50 | Admin | Category create, edit, and delete protection work | Passed |
| 51 | Admin | Variant create, edit, stock update, and delete protection work | Passed |
| 52 | Admin | Order status updates notify customer | Passed |
| 53 | Admin | Delivered order marks COD payment as Paid | Passed |
| 54 | Admin | Customer search and lock/unlock work | Passed |
| 55 | Admin | Review approve, hide, and delete work | Passed |
| 56 | Admin | Product, category, audience, and order-status reports display | Passed |
| 57 | Responsive Design | Navbar and profile dropdown remain inside the screen | Passed |
| 58 | Responsive Design | Pages do not require horizontal scrolling | Passed |

## Testing Conclusion

AyoraStyleHub customer, admin, inventory, order, review, notification, profile, wishlist, outfit-bundle, and reporting workflows were tested successfully. Automated pricing, stock, cart, checkout, order-item, and outfit-bundle calculations also passed.