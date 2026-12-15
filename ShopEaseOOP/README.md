# ShopEase – Login, Registration, Roles and Security

OOP2 Lab 09 project. A C# Windows Forms desktop application with a SQL Server LocalDB database. Users register and log in, and each role sees its own dashboard.

## Features

- **Registration** with input validation (ErrorProvider), duplicate username and email checks, and role selection (Customer or Shop Owner).
- **Approval flow:** Customers are `Active` at once. Shop Owners are `Pending` until the Super Admin approves them.
- **Login** with SHA-256 password hashing, parameterized SQL, and a lock after 3 failed attempts. Pending and Suspended accounts get a clear message.
- **Roles with polymorphism:** an abstract `User` class with `SuperAdmin`, `ShopOwner` and `Customer` subclasses. Each overrides `CreateDashboard()`, so the login form never checks the role with if-else.
- **Session:** a static `Session` class remembers the logged-in user. Logout clears it and returns to a blank login form.
- **Super Admin screen:** user list with a search box, role and status filters, and Approve / Suspend with a confirmation. The Super Admin account cannot be suspended.
- **SQL injection demo:** a separate project that runs the same login unsafely (string concatenation) and safely (parameters).

## Tech stack

- C# 7.3, .NET Framework 4.8, Windows Forms
- SQL Server LocalDB (`ADO.NET`, `System.Data.SqlClient`)
- Visual Studio 2022

## Project structure

```
Lab09/
├── ShopEase_Lab09.sln
├── Database/
│   └── ShopEaseDB.sql          # creates the database, tables and sample data
├── ShopEase/                   # main application (one folder, one namespace)
│   ├── User.cs                 # abstract User + SuperAdmin, ShopOwner, Customer
│   ├── Cart.cs
│   ├── Session.cs
│   ├── DbHelper.cs             # opens connections, runs queries
│   ├── UserRepository.cs       # login, register, user list, status change
│   ├── PasswordHasher.cs       # SHA-256 hashing
│   ├── Validator.cs            # input checks
│   ├── LoginForm.cs            # + .Designer.cs
│   ├── RegisterForm.cs         # + .Designer.cs
│   ├── SuperAdminForm.cs       # + .Designer.cs
│   ├── ShopOwnerForm.cs        # + .Designer.cs
│   ├── CustomerForm.cs         # + .Designer.cs
│   ├── Program.cs
│   └── App.config              # connection string
└── InjectionDemo/              # unsafe vs safe login demo
```

## Getting started

### Requirements

- Windows with Visual Studio 2022
- Workloads: **.NET desktop development** and **Data storage and processing** (this installs SQL Server LocalDB)

### Steps

1. Clone the repository and open `ShopEase_Lab09.sln` in Visual Studio.
2. Create the database:
   - Open **View > SQL Server Object Explorer**.
   - Expand `(localdb)\MSSQLLocalDB`, right-click it and choose **New Query**.
   - Paste the contents of `Database/ShopEaseDB.sql` and click **Execute**.
   - The script can be run again at any time. It drops and recreates `ShopEaseDB`.
3. Set `ShopEase` as the startup project and press **F5**.
4. To run the injection demo, set `InjectionDemo` as the startup project instead.

If your SQL Server instance has a different name, change the connection string in `App.config` (in both projects).

## Sample accounts

The password for every account is `1234`.

| Username | Role | Status |
|----------|------|--------|
| `admin`  | SuperAdmin | Active |
| `karim`  | ShopOwner (TechZone) | Active |
| `nasrin` | ShopOwner (BookHouse) | Active |
| `rafi`   | Customer | Active |
| `sadia`  | Customer | Active |
| `tanvir` | ShopOwner | Pending (cannot log in until approved) |

## How roles work

1. The `Users` table stores each user's `Role`, limited to three values by a CHECK constraint.
2. `UserRepository.Login()` reads the role and creates the matching object: `SuperAdmin`, `ShopOwner` or `Customer`.
3. `LoginForm` calls `user.CreateDashboard()`. Each subclass overrides it and returns its own form, so the correct dashboard opens without checking the role in the form.
4. `Session.CurrentUser` holds the logged-in user until logout.

## Security notes

- Passwords are never stored or compared in plain text. Only the SHA-256 hash is saved.
- Every SQL statement uses `@parameters`. User input is never joined into the SQL text.
- Try the username `admin' --` in `InjectionDemo`: the unsafe login lets you in without a password, and the safe login refuses.

## Author

Md Khalakun Nur Chy – CSE, American International University-Bangladesh (AIUB)
