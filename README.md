# 🖥️ APEX Computer Management System

<p align="center">
  <img src="https://img.shields.io/badge/Platform-Windows-blue?style=for-the-badge&logo=windows" />
  <img src="https://img.shields.io/badge/.NET-Framework-512BD4?style=for-the-badge&logo=dotnet" />
  <img src="https://img.shields.io/badge/C%23-Windows%20Forms-239120?style=for-the-badge&logo=csharp" />
  <img src="https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver" />
  <img src="https://img.shields.io/badge/IDE-Visual%20Studio%202022-5C2D91?style=for-the-badge&logo=visualstudio" />
</p>

---

## 📋 Table of Contents

- [About the Project](#-about-the-project)
- [Challenges Addressed](#-challenges-addressed)
- [Expected Benefits](#-expected-benefits)
- [Core Features](#-core-features)
- [Technology Stack](#-technology-stack)
- [System Flow](#-system-flow)
- [Future Enhancements](#-future-enhancements)
- [Developers](#-developers)

---

## 📌 About the Project

**APEX Computer Management System** is a streamlined digital platform developed to simplify and centralize retail operations for computer shops. It acts as a central operational hub to track a shop's entire inventory — ranging from standalone individual components to completed custom computer builds.

> 🎯 **Primary Goal:** Maximize store efficiency by automating stock management updates and delivering real-time inventory visibility to serve clients faster.

---

## 🚧 Challenges Addressed

| Challenge | Solution |
|---|---|
| 📝 Disorganized Manual Tracking | Eliminates inefficient manual data entry that causes frequent errors and time wastage |
| 🗂️ Fragmented Data | Replaces scattered information channels with a unified dashboard for parts, peripherals, and custom PC configurations |
| 📉 Lack of Real-Time Insights | Provides live stock level views to prevent missed sales opportunities |
| 🐢 Administrative Bottlenecks | Reduces operational friction caused by slow, manual paper verification practices |

---

## ✅ Expected Benefits

### 👔 For Shop Owners
- Speeds up and streamlines daily operational activities
- Significantly cuts down manual documentation through automation
- Secures real-time visibility over exact stock volumes
- Delivers robust insights into sales metrics and business trends
- Enriches the overall customer buying experience

### 👷 For Employees
- Simplifies sorting, organizing, and looking up stock items
- Accelerates transaction processing and checkouts at the point of sale
- Allows effortless generation of essential operational reports

---

## ⚙️ Core Features

### 🔐 Login Management
Safeguards software security using strict user authentication protocols and admin access permissions.

### 📦 Product Management
Equips administrators with utilities to add new stock items, edit details, search, or delete items.

### 💰 Sales Management
Dynamically handles sales transactions, calculates invoice totals automatically, and generates customer bills.

### 📊 Reports
Compiles critical data into daily sales summaries, monthly performance reviews, and detailed inventory records.

---

## 🛠️ Technology Stack

| Layer | Technology |
|---|---|
| **Frontend** | C# Windows Forms |
| **Backend** | .NET Framework |
| **Database** | Microsoft SQL Server |
| **IDE** | Visual Studio 2022 |
| **DB Management** | SQL Server Management Studio (SSMS) |
| **Version Control** | GitHub |

---

## 🖱️ System Flow

```
┌─────────────┐     ┌───────────┐     ┌──────────────────────┐
│  Login Page │────▶│ Dashboard │────▶│  Product Management  │
└─────────────┘     └───────────┘     └──────────────────────┘
                          │
                          ├──────────────────────▶ Sales Form
                          │
                          └──────────────────────▶ Reports Interface
```

### 📄 Screen Descriptions

**🔑 Login Page**
A secure login prompt requiring credential matching (username and password) to shield business data from unauthorized access.

**🏠 Dashboard**
The main control center. Permits one-click navigation to the Products, Sales, or Reports panels, with dedicated "Exit" and "Logout" buttons.

**🗃️ Product Management Form**
Contains data input entries (Product ID, Name, Price, Quantity) along with a real-time item grid. Control buttons: **Add**, **Update**, **Delete**, **Select**, **Clear**.

**🛒 Sales Form**
Used by floor staff to insert customer details and select items. Dynamically computes transaction costs based on buying quantity and finalizes billing via the **"Pay"** trigger.

**📈 Reports Interface**
Provides controls to filter and pull data summaries for Products, Customers, or Sales performance, with a **"Back"** navigation switch to return to the home screen.

---

## 🚀 Future Enhancements

- [ ] **Barcode Scanner Integration** — Hardware scanning workflows to accelerate product identification and reduce customer wait times
- [ ] **Customer & Supplier Management Modules** — Dedicated sub-systems to monitor individual customer purchase histories and manage supplier pipelines
- [ ] **Email Invoice Generation** — Automatic digital invoice receipts routed directly to customer email inboxes post-purchase
- [ ] **Cloud Database Support** — Upgraded storage to a secure cloud backend for global accessibility and reliable off-site data preservation
- [ ] **Mobile Companion Application** — Secondary mobile app to let managers track shop performance remotely on the go

---

## 👨‍💻 Developers

<table>
  <tr>
    <td align="center"><b>Harsha Maduranga</b></td>
    <td align="center"><b>Sahan Maduranga</b></td>
    <td align="center"><b>Kavindu Sadan</b></td>
    <td align="center"><b>Swnuri Chamodya</b></td>
    <td align="center"><b>Tharushi Nethmini</b></td>
  </tr>
</table>

---

<p align="center">
  Made with ❤️ by the APEX Development Team
</p>
