# Chinese Sale API - Complete Implementation

## ?? Project Overview
A complete Web API for managing a Chinese auction/raffle system with both customer and management functionality.

## ? Implemented Features

### **Core Infrastructure**
- ? EF Core Code-First with SQL Server
- ? Layered Architecture (DAL, BLL, Controllers)
- ? JWT Authentication & Authorization
- ? Role-based access control (Manager/User)
- ? Dependency Injection (DI)
- ? AutoMapper for DTO mapping
- ? Exception Handling Middleware
- ? Serilog File Logging (Logs folder with daily rolling files)
- ? CORS configured for Angular client
- ? Swagger UI with JWT support

---

## ?? Authentication

### **Default Manager Account**
- **Email:** `admin@admin.com`
- **Password:** `12345678`

### **Login Endpoint**
```http
POST /api/user/login
Content-Type: application/json

{
  "email": "admin@admin.com",
  "password": "12345678"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "userName": "Admin"
}
```

Use the token in subsequent requests:
```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

---

## ?? API Endpoints

### **1. User Management** (`/api/user`)

#### Register New User (Customer)
```http
POST /api/user/register
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "phone": "0501234567",
  "password": "SecurePass123"
}
```

#### Login
```http
POST /api/user/login
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "SecurePass123"
}
```

#### Get All Users [Manager Only]
```http
GET /api/user
Authorization: Bearer {manager-token}
```

#### Get User by ID [Manager Only]
```http
GET /api/user/{id}
Authorization: Bearer {manager-token}
```

---

### **2. Gift Management** (`/api/gift`)

#### Get All Gifts (Customer View)
```http
GET /api/gift?category=Electronics&ticketPrice=10
```
**Query Parameters:**
- `category` (optional): Filter by category name
- `ticketPrice` (optional): Filter by exact ticket price

#### Get Gifts for Manager [Manager Only]
```http
GET /api/gift/Manager?name=iPhone&donor=John&minPurchases=5
Authorization: Bearer {manager-token}
```
**Query Parameters:**
- `name` (optional): Gift name search
- `donor` (optional): Donor name search
- `minPurchases` (optional): Minimum purchase count

#### Get Gift by ID
```http
GET /api/gift/{id}
```

#### Add Gift [Manager Only]
```http
POST /api/gift
Authorization: Bearer {manager-token}
Content-Type: application/json

{
  "name": "iPhone 15 Pro",
  "description": "Latest iPhone model",
  "image": "https://example.com/iphone.jpg",
  "ticketPrice": 25,
  "price": 5000,
  "categoryId": 1,
  "donorId": 1
}
```

#### Update Gift [Manager Only]
```http
PUT /api/gift/{id}
Authorization: Bearer {manager-token}
Content-Type: application/json

{
  "id": 1,
  "name": "iPhone 15 Pro Max",
  "description": "Updated description",
  "image": "https://example.com/iphone-pro.jpg",
  "ticketPrice": 30,
  "price": 6000,
  "categoryId": 1,
  "donorId": 1
}
```

#### Delete Gift [Manager Only]
```http
DELETE /api/gift/{id}
Authorization: Bearer {manager-token}
```

#### Perform Raffle for Gift [Manager Only]
```http
POST /api/gift/draw/{id}
Authorization: Bearer {manager-token}
```
**Returns:** Gift with winner information

#### Generate Raffle Report [Manager Only]
```http
GET /api/gift/report
Authorization: Bearer {manager-token}
```
**Creates:** Reports in the `Reports` folder on server

#### Test Email System [Manager Only]
```http
POST /api/gift/test-email?targetEmail=test@example.com
Authorization: Bearer {manager-token}
```

---

### **3. Donor Management** (`/api/donor`) [All Manager Only]

#### Get All Donors with Filters
```http
GET /api/donor?name=John&email=john@example.com&giftName=iPhone
Authorization: Bearer {manager-token}
```

#### Get Donor by ID
```http
GET /api/donor/{id}
Authorization: Bearer {manager-token}
```

#### Add Donor
```http
POST /api/donor
Authorization: Bearer {manager-token}
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Smith",
  "email": "john.smith@example.com",
  "phone": "0501234567",
  "address": "123 Main St"
}
```

#### Update Donor
```http
PUT /api/donor/{id}
Authorization: Bearer {manager-token}
Content-Type: application/json

{
  "id": 1,
  "firstName": "John",
  "lastName": "Smith",
  "email": "john.smith@example.com",
  "phone": "0501234567",
  "address": "456 Oak Ave"
}
```

#### Delete Donor
```http
DELETE /api/donor/{id}
Authorization: Bearer {manager-token}
```

---

### **4. Category Management** (`/api/category`)

#### Get All Categories
```http
GET /api/category
```

#### Get Category by ID
```http
GET /api/category/{id}
```

#### Add Category [Manager Only]
```http
POST /api/category
Authorization: Bearer {manager-token}
Content-Type: application/json

{
  "name": "Electronics",
  "description": "Electronic devices and gadgets"
}
```

#### Update Category [Manager Only]
```http
PUT /api/category/{id}
Authorization: Bearer {manager-token}
Content-Type: application/json

{
  "id": 1,
  "name": "Electronics & Gadgets",
  "description": "All electronic items"
}
```

#### Delete Category [Manager Only]
```http
DELETE /api/category/{id}
Authorization: Bearer {manager-token}
```

---

### **5. Shopping Cart / Ticket Management** (`/api/ticket`)

#### Add Gift to Cart
```http
POST /api/ticket/add
Authorization: Bearer {user-token}
Content-Type: application/json

{
  "giftId": 1,
  "quantity": 5
}
```
**Note:** Blocked if gift already raffled

#### Get My Cart
```http
GET /api/ticket/cart
Authorization: Bearer {user-token}
```

#### Update Quantity in Cart
```http
PUT /api/ticket/update
Authorization: Bearer {user-token}
Content-Type: application/json

{
  "ticketId": 1,
  "quantity": 10
}
```

#### Remove Item from Cart
```http
DELETE /api/ticket/{id}
Authorization: Bearer {user-token}
```

#### Checkout (Complete Purchase)
```http
POST /api/ticket/checkout
Authorization: Bearer {user-token}
```
**Note:** Validates that no items have been raffled before completing purchase

---

### **6. Purchase Management** (`/api/purchase`) [Manager Feature]

#### Get All Purchases [Manager Only]
```http
GET /api/purchase?sortBy=expensive&giftNameFilter=iPhone&donorNameFilter=John
Authorization: Bearer {manager-token}
```

**Query Parameters:**
- `sortBy` (optional): Sort criteria
  - `date` - Most recent first (default)
  - `expensive` - By highest ticket price (most expensive gift)
  - `mostpurchased` - By quantity (most tickets purchased)
  - `buyer` - Alphabetical by buyer name
  - `gift` - Alphabetical by gift name
- `giftNameFilter` (optional): Filter by gift name (partial match)
- `donorNameFilter` (optional): Filter by donor name (partial match)

**Response:**
```json
[
  {
    "id": 1,
    "giftId": 1,
    "giftName": "iPhone 15 Pro",
    "giftImage": "https://...",
    "buyerId": 5,
    "buyerName": "John Doe",
    "buyerEmail": "john@example.com",
    "buyerPhone": "0501234567",
    "quantity": 5,
    "pricePerTicket": 25,
    "totalPrice": 125,
    "purchaseDate": "2024-01-15T14:30:00"
  }
]
```

#### Get Purchasers by Gift [Manager Only]
```http
GET /api/purchase/gift/{giftId}
Authorization: Bearer {manager-token}
```

**Response:**
```json
{
  "giftId": 1,
  "giftName": "iPhone 15 Pro",
  "purchasers": [
    {
      "userId": 5,
      "name": "John Doe",
      "email": "john@example.com",
      "phone": "0501234567",
      "totalTickets": 15,
      "totalSpent": 375,
      "firstPurchaseDate": "2024-01-10T10:00:00"
    }
  ]
}
```

#### Get My Purchases (Current User)
```http
GET /api/purchase/my-purchases
Authorization: Bearer {user-token}
```

#### Get User Purchases [Manager Only]
```http
GET /api/purchase/user/{userId}
Authorization: Bearer {manager-token}
```

---

## ?? Database Models

### **User**
- Id, FirstName, LastName, Email, Phone, Password (hashed), Role (Manager/User)

### **Gift**
- Id, Name, Description, Image, Price, TicketPrice, CategoryId, DonorId, WinnerId (nullable)

### **Donor**
- Id, FirstName, LastName, Email, Phone, Address

### **Category**
- Id, Name, Description

### **Ticket** (Cart & Purchases)
- Id, GiftId, BuyerId, Quantity, IsPurchased, PurchaseDate

---

## ?? Security Features

1. **Password Hashing:** BCrypt encryption
2. **JWT Tokens:** Secure authentication with configurable expiration
3. **Role-Based Authorization:** Manager vs User access control
4. **Claim-Based Identity:** User ID embedded in token
5. **HTTPS:** Redirect to secure connection
6. **Validation:** Server-side model validation
7. **Error Handling:** Secure error messages (no stack traces in production)

---

## ?? Logging

### **Log Levels**
- **Information:** User actions, API calls
- **Warning:** Validation failures, unauthorized access
- **Error:** Exceptions, failures
- **Fatal:** Application startup failures

### **Log Location**
```
server/Logs/ChineseSale-YYYYMMDD.log
```

### **Log Retention**
- 30 days of rolling daily logs

---

## ?? Business Rules

1. ? **Draft Cart System:** Items added to cart are saved as drafts (`IsPurchased = false`)
2. ? **Checkout Confirmation:** Only after checkout are tickets marked as purchased
3. ? **Raffle Protection:** Cannot purchase tickets after gift has been raffled
4. ? **Owner Validation:** Users can only modify their own cart items
5. ? **Manager Seeding:** Default admin account created on first run
6. ? **Email Notifications:** Winners notified via email after raffle
7. ? **Reports:** Raffle results and revenue reports written to files

---

## ?? Running the Application

### **Prerequisites**
- .NET 8 SDK
- SQL Server / LocalDB
- SMTP credentials for email (configured in appsettings.json)

### **Setup**
1. Update connection string in `Program.cs` if needed
2. Configure email settings in `appsettings.json`
3. Run migrations (auto-created on startup)
4. Start the application

### **Default URLs**
- API: `https://localhost:7xxx`
- Swagger: `https://localhost:7xxx/swagger`

---

## ?? NuGet Packages

- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.AspNetCore.Authentication.JwtBearer
- AutoMapper.Extensions.Microsoft.DependencyInjection
- BCrypt.Net-Next
- Serilog.AspNetCore
- Serilog.Sinks.File
- Swashbuckle.AspNetCore

---

## ?? Error Handling

All exceptions return proper HTTP status codes:

| Exception Type | Status Code | Description |
|---------------|-------------|-------------|
| NotFoundException | 404 | Resource not found |
| BusinessException | 400 | Business rule violation |
| UnauthorizedException | 401 | Invalid credentials |
| UnauthorizedAccessException | 401 | Token missing/invalid |
| ConflictException | 409 | Duplicate resource |
| InternalServerException | 500 | Server error |
| Any other exception | 500 | Unexpected error |

---

## ?? Email Configuration

Update `appsettings.json`:
```json
"EmailSettings": {
  "SenderEmail": "your-email@gmail.com",
  "SenderPassword": "your-app-password",
  "Host": "smtp.gmail.com",
  "Port": "587"
}
```

**Note:** For Gmail, use an App Password, not your regular password.

---

## ? Testing Checklist

### **Authentication**
- [ ] Register new user
- [ ] Login as user
- [ ] Login as manager
- [ ] Access protected endpoint without token (should fail)
- [ ] Access manager endpoint as user (should fail)

### **Gift Management**
- [ ] View gifts as customer
- [ ] Add/edit/delete gift as manager
- [ ] Filter gifts by category and price
- [ ] Search gifts by name/donor

### **Shopping Cart**
- [ ] Add gift to cart
- [ ] Update quantity
- [ ] Remove from cart
- [ ] Checkout
- [ ] Try to add raffled gift (should fail)

### **Purchase Management**
- [ ] View all purchases as manager
- [ ] Sort purchases by different criteria
- [ ] View gift statistics
- [ ] View purchase summary
- [ ] View purchasers for specific gift

### **Raffle**
- [ ] Perform raffle for gift
- [ ] Generate raffle report
- [ ] Send winner email
- [ ] Verify can't purchase after raffle

---

## ?? Complete Feature List

? User registration and login
? JWT authentication with roles
? Gift CRUD operations
? Donor CRUD operations
? Category CRUD operations
? Shopping cart functionality
? Checkout process with validation
? Purchase management dashboard
? Gift statistics and analytics
? Raffle system with winner selection
? Email notifications
? Report generation
? File logging
? Error handling middleware
? API documentation (Swagger)
? CORS support for Angular
? Draft purchase system
? Post-raffle purchase blocking

---

## ?? Support

For issues or questions, check the logs in `server/Logs/` or review Swagger documentation at `/swagger`.
