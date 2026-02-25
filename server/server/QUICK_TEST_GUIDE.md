# ?? Quick Test Guide - Purchase Management

## 1?? Login as Manager
```http
POST https://localhost:7xxx/api/user/login
Content-Type: application/json

{
  "email": "admin@admin.com",
  "password": "12345678"
}
```
**Save the token from response!**

---

## 2?? View All Purchases (Default Sort - by Date)
```http
GET https://localhost:7xxx/api/purchase
Authorization: Bearer {your-token}
```

---

## 3?? View Purchases Sorted by Most Expensive Gift
```http
GET https://localhost:7xxx/api/purchase?sortBy=expensive
Authorization: Bearer {your-token}
```

**Available Sort Options:**
- `date` - Most recent first (default)
- `expensive` - Highest ticket price first (most expensive gifts)
- `mostpurchased` - Highest quantity first (most tickets purchased)
- `buyer` - Alphabetical by buyer name
- `gift` - Alphabetical by gift name

---

## 4?? View Purchases with Filtering
```http
GET https://localhost:7xxx/api/purchase?giftNameFilter=iPhone
Authorization: Bearer {your-token}
```

```http
GET https://localhost:7xxx/api/purchase?donorNameFilter=John
Authorization: Bearer {your-token}
```

**Combine Sort and Filter:**
```http
GET https://localhost:7xxx/api/purchase?sortBy=mostpurchased&giftNameFilter=iPhone&donorNameFilter=Smith
Authorization: Bearer {your-token}
```

---

## 5?? View Purchasers for Specific Gift
```http
GET https://localhost:7xxx/api/purchase/gift/1
Authorization: Bearer {your-token}
```

**Shows:**
- Gift details
- List of all purchasers
- Each purchaser's total tickets
- Each purchaser's total spent
- Contact details

---

## 6?? User Views Their Own Purchases
```http
GET https://localhost:7xxx/api/purchase/my-purchases
Authorization: Bearer {user-token}
```
*Note: Use a regular user token (not manager)*

---

## 7?? Manager Views Specific User's Purchases
```http
GET https://localhost:7xxx/api/purchase/user/5
Authorization: Bearer {manager-token}
```

---

## ?? Test Scenario: Complete Flow

### Step 1: Register a User
```http
POST /api/user/register
{
  "firstName": "Test",
  "lastName": "User",
  "email": "test@test.com",
  "phone": "0501234567",
  "password": "Test1234"
}
```

### Step 2: Login as User
```http
POST /api/user/login
{
  "email": "test@test.com",
  "password": "Test1234"
}
```

### Step 3: Add Gift to Cart
```http
POST /api/ticket/add
Authorization: Bearer {user-token}
{
  "giftId": 1,
  "quantity": 5
}
```

### Step 4: Checkout
```http
POST /api/ticket/checkout
Authorization: Bearer {user-token}
```

### Step 5: View Purchases as Manager (Sorted by Most Purchased)
```http
GET /api/purchase?sortBy=mostpurchased
Authorization: Bearer {manager-token}
```

### Step 6: Filter by Gift Name
```http
GET /api/purchase?giftNameFilter=iPhone
Authorization: Bearer {manager-token}
```

---

## ?? Expected Responses

### Purchase List Response:
```json
[
  {
    "id": 1,
    "giftId": 1,
    "giftName": "iPhone 15 Pro",
    "giftImage": "https://...",
    "buyerId": 5,
    "buyerName": "Test User",
    "buyerEmail": "test@test.com",
    "buyerPhone": "0501234567",
    "quantity": 5,
    "pricePerTicket": 25,
    "totalPrice": 125,
    "purchaseDate": "2024-01-15T14:30:00"
  }
]
```

### Purchasers by Gift Response:
```json
{
  "giftId": 1,
  "giftName": "iPhone 15 Pro",
  "purchasers": [
    {
      "userId": 5,
      "name": "Test User",
      "email": "test@test.com",
      "phone": "0501234567",
      "totalTickets": 15,
      "totalSpent": 375,
      "firstPurchaseDate": "2024-01-10T10:00:00"
    }
  ]
}
```

---

## ? Error Responses

### 401 Unauthorized (No Token):
```json
{
  "message": "לא נמצא מזהה משתמש בטוקן"
}
```

### 403 Forbidden (User tries Manager endpoint):
```json
{
  "message": "Access denied"
}
```

### 404 Not Found (Gift doesn't exist):
```json
{
  "message": "המתנה לא נמצאה"
}
```

---

## ?? Swagger Testing

1. Navigate to: `https://localhost:7xxx/swagger`
2. Click **Authorize** button (?? icon)
3. Enter: `Bearer {your-token}`
4. Click **Authorize**
5. Test endpoints directly in Swagger UI

---

## ?? Troubleshooting

### "Unauthorized" Error?
- Check token is valid (not expired)
- Verify "Bearer " prefix in Authorization header
- Confirm role is correct for endpoint

### Empty Response?
- Ensure purchases exist in database
- Check IsPurchased = true in database
- Verify gift and user relations exist

### Filtering Not Working?
- Check spelling of filter parameter names
- Filters are case-insensitive partial matches
- Try without filters first to see all data

---

## ?? Database Verification

### Check Purchases in Database:
```sql
SELECT 
    t.Id,
    g.Name as GiftName,
    u.FirstName + ' ' + u.LastName as BuyerName,
    t.Quantity,
    t.IsPurchased,
    t.PurchaseDate,
    g.TicketPrice
FROM Tickets t
JOIN Gifts g ON t.GiftId = g.Id
JOIN Users u ON t.BuyerId = u.Id
WHERE t.IsPurchased = 1
ORDER BY t.PurchaseDate DESC
```

---

## ?? Success Indicators

? All endpoints return 200 OK
? Data matches database records
? Sorting works correctly (expensive, mostpurchased)
? Filtering works for gift and donor names
? Manager can access all endpoints
? User can only access my-purchases
? Logs are written to file

---

**Happy Testing! ??**
