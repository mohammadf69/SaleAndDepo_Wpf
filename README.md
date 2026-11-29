# SaleAndDepo_Wpf

Sales and Inventory Management System

A Windows desktop application built with C# and WPF for managing sales, customers, products, inventory movements, user access, and business reports.

> **Project status:** This is a legacy .NET Framework desktop application. The repository documents the codebase, but a clean build and end-to-end setup have not been verified in this environment.

## Features

- Customer registration, search, editing, activation, and deactivation
- Product and product-price management
- Sales invoice creation and viewing
- Inventory movement tracking
- User management and permission checks
- User activity and login/logout logging
- Sales charts and best-selling product information
- Crystal Reports-based reporting
- SMS integration through the SMS.ir SOAP web service

## Technology Stack

- **Language:** C#
- **Desktop UI:** Windows Presentation Foundation (WPF) and XAML
- **Runtime:** .NET Framework 4.8
- **Database:** Microsoft SQL Server
- **Data access:** Entity Framework 6 / Database-First EDMX
- **Reporting:** SAP Crystal Reports
- **External service:** SMS.ir SOAP Web Service

## Solution Structure

```text
project/
├── foroosh/
│   ├── windows/                 # WPF windows and application workflows
│   ├── Web References/           # Generated SMS SOAP service reference
│   ├── theme/                    # WPF themes
│   ├── img/                      # UI assets
│   ├── App.config                # Application and database configuration
│   └── foroosh.csproj            # Main WPF application
├── DataAccessLayer/
│   ├── Model1.edmx               # Entity Framework data model
│   ├── Model1.Context.cs         # Generated database context
│   ├── *.cs                      # Entity and query result classes
│   └── DataAccessLayer.csproj
└── project.sln
```

## Prerequisites

- Windows
- Visual Studio with the **.NET desktop development** workload
- .NET Framework 4.8 Developer Pack
- Microsoft SQL Server
- SAP Crystal Reports for Visual Studio and the matching runtime
- The third-party Persian date and WPF toolkit assemblies referenced by the project

Some referenced assemblies currently use developer-machine paths under a local `Desktop\taghvim` directory. Those dependencies must be obtained from their legitimate source and configured with repository-relative paths before the solution can build on another machine. They are not bundled here.

## Configuration

1. Create or restore the SQL Server database expected by the Entity Framework model.
2. Open `foroosh/App.config`.
3. Update the `anbarzamzamEntities` connection string for your SQL Server instance and database.
4. Install the compatible Crystal Reports runtime.
5. Configure SMS.ir credentials through an appropriate secure configuration mechanism before enabling SMS sending.

Do not commit real database passwords, SMS credentials, customer data, or other secrets. Use local configuration for credentials and keep it out of version control.

> The repository does not currently provide a verified database backup or a complete first-run database provisioning script. A database matching `DataAccessLayer/Model1.edmx` is required.

## Build and Run

1. Clone the repository:
   ```bash
   git clone https://github.com/mohammadf69/SaleAndDepo_Wpf.git
   ```
2. Open `project.sln` in Visual Studio.
3. Restore NuGet packages.
4. Resolve the third-party assembly references described above.
5. Configure SQL Server and the application connection string.
6. Build the solution and run the WPF startup project.

## Security Notes

- SQL query parameters should be used for all values originating from user input. Customer and inventory search queries use parameterized SQL.
- Keep connection strings and service credentials appropriate for your own environment.
- Do not use production customer or business data when testing a public copy of this project.

## Known Limitations

- The project targets .NET Framework 4.8 rather than modern .NET.
- Several legacy third-party dependencies need manual setup.
- The database must be provisioned separately.
- Build and runtime compatibility have not been independently validated on a clean machine.

## License

No license is currently included. Unless a license is added, all rights remain with the copyright holder and reuse, modification, and redistribution are not automatically granted.
