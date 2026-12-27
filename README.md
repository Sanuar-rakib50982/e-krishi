# E-Krishi (ই-কৃষি): Smart Agriculture Management System

A Bengali-language desktop application that connects farmers, agricultural officers and administrators. Farmers record their crops and get seed suggestions, officers analyse crop data and send advice, and admins manage everyone. Built with C# Windows Forms and SQL Server.

Group project for the Object Oriented Programming 2 course (CSC2210) at American International University-Bangladesh (AIUB), Spring 2024-25. **I was the team leader.**

![Login screen](screenshots/login.png)

## Roles
| Role | What they can do |
|---|---|
| **Farmer (কৃষক)** | Register and log in, add, edit and delete crops, get seed and cultivation suggestions, record market sales, read officers' notices |
| **Agricultural officer (কৃষি অফিসার)** | View all farmers' crop data, filter it by crop, season and date, see yield charts, send notices to farmers |
| **Admin (অ্যাডমিন)** | Add, update and delete users, and open the crop, market and report modules |

## Main features
- **Fully Bengali interface** for farmers who are more comfortable in Bengali than English
- **Role-based dashboards:** after login, each user sees only their own modules
- **Seed suggestions:** recommends seed varieties (such as BRRI dhan29 for Boro rice) based on crop, season and land size, along with cultivation tips
- **Crop report:** filters crops by name, season and date range and draws an estimated yield chart
- **Notices:** officers publish advice that farmers see on their notice board
- **Market records:** farmers log quantity, price per kg and buyer for each sale

## Screenshots
| Farmer dashboard | Crop management with suggestions |
|---|---|
| ![Farmer dashboard](screenshots/farmer-dashboard.png) | ![Crop management](screenshots/crop-management.png) |

| Officer's crop report | Admin user management |
|---|---|
| ![Crop report](screenshots/crop-report.png) | ![User management](screenshots/user-management.png) |

| Registration | Market info |
|---|---|
| ![Registration](screenshots/register.png) | ![Market info](screenshots/market-info.png) |

More screens are in the [`screenshots`](screenshots) folder.

## Design
| ER diagram | Use case diagram |
|---|---|
| ![ER diagram](screenshots/er-diagram.png) | ![Use case diagram](screenshots/use-case-diagram.png) |

## Code structure
The project separates the interface, data objects and database code:
```
E_krishi/
  Forms/    Windows Forms screens (login, dashboards, crops, market, notices, reports, users)
  Models/   User, Crop, Market and Notice classes
  DAL/      Data access layer: one class per table, using parameterised SQL queries
database/
  schema.sql   creates the database and its four tables
```

## Tools
C#, .NET Framework 4.7.2, Windows Forms, Microsoft SQL Server, ADO.NET, Visual Studio

## How to run
1. Install [Visual Studio](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload, and [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) with SQL Server Management Studio.
2. Open SQL Server Management Studio, connect to your local server, and run `database/schema.sql`.
3. Open `E_krishi.sln` in Visual Studio and press **F5**.
4. Click the registration link on the login screen to create an account.

The app connects to `localhost` with Windows authentication. If your SQL Server has a different name, such as `.\SQLEXPRESS`, change the connection string at the top of each file in `DAL/`.

## Limitations and future work
- Passwords are stored as plain text. They should be hashed.
- Anyone can register as an admin. Admin accounts should only be created by another admin.
- The connection string is repeated in each DAL file instead of being kept in `App.config`.
- Seed suggestions follow fixed rules. Real weather and soil data could improve them.

## Report
The full project report is in [`docs/E-Krishi_Project_Report.pdf`](docs/E-Krishi_Project_Report.pdf).

## Team
Md. Sanuar Alam Rakib, Md. Efat Al Khalid Sahadout
