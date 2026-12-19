# Pulse Blood Bank

**C# · Windows Forms · .NET 8 · MySQL 8**

Pulse is my fourth-semester BS Software Engineering project. It follows a blood donation from registration and screening to storage and issue. I built it to explore a practical database problem. What happens when two requests compete for the last available unit?

![Pulse dashboard with four totals, availability for eight blood groups and an emergency request button](Screenshots/03-Overview.png)

[View all 20 screenshots](Screenshots/README.md) · [Open the C# project](Source/BloodBankSystem.csproj) · [Explore the database](Source/SQL/Blood_Bank_Database.sql) · [Run the checks](Source/Checks/README.md)

## A two-unit request

Suppose there are three available A+ units. A hospital requests two. Approval leaves all three in stock. Once an administrator confirms independent clearance and fulfils the request, Pulse issues the two eligible units with the earliest expiry dates. One remains available.

If only one unit is available at that point, Pulse issues nothing. It locks the relevant rows during the transaction so two operators cannot issue the same unit. The request history records each successful status change.

![Request board with pending, approved and closed requests grouped by status](Screenshots/11-Requests.png)

## What you can do

| Area | Workflow |
| --- | --- |
| Overview | Check eight blood groups, shortages, near-expiry units and emergencies. The dashboard refreshes every minute and retains the last successful values if a read fails. |
| Donors | Search by name or blood group and update a donor by ID. |
| Donations | Record a collection, review screening and track individual units. |
| Inventory | Inspect stock levels, minimums, expiry dates and unit movements. |
| Requests | Create standard or emergency requests, filter by blood group, find candidates and review the status history. |
| Staff | Apply for access, approve applications and manage permissions. The service layer checks the signed-in user's role. |
| Reports | Review donation trends, shortages, emergency requests and stock movement. |

## Run it locally

Use Windows, the .NET 8 SDK, Visual Studio with the **.NET desktop development** workload and MySQL 8. The project uses MySql.Data through NuGet.

1. Open [BloodBankSystem.csproj](Source/BloodBankSystem.csproj) and restore NuGet packages. You can build the application before configuring MySQL.
2. For a new demo, create a separate empty MySQL schema, select it in Workbench and run [Blood_Bank_Database.sql](Source/SQL/Blood_Bank_Database.sql). It defines 10 tables, four views and the eight blood groups. Skip this step if you already have a compatible Pulse database.
3. Set `BLOODBANK_CONNECTION` privately for the application process. Alternatively, copy [Database.config.example](Source/Database.config.example) to `Source/Database.config` and put the local MySQL connection settings inside the XML database element. The environment variable takes priority. Keep the private file out of Git.
4. Press **F5**. Sign in with an active account or choose **Apply for staff access**. New applications start as pending.
5. On a fresh classroom database, the database owner must verify the first applicant and assign that account the Administrator role and Active status. After that, administrators can review applications on the Staff screen.

There are no shared sign-in credentials. The local configuration is optional at build time and excluded from published binaries. Connection settings are required to use the database.

## How the code fits together

- [Forms](Source/Forms) contains the desktop screens, event handlers, shared styles and icons.
- [Logic](Source/Logic) checks session permissions and decides which request transitions are allowed.
- [Database](Source/Database) runs parameterized queries and handles transactions.
- [Models](Source/Models) and [Helpers](Source/Helpers) define the records, validation rules and password hashing.

## Verification and scope

The [65 database checks](Source/Checks/README.md) exercise registration, access restrictions, donor edits, expiry, shortages, request history and concurrent issue. They require an isolated MySQL instance with a fresh, empty `pulse_course_checks` database. The checks create fictional records and temporary accounts.

This academic prototype is still under development. The screenshots use fictional data. Matching a blood group alone does not establish clinical compatibility. Pulse has not been validated for patient care.
