# Cafe Shop Management System - ADO.NET & WinForms

## Project Overview
This repository contains a comprehensive Desktop Application for a Cafe Shop, built using **C# Windows Forms (WinForms)** and **ADO.NET**. The primary focus of this project is to implement robust **Master-Details CRUD operations**, allowing users to manage customers, multiple product orders, and billing seamlessly within a single transaction interface.

This project was developed under the ISDB-BISEW IT Scholarship Programme as Monthly Project 02 (Module 04).

## Project Architecture & UI
Below is the snapshot of the Solution Architecture:

![Solution Explorer](Solution_Structure.png)

## Application Screenshots
Here are some key interfaces from the application, demonstrating the UI design and functionality:

### Authentication
* **Login Form:** A clean interface for user authentication.
  ![Login Form](Login_Form.jpg)

### Core Management Modules
* **Homepage/Dashboard:** The central hub providing access to all modules.
  ![Homepage](Homepage.jpg)
* **Product Category Management:** Interface for managing product categories.
  ![Category Management](Category_Management.jpg)
* **Product Management:** A form for managing individual products, with support for product images.
  ![Product Management](Product_Management.jpg)

### Order & Billing (Master-Details)
* **Order Management Form:** The primary interface for creating and managing master-details orders, calculating totals, and managing cart items. This is a key feature showing the complex ADO.NET and data binding logic.
  ![Order Management](Order_Management.png)

## Core Features Implemented
* **Master-Details Data Handling:** Engineered a complex `OrderManagementForm` that handles the 'Master' record (Customer & Order Info) and 'Details' records (Multiple Order Items) simultaneously.
* **Relational Database Integration:** Designed a fully normalized **MS SQL Server** database with structured tables (`Customer`, `Orders`, `OrderDetails`, `Product`, `ProductCategory`) enforcing primary and foreign key constraints.
* **ADO.NET Data Access:** Utilized core ADO.NET components (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `DataTable`) for direct and efficient database interactions.
* **Dynamic Grid UI:** Implemented interactive `DataGridView` controls for real-time order cart management (adding, updating, and removing items before final checkout).
* **Automated Calculations:** Built-in logic to auto-calculate item amounts, total bills, and manage available inventory quantities dynamically.
* **Report Generation:** Integrated reporting tools to generate professional invoices and business summaries.

## Technology Stack
* **Language:** C#
* **Framework:** .NET Framework (Windows Forms)
* **Data Access Technology:** ADO.NET
* **Database:** MS SQL Server
* **Reporting:** Integrated Reporting Services (RDLC/Crystal Reports)

## Database Setup Instructions
To run this project locally:
1. Open SQL Server Management Studio (SSMS).
2. Execute the provided `CafeShopManagementDB.sql` script located in the repository.
3. This will create the database, tables, relationships, and populate them with sample cafe data.
4. Update the connection string in the `App.config` file of the C# project to match your local SQL server instance.
