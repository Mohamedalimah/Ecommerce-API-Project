# 🚀 Postman Testing Guide & Demo Flow

Use this step-by-step guide to run the endpoints in Postman and record your demo video.

- **Base URL:** `http://localhost:5002` (Make sure your API is running)
- **Content-Type Header:** `application/json` (unless specified otherwise)

---

## 🔑 Authentication Flows

### 1. Register User (No Auth)
*   **Method:** `POST`
*   **URL:** `{{BaseURL}}/api/auth/register`
*   **Body (raw JSON):**
    ```json
    {
      "firstName": "John",
      "lastName": "Doe",
      "email": "john.doe@example.com",
      "password": "User@123",
      "confirmPassword": "User@123"
    }
    ```
*   **Demo note:** Copy the JWT token from the response to use as the User Token.

### 2. Login User (No Auth)
*   **Method:** `POST`
*   **URL:** `{{BaseURL}}/api/auth/login`
*   **Body (raw JSON):**
    ```json
    {
      "email": "john.doe@example.com",
      "password": "User@123"
    }
    ```

### 3. Login Admin (No Auth)
*   **Method:** `POST`
*   **URL:** `{{BaseURL}}/api/auth/login`
*   **Body (raw JSON):**
    ```json
    {
      "email": "admin@ecommerce.com",
      "password": "Admin@123"
    }
    ```
*   **Demo note:** Copy the JWT token from the response to use as the Admin Token.

---

## 📁 Categories (Admin Only for Write Operations)

### 4. Create Category (🔒 Requires Admin Token)
*   **Method:** `POST`
*   **URL:** `{{BaseURL}}/api/categories`
*   **Headers:** `Authorization: Bearer <Admin_Token>`
*   **Body (raw JSON):**
    ```json
    {
      "name": "Electronics",
      "description": "Smartphones, Laptops and accessories"
    }
    ```
*   **Demo note:** Note the returned Category `id` (usually `1`) for the next steps.

### 5. Upload Category Image (🔒 Requires Admin Token)
*   **Method:** `POST`
*   **URL:** `{{BaseURL}}/api/categories/1/image` (Replace `1` with the Category ID)
*   **Headers:** `Authorization: Bearer <Admin_Token>`
*   **Body (form-data):**
    *   Key: `file` (Select type **File**)
    *   Value: Choose any image from your computer (`.jpg`, `.png`, etc.)

### 6. Get All Categories (No Auth)
*   **Method:** `GET`
*   **URL:** `{{BaseURL}}/api/categories`

### 7. Update Category (🔒 Requires Admin Token)
*   **Method:** `PUT`
*   **URL:** `{{BaseURL}}/api/categories/1`
*   **Headers:** `Authorization: Bearer <Admin_Token>`
*   **Body (raw JSON):**
    ```json
    {
      "name": "Updated Electronics",
      "description": "Updated devices and accessories"
    }
    ```

---

## 🏷️ Products (Admin Only for Write Operations)

### 8. Create Product (🔒 Requires Admin Token)
*   **Method:** `POST`
*   **URL:** `{{BaseURL}}/api/products`
*   **Headers:** `Authorization: Bearer <Admin_Token>`
*   **Body (raw JSON):**
    ```json
    {
      "name": "iPhone 15 Pro",
      "description": "Latest Apple flagship smartphone",
      "price": 999.99,
      "stockQuantity": 10,
      "categoryId": 1
    }
    ```
*   **Demo note:** Note the returned Product `id` (usually `1`) for the next steps.

### 9. Upload Product Image (🔒 Requires Admin Token)
*   **Method:** `POST`
*   **URL:** `{{BaseURL}}/api/products/1/image` (Replace `1` with the Product ID)
*   **Headers:** `Authorization: Bearer <Admin_Token>`
*   **Body (form-data):**
    *   Key: `file` (Select type **File**)
    *   Value: Choose any image from your computer (`.jpg`, `.png`, etc.)

### 10. Get Products List (No Auth)
*   **Method:** `GET`
*   **URL:** `{{BaseURL}}/api/products?categoryId=1&pageSize=10&pageNumber=1`

### 11. Get Product Details (No Auth)
*   **Method:** `GET`
*   **URL:** `{{BaseURL}}/api/products/1`

---

## 🛒 Cart (🔒 Requires User Token)

### 12. Add Product to Cart (🔒 Requires User Token)
*   **Method:** `POST`
*   **URL:** `{{BaseURL}}/api/cart`
*   **Headers:** `Authorization: Bearer <User_Token>`
*   **Body (raw JSON):**
    ```json
    {
      "productId": 1,
      "quantity": 2
    }
    ```

### 13. Get User Cart (🔒 Requires User Token)
*   **Method:** `GET`
*   **URL:** `{{BaseURL}}/api/cart`
*   **Headers:** `Authorization: Bearer <User_Token>`

### 14. Update Cart Item Quantity (🔒 Requires User Token)
*   **Method:** `PUT`
*   **URL:** `{{BaseURL}}/api/cart`
*   **Headers:** `Authorization: Bearer <User_Token>`
*   **Body (raw JSON):**
    ```json
    {
      "productId": 1,
      "quantity": 5
    }
    ```

---

## 📦 Orders (🔒 Requires User Token)

### 15. Place Order (🔒 Requires User Token)
*   **Method:** `POST`
*   **URL:** `{{BaseURL}}/api/orders`
*   **Headers:** `Authorization: Bearer <User_Token>`
*   **Body (raw JSON):**
    ```json
    {
      "shippingAddress": "123 Main Street, Cairo, Egypt"
    }
    ```
*   **Demo note:** Placing the order will:
    1. Validate stock (make sure quantity is less than stock).
    2. Deduct quantity from the product stock (e.g., from 10 to 5).
    3. Empty the user's cart.
    4. Return the order summary.

### 16. Get Orders History (🔒 Requires User Token)
*   **Method:** `GET`
*   **URL:** `{{BaseURL}}/api/orders`
*   **Headers:** `Authorization: Bearer <User_Token>`

### 17. Get Order Details (🔒 Requires User Token)
*   **Method:** `GET`
*   **URL:** `{{BaseURL}}/api/orders/1` (Replace `1` with the Order ID)
*   **Headers:** `Authorization: Bearer <User_Token>`

---

## 🗑️ Clean Up (Optional / For testing Admin Delete)

### 18. Delete Product (🔒 Requires Admin Token)
*   **Method:** `DELETE`
*   **URL:** `{{BaseURL}}/api/products/1`
*   **Headers:** `Authorization: Bearer <Admin_Token>`

### 19. Delete Category (🔒 Requires Admin Token)
*   **Method:** `DELETE`
*   **URL:** `{{BaseURL}}/api/categories/1`
*   **Headers:** `Authorization: Bearer <Admin_Token>`
