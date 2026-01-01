# CloudBite API Testing with Thunder Client

This collection contains API requests for testing CloudBite endpoints.

## Setup

1. Install Thunder Client extension in VS Code
2. Import this collection
3. Set environment variables:
   - `baseUrl`: http://localhost:5000
   - `token`: (will be set after login)

## Endpoints

### 1. Register Tenant

```http
POST {{baseUrl}}/api/tenants/register
Content-Type: application/json

{
  "name": "Joe's Pizza",
  "subdomain": "joes-pizza",
  "ownerEmail": "owner@joespizza.com",
  "ownerPassword": "Test@123"
}
```

### 2. Login

```http
POST {{baseUrl}}/api/auth/login
Content-Type: application/json

{
  "email": "owner@joespizza.com",
  "password": "Test@123"
}
```

Response:

```json
{
  "token": "eyJhbGciOiJIUzI1...",
  "user": {
    "id": "guid",
    "email": "owner@joespizza.com",
    "fullName": "Owner",
    "role": "Owner"
  }
}
```

Save the `token` for authenticated requests.

### 3. Get Menu Items

```http
GET {{baseUrl}}/api/menu-items
Authorization: Bearer {{token}}
```

### 4. Create Menu Item

```http
POST {{baseUrl}}/api/menu-items
Authorization: Bearer {{token}}
Content-Type: application/json

{
  "name": "Margherita Pizza",
  "description": "Classic tomato and mozzarella",
  "price": 12.99,
  "category": "Mains",
  "imageUrl": "https://example.com/pizza.jpg"
}
```

### 5. Get Tables

```http
GET {{baseUrl}}/api/tables
Authorization: Bearer {{token}}
```

### 6. Create Table

```http
POST {{baseUrl}}/api/tables
Authorization: Bearer {{token}}
Content-Type: application/json

{
  "tableNumber": "1",
  "capacity": 4
}
```

### 7. Get Orders

```http
GET {{baseUrl}}/api/orders
Authorization: Bearer {{token}}
```

### 8. Create Order

```http
POST {{baseUrl}}/api/orders
Authorization: Bearer {{token}}
Content-Type: application/json

{
  "tableId": "table-guid-here",
  "orderType": "DineIn",
  "items": [
    {
      "menuItemId": "menu-item-guid-here",
      "quantity": 2
    }
  ]
}
```

### 9. Update Order Status

```http
PATCH {{baseUrl}}/api/orders/order-guid-here/status
Authorization: Bearer {{token}}
Content-Type: application/json

{
  "status": "Preparing"
}
```

### 10. Get Dashboard

```http
GET {{baseUrl}}/api/dashboard
Authorization: Bearer {{token}}
```

## Testing Multi-Tenancy

1. Register two different tenants with different subdomains
2. Login to each tenant separately
3. Create menu items in each tenant
4. Verify data isolation by trying to access data across tenants

For local testing without subdomain support, the middleware recognizes `localhost` as the "demo" tenant.

## Common Status Codes

- 200: Success
- 201: Created
- 400: Bad Request (validation error)
- 401: Unauthorized (missing/invalid token)
- 403: Forbidden (tenant not found or inactive)
- 404: Not Found
- 500: Internal Server Error

## Notes

- All authenticated endpoints require the `Authorization: Bearer {token}` header
- JWT tokens expire after 24 hours
- Tenant identification is based on subdomain in production
- For local development, use "demo" subdomain or configure hosts file
