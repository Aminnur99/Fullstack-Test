# 🚀 Technical Test – Fullstack Developer
**Submitted by:** Muhammad Amin Nur Hafiz
**Date:** 19/11/2025

---

## 📂 Project Overview
This project consists of two parts:

| Component | Technology | Description |
|----------|------------|-------------|
| **Frontend** | React (Vite) | Login app with role-based dashboard & state management using React Context API |
| **Backend** | .NET 8 Web API | Handles transaction submissions with full validation, discount logic, logging, and Docker support |

---

## 📁 Project Structure
```
fullstack_project/
 ├── react-role-app/      → Frontend (React)
 └── merchant-api/        → Backend (.NET 8)
```

---

## 🛠 Setup Instructions

### 1️⃣ Frontend – React App
#### Requirements
- Node.js (LTS version recommended)
- npm

#### Install & Run
```bash
cd react-role-app
npm install
npm run start
```

#### Access
👉 http://localhost:5173

#### Test Credentials
| Username | Password | Role |
|----------|----------|------|
| admin    | admin123 | admin |
| user     | user123  | user |

---

### 2️⃣ Backend – ASP.NET Core API
#### Requirements
- .NET 8 SDK
- (Optional) Docker

#### Install & Run
```bash
cd merchant-api
dotnet restore
dotnet build
dotnet run
```

#### API URL
👉 **http://127.0.0.1:6000/swagger**

#### Docker Alternative
```bash
docker build -t merchant-api .
docker run -p 8080:80 merchant-api
```

---

## 📊 Sample API Request
```json
{
  "merchantCode": "MK-0001",
  "merchantName": "MEGAKART",
  "merchantPassword": "TVlQQVNTV09SRDEyMw==",
  "orderRefNo": "O-1001",
  "totalAmount": 15000,
  "items": [
    { "itemRef": "A1", "name": "Mouse", "quantity": 2, "unitPrice": 5000 },
    { "itemRef": "A2", "name": "Keyboard", "quantity": 1, "unitPrice": 5000 }
  ],
  "timestamp": "2025-10-07T06:00:00Z",
  "signature": "<generated_signature>"
}
```

---

## 🧠 Approach Summary

### 🟦 Frontend (React)
✔ React Context API for state management  
✔ LocalStorage for session persistence  
✔ `useAuth` custom hook  
✔ ProtectedRoute  
✔ Conditional rendering based on role  
✔ Clean component structure

---

### 🟩 Backend (ASP.NET 8)
✔ `POST /api/orders/submit`  
✔ Full validation & signature verification  
✔ Discount logic with cap (20%)  
✔ Layered architecture (Model → Service → Controller)  
✔ Serilog logging with masked fields  
✔ Docker-ready

---

## 🔥 Technologies Used
| Category | Technologies |
|----------|--------------|
| Frontend | React, Vite, CSS, React Router |
| Backend | .NET 8, C#, Serilog |
| Security | SHA256 signature validation |
| Containerization | Docker |
| Tools | Postman / Swagger |

---

## 📬 Contact
For any questions or clarifications:

📧 aminnur999@gmail.com  
📱 +60-19-5711064

---

💡 *Thank you for reviewing my submission. I look forward to your feedback!*
