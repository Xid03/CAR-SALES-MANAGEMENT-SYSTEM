<h1 align="center">Car Sales Management System</h1>

<p align="center">
  A desktop-based car sales workflow system built with VB.NET Windows Forms and Microsoft Access.
</p>

<p align="center">
  <img alt="VB.NET" src="https://img.shields.io/badge/VB.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white">
  <img alt=".NET Framework" src="https://img.shields.io/badge/.NET_Framework-4.6.1-512BD4?style=for-the-badge&logo=dotnet&logoColor=white">
  <img alt="Windows Forms" src="https://img.shields.io/badge/Windows_Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white">
  <img alt="Microsoft Access" src="https://img.shields.io/badge/Microsoft_Access-A4373A?style=for-the-badge&logo=microsoftaccess&logoColor=white">
  <img alt="Visual Studio" src="https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white">
</p>

<p align="center">
  <a href="https://github.com/Xid03/CAR-SALES-MANAGEMENT-SYSTEM">Repository</a>
  ·
  <a href="#installation">Installation</a>
  ·
  <a href="#usage">Usage</a>
  ·
  <a href="#contact-information">Contact</a>
</p>

---

## Project Overview

**Car Sales Management System** is a Windows desktop application designed to manage a basic car sales process from user login to vehicle selection, checkout, receipt generation, and staff reporting.

The project was developed as an academic group project for CSC301 and demonstrates practical use of VB.NET Windows Forms, event-driven programming, dataset/table adapter integration, and Microsoft Access database storage.

The system supports both customer-facing and administrator-facing workflows, making it suitable as a small dealership prototype or a learning reference for desktop CRUD applications.

## Features

### Customer Module

- Customer sign-in and account registration
- Password visibility toggle for login forms
- Vehicle brand selection workflow
- Toyota and Honda model selection screens
- Vehicle option entry, including transmission and additional pricing
- Checkout form with customer details and payment information
- Tax and total payment calculation
- Receipt display with sale details and current date
- Print preview support for receipts

### Admin and Staff Module

- Administrator login screen
- Staff registration and staff record saving
- Staff position verification flow
- Staff report view with record navigation controls
- Access database integration for user, payment, and staff records

### Project Assets

- Source code for all Windows Forms screens
- Microsoft Access database file
- Final project report PDF
- Visual Studio solution and project files

## Tech Stack

| Layer | Technology |
| --- | --- |
| Programming Language | Visual Basic .NET |
| UI Framework | Windows Forms |
| Runtime | .NET Framework 4.6.1 |
| Database | Microsoft Access `.mdb` |
| Data Access | OleDb, typed DataSet, TableAdapter |
| IDE | Microsoft Visual Studio |
| Project Type | Desktop application |

## Installation

### Prerequisites

Install the following before running the project:

- Windows operating system
- Microsoft Visual Studio 2017 or newer
- .NET Framework 4.6.1 Developer Pack or compatible targeting pack
- Microsoft Access Database Engine or Jet OLEDB provider support

> Note: The project uses `Microsoft.Jet.OLEDB.4.0`, which is commonly available for 32-bit Access database workflows. If database connection issues occur, build the project with an x86 target or install the required Access database provider.

### Clone the Repository

```bash
git clone https://github.com/Xid03/CAR-SALES-MANAGEMENT-SYSTEM.git
cd CAR-SALES-MANAGEMENT-SYSTEM
```

### Open in Visual Studio

1. Open Visual Studio.
2. Select **Open a project or solution**.
3. Open the solution file:

```text
CARSALES/CARSALES.sln
```

### Configure the Database

The database file is included in the repository:

```text
Database/ProjectDB.mdb
```

If the application cannot locate the database, update the connection string in:

```text
CARSALES/CARSALES/App.config
```

Set `ProjectDBConnectionString` to the local path of `Database/ProjectDB.mdb`.

## Usage

1. Build and run the solution in Visual Studio.
2. From the main menu, choose either **Customer** or **Admin**.
3. Customer workflow:
   - Register or sign in.
   - Select a car brand and model.
   - Enter required purchase details.
   - Review payment totals.
   - Generate and print the receipt.
4. Admin workflow:
   - Sign in as an administrator.
   - Register staff details.
   - View staff records and reports.

## Screenshots

Screenshots are not included yet. Recommended screenshot files:

| Screen | Suggested File |
| --- | --- |
| Main Menu | `docs/screenshots/main-menu.png` |
| Customer Login | `docs/screenshots/customer-login.png` |
| Vehicle Selection | `docs/screenshots/vehicle-selection.png` |
| Checkout | `docs/screenshots/checkout.png` |
| Receipt | `docs/screenshots/receipt.png` |
| Admin Dashboard | `docs/screenshots/admin-dashboard.png` |

After adding screenshots, they can be embedded like this:

```md
![Main Menu](docs/screenshots/main-menu.png)
```

## Demo

A demo video or GIF can be added to showcase the full workflow.

Recommended demo path:

```text
docs/demo/car-sales-management-demo.gif
```

Suggested walkthrough:

1. Launch the application.
2. Register or sign in as a customer.
3. Select a vehicle brand and model.
4. Complete checkout details.
5. Generate the receipt.
6. Sign in as admin and view staff/report features.

## Folder Structure

```text
CAR-SALES-MANAGEMENT-SYSTEM/
|-- CARSALES/
|   |-- CARSALES.sln
|   `-- CARSALES/
|       |-- Admin.vb
|       |-- CarList.vb
|       |-- CarList2.vb
|       |-- Choices.vb
|       |-- CustomerSignIn.vb
|       |-- MainMenu.vb
|       |-- Payment.vb
|       |-- Payment2.vb
|       |-- Receipt.vb
|       |-- Register.vb
|       |-- Report.vb
|       |-- StaffRegister.vb
|       |-- ProjectDBDataSet.xsd
|       |-- App.config
|       `-- CARSALES.vbproj
|-- Database/
|   `-- ProjectDB.mdb
|-- CSC301_FINAL_REPORT.pdf
|-- .gitignore
`-- README.md
```

## Future Improvements

- Replace hard-coded local database paths with portable relative paths
- Add stronger validation for login, registration, and payment forms
- Hash stored passwords instead of saving plain text credentials
- Add role-based access control for admin and staff users
- Improve UI consistency across all forms
- Add export options for sales and staff reports
- Add automated backup for the Access database
- Include screenshots and a recorded demo in the repository
- Add installer packaging for easier deployment

## Contact Information

Maintainer: **Xid03**

- GitHub: [https://github.com/Xid03](https://github.com/Xid03)
- Repository: [CAR-SALES-MANAGEMENT-SYSTEM](https://github.com/Xid03/CAR-SALES-MANAGEMENT-SYSTEM)
- Issues: [Open an issue](https://github.com/Xid03/CAR-SALES-MANAGEMENT-SYSTEM/issues)

---

<p align="center">
  Built as a VB.NET Windows Forms project for car sales management.
</p>
