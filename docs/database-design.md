
```markdown
# AyoraStyleHub Database Design

## Database Technology

- Microsoft SQL Server
- Entity Framework Core
- Code-First approach
- EF Core migrations
- ASP.NET Core Identity

## Main Tables

| Table | Purpose |
|---|---|
| AspNetUsers | Registered admin and customer accounts |
| AspNetRoles | Admin and Customer roles |
| AspNetUserRoles | User-to-role assignments |
| CustomerProfiles | Style preferences, preferred sizes, profile image, and alert settings |
| Addresses | Saved customer delivery addresses |
| Categories | Fashion categories such as women clothing, men clothing, shoes, bags, and jewelry |
| Products | Fashion product information, price, discount, stock, audience, season, occasion, and type |
| ProductVariants | Size, color, variant SKU, variant stock, and price adjustment |
| Carts | One active shopping bag per customer |
| CartItems | Products and variants added to the shopping bag |
| WishlistItems | Saved fashion products with priority and sale-alert preference |
| Orders | Customer order, delivery snapshot, totals, and order status |
| OrderItems | Ordered product, size, color, quantity, and price snapshot |
| Payments | Cash on Delivery payment status and amount |
| Reviews | Rating, quality rating, fit feedback, size purchased, and approval status |
| OutfitBundles | Curated complete outfit collections |
| OutfitBundleItems | Products included in each outfit bundle |
| Notifications | Customer and admin order, sale, new-arrival, and review notifications |

## Primary Keys

- Identity tables use string primary keys.
- Business tables use integer identity primary keys.
- Order number is unique and generated in the format `ASH-yyyyMMdd-0001`.

## Foreign Keys and Delete Behavior

- Customer profile is deleted with its user.
- Customer addresses are deleted with their user.
- Product deletion is restricted when order history exists.
- Category deletion is blocked when products exist.
- Cart items are deleted with their cart.
- Order items are deleted with their order.
- Payment is deleted with its order.
- Outfit bundle items are deleted with their bundle.
- Notifications are deleted with their user.
- Address reference in an order can become null because the order stores a delivery snapshot.
- Product variant reference in an order item can become null because size, color, SKU, name, image, and price are stored as snapshots.

## Unique Constraints

- Category slug is unique.
- Product SKU is unique.
- Product slug is unique.
- Product variant SKU is unique.
- One customer profile per user.
- One cart per user.
- One wishlist entry per user and product.
- One review per user and product.
- Order number is unique.
- One payment per order.
- Outfit bundle slug is unique.
- One product entry per outfit bundle.

## Check Constraints

- Review rating must be between 1 and 5.
- Review quality rating must be between 1 and 5.
- Wishlist priority is validated between 1 and 5.
- Product quantity is validated using minimum and maximum order quantity.
- Variant stock is checked before cart, Buy Now, outfit bundle, and checkout operations.

## Important Indexes

- Product audience, season, occasion, sale, and new-arrival indexes support shop filtering.
- Product variant index supports size and color lookup.
- Cart item index supports product and variant lookup.
- Order placed date index supports order history and admin reports.
- Notification index supports unread notification count.

## Inventory Rules

- Each size and color variant maintains separate stock.
- Product stock is synchronized with active variant stock.
- Checkout reduces variant stock and product stock inside a database transaction.
- Customer or admin order cancellation restores variant and product stock.
- Delivered orders update Cash on Delivery payment status to Paid.
- Cancelled orders cannot be reopened.

## Security Rules

- Passwords are hashed by ASP.NET Core Identity.
- Admin pages require the Admin role.
- Cart, wishlist, checkout, orders, profile, reviews, and notifications require login.
- Admin password is supplied through User Secrets locally and environment variables in Docker.
- SQL Server password is supplied through a local `.env` file.
- Secrets and `.env` files are excluded from Git.