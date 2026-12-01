MovieRentalDesk — Team 06
CMPT 291 Final System

Requirements
- Windows 10/11, Visual Studio 2022 with .NET desktop development workload
- .NET 8 Windows Forms SDK, Microsoft.Data.SqlClient (NuGet restore)
- Microsoft SQL Server Express or equivalent SQL Server instance
- SQL Server Management Studio (SSMS)

Database setup
1. Open SSMS and connect to the SQL Server instance.
2. Back up any existing project database. The CREATE script drops existing tables before recreating them.
3. Run CMPT291_Lab9_Team06_Create.sql in a fresh database setup.
4. Run CMPT291_Lab9_Team06_Insert.sql once to load sample data.
5. Run 05_SQL_Verification.sql to inspect business-rule consistency and row counts.
6. Run 04_SQL_Reports.sql to inspect the five reports.
7. Run 05_SQL_B3_Index.sql to create the optional Lab 11 index if it has not been created already.

Database name: MovieRental_Team06. Sample records are illustrative; some use relative GETDATE() timestamps and will eventually expire. Re-running INSERT alone creates duplicate records or key conflicts; reset intentionally only after making a backup.

Visual Studio application
1. Open MovieRentalDesk.sln.
2. Restore NuGet dependencies and confirm Microsoft.Data.SqlClient is installed.
3. In MovieRentalDesk/Db.cs, change Server=localhost\SQLEXPRESS to your machine's instance name if needed. The project uses Windows integrated authentication and TrustServerCertificate=True for local development.
4. Build → Rebuild Solution; start the application with F5.
5. Select Employee to reach employee navigation or Customer to open the read-only customer dashboard.
6. Select a demonstration customer to see details, calculated charges and active/all rental links. Role selection is not authentication.

Database rules to be aware of
- Each Rental record is charged $5; the application must prevent a sixth active link.
- Active streaming links have expire_time > GETDATE() and manually_expired_at IS NULL.
- Inactive customers and unavailable movies should be refused by the rental workflow.
- Actor reviews require a credited actor in the movie actually rented.

