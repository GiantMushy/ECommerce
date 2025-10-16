# E-Commerce Platform

A complete e-commerce system that runs in Docker.

---

## **What You'll Build**

A full e-commerce platform with:
- Shopping cart and products
- Google login (via Auth0)
- Order management
- Everything runs in Docker

---

## **Quick Start**

### **Step 1: Install Required Software**

You need these 3 things:

1. **Docker Desktop** 
   - Download: https://www.docker.com/products/docker-desktop
   - Install and start it
   - ✅ You'll see a whale icon in your taskbar

2. **Git**
   - Download: https://git-scm.com/downloads
   - Install with default settings

3. **Auth0 Account**
   - Go to: https://auth0.com
   - Click "Sign Up" (use Google to sign up - it's faster!)
   - ✅ You'll get a free account

---

### **Step 2: Get the Code**

Open a terminal and run:

```bash
# Download the project
git clone https://github.com/GiantMushy/ECommerce.git
cd ECommerce
```

---

### **Step 3: Setup Auth0**

#### **3.1 Create API**

1. Login to https://manage.auth0.com
2. Click **"Applications"** (left sidebar) → **"APIs"**
3. Click **"Create API"** button
4. Fill in:
   - **Name**: `E-Commerce API`
   - **Identifier**: `https://ecom-api.dev.is`
   - Leave everything else default
5. Click **"Create"**
6. ✅ **Write down the Identifier** - you'll need it!

#### **3.2 Create Web Application**

1. Click **"Applications"** → **"Applications"**
2. Click **"Create Application"**
3. Fill in:
   - **Name**: `E-Commerce Web App`
   - **Type**: Select **"Regular Web Applications"**
4. Click **"Create"**
5. Go to **"Settings"** tab
6. Scroll down to **"Application URIs"**
7. Fill in:
   - **Allowed Callback URLs**: 
     ```
     http://localhost:3000/api/auth/callback/auth0
     ```
   - **Allowed Logout URLs**: 
     ```
     http://localhost:3000
     ```
   - **Allowed Web Origins**: 
     ```
     http://localhost:3000
     ```
8. Scroll to bottom and click **"Save Changes"**
9. ✅ **Copy these 3 values** (keep them somewhere safe):
   - **Domain** (looks like: `xxx.auth0.com`)
   - **Client ID** (looks like: `aBc123XyZ...`)
   - **Client Secret** (click "Show" to see it)

#### **3.3 Create M2M Application**

1. Click **"Applications"** → **"Applications"**
2. Click **"Create Application"**
3. Fill in:
   - **Name**: `Gateway M2M`
   - **Type**: Select **"Machine to Machine Applications"**
4. Click **"Create"**
5. **Select your API**: `E-Commerce API`
6. Click **"Authorize"**
7. ✅ **Copy these 2 values**:
   - **Client ID**
   - **Client Secret**

#### **3.4 Enable Google Login**

1. Click **"Authentication"** (left sidebar)
2. Click **"Social"**
3. Find **"Google"** in the list
4. Toggle it **ON** (switch to green)
5. Click **"Save"** (you can use Auth0's dev keys)

#### **3.5 Create Custom Action (Optional but Recommended)**

1. Click **"Actions"** (left sidebar)
2. Click **"Library"**
3. Click **"Build Custom"**
4. Fill in:
   - **Name**: `Forward User Claims`
   - **Trigger**: Select **"Login / Post Login"**
   - **Runtime**: **Node 22**
5. Click **"Create"**
6. Replace the code with:
   ```javascript
   exports.onExecutePostLogin = async (event, api) => {
     const namespace = 'https://ecom-api.dev.is/';
     
     if (event.user.given_name) {
       api.accessToken.setCustomClaim(namespace + 'name', event.user.given_name);
     }
     
     if (event.user.email) {
       api.accessToken.setCustomClaim(namespace + 'email_address', event.user.email);
     }
   };
   ```
7. Click **"Deploy"** (top right)
8. Click **"Triggers"** (left sidebar)
9. Click **"Login"**
10. Drag your **"Forward User Claims"** action into the flow
11. Click **"Apply"**

---

### **Step 4: Configure the Project**

#### **4.1 Update Gateway Config**

**File: `gateway/appsettings.json`**

Find this section and replace with YOUR values:

```json
{
  "Auth0": {
    "Domain": "https://YOUR_TENANT.auth0.com/",
    "Audience": "https://ecom-api.dev.is",
    "ClientId": "YOUR_M2M_CLIENT_ID",
    "ClientSecret": "YOUR_M2M_CLIENT_SECRET"
  }
}
```

Replace:
- `YOUR_TENANT.auth0.com` → Your Auth0 domain
- `YOUR_M2M_CLIENT_ID` → M2M Client ID from Step 3.3
- `YOUR_M2M_CLIENT_SECRET` → M2M Client Secret from Step 3.3

#### **4.2 Update Docker Compose**

**File: `docker-compose.yml`**

Find the `web_app` section and update:

```yaml
web_app:
  environment:
    - AUTH0_SECRET=PASTE_RANDOM_STRING_HERE
    - AUTH0_BASE_URL=http://localhost:3000
    - AUTH0_ISSUER_BASE_URL=https://YOUR_TENANT.auth0.com/
    - AUTH0_CLIENT_ID=YOUR_WEB_APP_CLIENT_ID
    - AUTH0_CLIENT_SECRET=YOUR_WEB_APP_CLIENT_SECRET
    - AUTH0_AUDIENCE=https://ecom-api.dev.is
```

Replace:
- `PASTE_RANDOM_STRING_HERE` → Run this command: `openssl rand -hex 32` (paste the output)
- `YOUR_TENANT.auth0.com` → Your Auth0 domain
- `YOUR_WEB_APP_CLIENT_ID` → Web App Client ID from Step 3.2
- `YOUR_WEB_APP_CLIENT_SECRET` → Web App Client Secret from Step 3.2

---

### **Step 5: Start Everything!**

Open a terminal in the `ECommerce` folder and run:

```bash
docker compose up --build
```

you can also do -d for it to build and run in the background

```bash
docker compose up --build -d
```

**Wait 2-3 minutes...** You'll see a lot of text scrolling. Wait until you see:

```
ecommerce_web    | ✓ Ready in 77ms
catalog_api      | Application started
orders_api       | Application started
api_gateway      | Application started
```

**Everything is ready!**

---

### **Step 6: Test It!**

1. Open your browser
2. Go to: **http://localhost:3000**
3. Click **"Log In"**
4. Login with Google
5. Click **"View Products"** - you should see 5 products!
6. Click **"Create Order"** - fill the form and submit
7. Click **"View Orders"** - you should see your order!

---

## **What's Running?**

Once started, you have:

| Service | URL | What it does |
|---------|-----|--------------|
| **Web App** | http://localhost:3000 | Shopping website |
| **API Gateway** | http://localhost:5000 | Routes all requests |
| **Catalog API** | http://localhost:5001/swagger | Manage products |
| **Orders API** | http://localhost:5002/swagger | Manage orders |
| **Database** | localhost:5432 | Stores everything |

---

## **Common Commands**

```bash
# Start everything
docker-compose up

# Start in background
docker-compose up -d

# Stop everything
docker-compose down

# Stop and delete database (fresh start)
docker-compose down -v

# See what's running
docker-compose ps

# See logs
docker-compose logs -f

# Restart just the web app
docker-compose restart web_app
```

---

## **Troubleshooting** 

Some of the troubleshooting i had to do when i was trying to run it and it did not work

### **Problem: Port 3000 is already in use**

I had this problem since i forgot i was running npm run dev and so docker would fail

**Fix:**
```bash
# Find what's using port 3000
lsof -i :3000

# Kill it (replace PID with the number you see)
kill -9 PID

# Or kill all node processes
pkill -f node
```

### **Problem: "Cannot connect to Docker"**

**Fix:**
- Make sure Docker Desktop is running
- Look for the whale icon in your taskbar
- Restart Docker Desktop

### **Problem: Login button doesn't work**

**Fix:**
- Check Auth0 callback URLs (Step 3.2)
- Make sure they're exactly: `http://localhost:3000/api/auth/callback/auth0`
- No spaces, no extra slashes!

### **Problem: No products showing**

**Fix:**
```bash
# Restart everything
docker-compose down
docker-compose up --build
```

### **Problem: Can't see orders**

**Fix:**
- Make sure you're logged in
- Try creating a new order first
- Check logs: `docker-compose logs orders_api`

---

## **View Database**

### **Option 1: Command Line**

```bash
# Connect to database
docker exec -it ecommerce_postgres psql -U admin -d catalogdb

# View products
SELECT * FROM products;

# View categories
SELECT * FROM categories;

# Switch to orders database
\c ordersdb

# View orders
SELECT * FROM orders;

# Exit
\q
```

### **Option 2: Use DBeaver**

Arnar uses it and so i did. 

1. Download DBeaver: https://dbeaver.io/download/
2. Install it
3. Create new connection:
   - **Type**: PostgreSQL
   - **Host**: `localhost`
   - **Port**: `5432`
   - **Database**: `catalogdb`
   - **Username**: `admin`
   - **Password**: `admin123`
4. Click "Test Connection" → "OK"
5. Double-click tables to view data!

---

## **How to Add Products**

### **Method 1: Via Swagger**

1. Go to: http://localhost:5001/swagger
2. Find **POST /api/products**
3. Click **"Try it out"**
4. Paste this JSON:
   ```json
   {
     "name": "Gaming Mouse",
     "description": "RGB Gaming Mouse",
     "price": 59.99,
     "categoryId": 1
   }
   ```
5. Click **"Execute"**
6. ✅ Product added!
7. Refresh your website to see it!

### **Method 2: Via curl**

```bash
curl -X POST http://localhost:5001/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Gaming Keyboard",
    "description": "Mechanical RGB Keyboard",
    "price": 89.99,
    "categoryId": 1
  }'
```

---

## **Project Structure**

```
ECommerce/
├── api/
│   ├── Catalog.API/      # Products & Categories
│   ├── Orders.API/       # Order Management
│   └── Auth0.API/        # Old template (not used)
├── gateway/              # API Gateway
├── ecommerce-web/        # Next.js Frontend
├── docker-compose.yml    # Orchestrates everything
└── README.md            # This file!
```

---

## setup.sh

You do not need to use this but i have it so if you think you are done and want to be sure you can run
This only works on mac and linux. No powershell script implemented. You would need to use git bash to run it.

- chmod +x setup.sh
- and
- ./setup.sh

However if it says you are done it does not know if your secrets are correct! So if it still does not work check them again
