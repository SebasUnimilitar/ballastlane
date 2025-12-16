# Invoice Flow API - Ejemplos de Testing

## Base URL

```
http://localhost:5268
```

## Demo Credentials (Seeded Users)

```
Email: admin@example.com          | Password: AdminPass123       | Role: Admin
```

---

## 1. Authentication Endpoints

### 1.1 POST /api/auth/register - Register New User

**Request:**

```
POST /api/auth/register
Content-Type: application/json

{
  "email": "newuser@example.com",
  "password": "SecurePass123",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response (201 Created):**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "newuser@example.com",
  "role": "User",
  "expiresAt": "2025-12-15T13:30:00Z"
}
```

**Error Response (400):**

```json
{
  "message": "Email already registered."
}
```

---

### 1.2 POST /api/auth/login - Login User

**Request:**

```
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@example.com",
  "password": "AdminPass123"
}
```

**Response (200 OK):**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "admin@example.com",
  "role": "Admin",
  "expiresAt": "2025-12-15T13:30:00Z"
}
```

**Error Response (401):**

```json
{
  "message": "Invalid credentials."
}
```

---

## 2. Approval Workflow Endpoints

### 2.1 POST /api/invoices/determine-approvers - Get Required Approvers

**Authorization:** Bearer Token Required

**Request:**

```
POST /api/invoices/determine-approvers
Authorization: Bearer {token}
Content-Type: application/json

{
  "amount": 5000,
  "isPreferredVendor": false
}
```

**Response (200 OK):**

```json
{
  "approvers": ["Manager", "Director"]
}
```

---

## 3. Invoice CRUD Endpoints

### 3.1 POST /api/invoices - Create New Invoice

**Authorization:** Bearer Token Required

**Request:**

```
POST /api/invoices
Authorization: Bearer {token}
Content-Type: application/json

{
  "invoiceNumber": "INV-2025-001",
  "amount": 5000.00,
  "vendorName": "Tech Supplies Inc",
  "isPreferredVendor": false,
  "description": "IT Equipment and software licenses"
}
```

**Response (201 Created):**

```json
{
  "id": 1,
  "invoiceNumber": "INV-2025-001",
  "amount": 5000.0,
  "vendorName": "Tech Supplies Inc",
  "isPreferredVendor": false,
  "status": "Pending",
  "description": "IT Equipment and software licenses",
  "userId": 4,
  "createdAt": "2025-12-15T10:30:00Z",
  "updatedAt": null
}
```

**Error Response (400):**

```json
{
  "message": "Amount must be greater than zero."
}
```

---

### 3.2 GET /api/invoices - List All Invoices

**Authorization:** Bearer Token Required

**Request:**

```
GET /api/invoices
Authorization: Bearer {token}
```

**Response (200 OK):**

```json
[
  {
    "id": 1,
    "invoiceNumber": "INV-2025-001",
    "amount": 5000.0,
    "vendorName": "Tech Supplies Inc",
    "isPreferredVendor": false,
    "status": "Pending",
    "description": "IT Equipment and software licenses",
    "userId": 4,
    "createdAt": "2025-12-15T10:30:00Z",
    "updatedAt": null
  },
  {
    "id": 2,
    "invoiceNumber": "INV-2025-002",
    "amount": 15000.0,
    "vendorName": "Office Depot",
    "isPreferredVendor": true,
    "status": "Approved",
    "description": "Office furniture",
    "userId": 4,
    "createdAt": "2025-12-15T10:35:00Z",
    "updatedAt": "2025-12-15T10:40:00Z"
  }
]
```

---

### 3.3 GET /api/invoices/{id} - Get Invoice Detail

**Authorization:** Bearer Token Required

**Request:**

```
GET /api/invoices/1
Authorization: Bearer {token}
```

**Response (200 OK):**

```json
{
  "id": 1,
  "invoiceNumber": "INV-2025-001",
  "amount": 5000.0,
  "vendorName": "Tech Supplies Inc",
  "isPreferredVendor": false,
  "status": "Pending",
  "description": "IT Equipment and software licenses",
  "userId": 4,
  "createdAt": "2025-12-15T10:30:00Z",
  "updatedAt": null
}
```

**Error Response (404):**

```json
{
  "message": "Invoice not found."
}
```

---

### 3.4 PUT /api/invoices/{id} - Update Invoice

**Authorization:** Bearer Token Required
**Note:** Only Pending invoices can be updated

**Request:**

```
PUT /api/invoices/1
Authorization: Bearer {token}
Content-Type: application/json

{
  "invoiceNumber": "INV-2025-001-REV",
  "amount": 5500.00,
  "vendorName": "Tech Supplies Inc",
  "isPreferredVendor": true,
  "description": "IT Equipment, software licenses, and support"
}
```

**Response (200 OK):**

```json
{
  "id": 1,
  "invoiceNumber": "INV-2025-001-REV",
  "amount": 5500.0,
  "vendorName": "Tech Supplies Inc",
  "isPreferredVendor": true,
  "status": "Pending",
  "description": "IT Equipment, software licenses, and support",
  "userId": 4,
  "createdAt": "2025-12-15T10:30:00Z",
  "updatedAt": "2025-12-15T10:45:00Z"
}
```

**Error Response (400):**

```json
{
  "message": "Only pending invoices can be updated."
}
```

---

### 3.5 DELETE /api/invoices/{id} - Delete Invoice

**Authorization:** Bearer Token Required
**Note:** Only Pending invoices can be deleted

**Request:**

```
DELETE /api/invoices/1
Authorization: Bearer {token}
```

**Response (204 No Content):**

```
(Empty response)
```

**Error Response (400):**

```json
{
  "message": "Only pending invoices can be deleted."
}
```

---

## 4. Approval Rules Reference

**POST /api/invoices/determine-approvers** - Esta ruta consulta qué aprobadores serían necesarios para un monto específico.

| Amount          | Normal Approvers      | Preferred Vendor Approvers |
| --------------- | --------------------- | -------------------------- |
| < $1,000        | Manager               | (ninguno)                  |
| $1,000 - $9,999 | Manager, Director     | Director                   |
| >= $10,000      | Manager, Director, VP | Director, VP               |

---

## 5. Manual Testing Flow

### Step 1: Login

1. POST /api/auth/login con credentials
2. Guarda el token de la respuesta

### Step 2: Create Invoice

1. POST /api/invoices con el token
2. Guarda el invoice ID

### Step 3: List and Manage

1. GET /api/invoices - Ver todos los invoices
2. GET /api/invoices/{id} - Obtener detalle
3. PUT /api/invoices/{id} - Actualizar (solo si está en "Pending")
4. DELETE /api/invoices/{id} - Eliminar (solo si está en "Pending")

---

## 6. Common Postman Headers

```
Authorization: Bearer {token}
Content-Type: application/json
```

## 7. Status Codes

| Code | Meaning                     |
| ---- | --------------------------- |
| 200  | Success                     |
| 201  | Created                     |
| 204  | No Content (Delete success) |
| 400  | Bad Request                 |
| 401  | Unauthorized                |
| 403  | Forbidden                   |
| 404  | Not Found                   |

````

**Authorization:** Bearer Token Required
**Note:** Only Managers, Directors, and VPs can approve

**Request (Approve):**

```
POST /api/invoices/1/approve
Authorization: Bearer {manager_token}
Content-Type: application/json

{
  "status": "Approved",
  "comment": "Looks good, approved at Manager level"
}
```

**Response (200 OK):**

```json
{
  "success": true,
  "message": "Invoice approved at this level.",
  "nextApproverRole": "Director"
}
```

**Request (Reject):**

```
POST /api/invoices/1/approve
Authorization: Bearer {manager_token}
Content-Type: application/json

{
  "status": "Rejected",
  "comment": "Amount seems too high, needs clarification"
}
```

**Response (200 OK):**

```json
{
  "success": true,
  "message": "Invoice rejected.",
  "nextApproverRole": null
}
```

**Error Response (400):**

```json
{
  "message": "Status must be 'Approved' or 'Rejected'."
}
```

**Error Response (404):**

```json
{
  "message": "Invoice with id 999 not found."
}
```

---

### 4.2 GET /api/invoices/{id}/history - Get Approval History

**Authorization:** Bearer Token Required

**Request:**

```
GET /api/invoices/1/history
Authorization: Bearer {token}
```

**Response (200 OK):**

```json
[
  {
    "id": 1,
    "invoiceId": 1,
    "approverRole": "Manager",
    "approverUserId": 2,
    "status": "Approved",
    "comment": "Looks good, approved at Manager level",
    "approvedAt": "2025-12-15T10:35:00Z"
  },
  {
    "id": 2,
    "invoiceId": 1,
    "approverRole": "Director",
    "approverUserId": 3,
    "status": "Approved",
    "comment": "Confirmed and approved",
    "approvedAt": "2025-12-15T10:40:00Z"
  }
]
```

---

## 5. Approval Rules Reference

| Amount          | Normal Approvers      | Preferred Vendor Approvers |
| --------------- | --------------------- | -------------------------- |
| < $1,000        | Manager               | (ninguno)                  |
| $1,000 - $9,999 | Manager, Director     | Director                   |
| >= $10,000      | Manager, Director, VP | Director, VP               |

---

## 6. Manual Testing Flow

### Step 1: Register / Login

1. POST /api/auth/login with manager@example.com
2. Copy the token from response

### Step 2: Create Invoice

1. POST /api/invoices with token
2. Save the invoice ID from response

### Step 3: Check Approvers

1. POST /api/invoices/determine-approvers with same amount/vendor data
2. Verify approvers match invoice amount

### Step 4: Approve Invoice

1. POST /api/invoices/{id}/approve with manager token
2. If more approvers needed, repeat with director token
3. Check final status changes to "Approved"

### Step 5: View History

1. GET /api/invoices/{id}/history
2. Verify all approval steps are recorded

---

## 7. Common Postman Headers

```
Authorization: Bearer {token}
Content-Type: application/json
```

## 8. Status Codes

| Code | Meaning                     |
| ---- | --------------------------- |
| 200  | Success                     |
| 201  | Created                     |
| 204  | No Content (Delete success) |
| 400  | Bad Request                 |
| 401  | Unauthorized                |
| 403  | Forbidden                   |
| 404  | Not Found                   |
````
