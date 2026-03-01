# Cafe-Management-System
I make a professional Cafe Management System desktop application built using C# (Windows Forms) and Microsoft SQL Server. The system efficiently manages orders, inventory, billing, and stock updates using a clean Three-Tier Architecture (Presentation, Business Logic, Data Layer).
☕ Cafe Management System

A professional Cafe Management System desktop application built using C# (Windows Forms) and Microsoft SQL Server. The system efficiently manages orders, inventory, billing, and stock updates using a clean Three-Tier Architecture (Presentation, Business Logic, Data Layer).

🚀 Features

Product Management: Add, update, delete food and beverage items.

Category Management: Organize products into categories (Drinks, Fast Food, etc.).

Order Placement: Create new orders with multiple items.

Automatic Bill Calculation: Subtotal, tax, and total calculation.

Stock Management: Automatically decreases stock when an order is placed.

Inventory Status: Shows available/unavailable items based on quantity.

Search & Filter: Search products by name or category.

Reports: View order history and sales details.

User-Friendly UI: Interactive forms, DataGridView, ComboBoxes, and clean layout.

🗄 Database Structure

Products

Categories

Orders

OrderDetails

Users (Optional)

Inventory

Each order is stored in Orders and related items in OrderDetails, maintaining relational integrity.

🛠 Technology Stack

Language: C# (Windows Forms)

Database: Microsoft SQL Server

Architecture: Three-Tier Architecture

Tools: Visual Studio, SSMS

⚙ Installation

Open SQL Server Management Studio (SSMS).

Create a new database (e.g., CafeDB).

Run the provided SQL scripts (tables + sample data already included).

Open the solution in Visual Studio.

Update the connection string:

Data Source=YourServerName;Initial Catalog=CafeDB;Integrated Security=True;Encrypt=False;

Build and run the project.
