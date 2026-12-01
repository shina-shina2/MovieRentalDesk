MovieRentalDesk — Team 06
CMPT 291 Final System

## Requirements
- Windows 10/11, Visual Studio 2022 with .NET desktop development workload
- .NET 8 Windows Forms SDK, Microsoft.Data.SqlClient (NuGet restore)
- Microsoft SQL Server Express or equivalent SQL Server instance
- SQL Server Management Studio (SSMS)


## Database Setup

1. Open SQL Server Management Studio (SSMS).
2. Connect to your local SQL Server instance.
3. Back up the existing MovieRental_Team06 database if needed.
4. Run CMPT291_Lab9_Team06_Create.sql.
5. Run CMPT291_Lab9_Team06_Insert.sql.
6. Run CMPT291_Lab9_Team06_Queries.sql to verify the data and execute the five reports.

The database name is MovieRental_Team06.

The CREATE script also creates IX_Rental_Customer, an index used for customer rental lookups.

Warning: The CREATE script drops and recreates the existing tables. Running it will remove previously stored records.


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

