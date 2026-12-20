# AyoraStyleHub Entity Relationship Diagram

```mermaid
erDiagram
    APPLICATION_USER ||--o| CUSTOMER_PROFILE : has
    APPLICATION_USER ||--o{ ADDRESS : owns
    APPLICATION_USER ||--o| CART : has
    APPLICATION_USER ||--o{ WISHLIST_ITEM : saves
    APPLICATION_USER ||--o{ ORDER : places
    APPLICATION_USER ||--o{ REVIEW : writes
    APPLICATION_USER ||--o{ NOTIFICATION : receives

    CATEGORY ||--o{ PRODUCT : contains
    PRODUCT ||--o{ PRODUCT_VARIANT : has
    PRODUCT ||--o{ CART_ITEM : appears_in
    PRODUCT_VARIANT ||--o{ CART_ITEM : selected_as
    CART ||--o{ CART_ITEM : contains
    PRODUCT ||--o{ WISHLIST_ITEM : saved_as

    ADDRESS ||--o{ ORDER : used_for
    ORDER ||--o{ ORDER_ITEM : contains
    PRODUCT ||--o{ ORDER_ITEM : ordered_as
    PRODUCT_VARIANT ||--o{ ORDER_ITEM : ordered_variant
    ORDER ||--|| PAYMENT : has

    PRODUCT ||--o{ REVIEW : receives

    OUTFIT_BUNDLE ||--o{ OUTFIT_BUNDLE_ITEM : contains
    PRODUCT ||--o{ OUTFIT_BUNDLE_ITEM : included_in

    APPLICATION_USER {
        string Id PK
        string FullName
        string Email
        string PhoneNumber
        datetime CreatedAt
    }

    CUSTOMER_PROFILE {
        int Id PK
        string UserId FK
        string ProfileImageUrl
        string PreferredClothingSize
        string PreferredShoeSize
        string StylePreference
        string FavoriteColors
        bool WantsSaleAlerts
        bool WantsNewArrivalAlerts
    }

    ADDRESS {
        int Id PK
        string UserId FK
        string FullName
        string Phone
        string AddressLine1
        string City
        string Province
        bool IsDefault
    }

    CATEGORY {
        int Id PK
        string Name
        string Slug
        string ImageUrl
        string IconClass
        int Audience
        int DisplayOrder
        bool IsActive
    }

    PRODUCT {
        int Id PK
        string Sku
        string Name
        string Slug
        decimal Price
        decimal DiscountPrice
        int StockQuantity
        string ImageUrl
        int Audience
        int Season
        int Occasion
        int ProductType
        int FitType
        bool IsNewArrival
        bool IsSale
        int CategoryId FK
    }

    PRODUCT_VARIANT {
        int Id PK
        string Sku
        string Size
        string Color
        string ColorHex
        int StockQuantity
        decimal PriceAdjustment
        int ProductId FK
    }

    CART {
        int Id PK
        string UserId FK
    }

    CART_ITEM {
        int Id PK
        int CartId FK
        int ProductId FK
        int ProductVariantId FK
        int Quantity
        decimal UnitPrice
    }

    WISHLIST_ITEM {
        int Id PK
        string UserId FK
        int ProductId FK
        int Priority
        bool NotifyWhenOnSale
    }

    ORDER {
        int Id PK
        string OrderNumber
        string UserId FK
        int AddressId FK
        decimal Subtotal
        decimal DeliveryFee
        decimal TotalAmount
        int Status
        datetime PlacedAt
    }

    ORDER_ITEM {
        int Id PK
        int OrderId FK
        int ProductId FK
        int ProductVariantId FK
        string ProductSku
        string ProductName
        string Size
        string Color
        decimal UnitPrice
        int Quantity
    }

    PAYMENT {
        int Id PK
        int OrderId FK
        int Method
        int Status
        decimal Amount
        datetime PaidAt
    }

    REVIEW {
        int Id PK
        int ProductId FK
        string UserId FK
        int Rating
        int QualityRating
        int FitFeedback
        string SizePurchased
        string Title
        string Comment
        bool WouldRecommend
        bool IsApproved
    }

    OUTFIT_BUNDLE {
        int Id PK
        string Name
        string Slug
        string ImageUrl
        int Audience
        int Occasion
        int Season
        bool IsFeatured
    }

    OUTFIT_BUNDLE_ITEM {
        int Id PK
        int OutfitBundleId FK
        int ProductId FK
        int Quantity
        string ItemNote
    }

    NOTIFICATION {
        int Id PK
        string UserId FK
        int Type
        string Title
        string Message
        string LinkUrl
        bool IsRead
        datetime CreatedAt
    }