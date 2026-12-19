# Pulse database checks

These checks write fictional data. Use a **fresh, empty, disposable**
`pulse_course_checks` database on an isolated MySQL 8 instance. Do not use
the application database or a server that holds production data.

1. Create the empty test database on the isolated instance. Leave it empty.
2. Set `BLOODBANK_CONNECTION` privately for the test process only. Verify the
   server and database before running. The account needs permission to create
   tables and views and to read and write records in this test database only.
3. Run `dotnet run --project Checks/Checks.csproj` from the **Source** folder.
4. Discard the isolated instance after the run. Use a new database for a repeat.

This portable copy of the checks reads the packaged schema and Fixtures.sql.
It checks the database name and rejects a nonempty schema before loading records.
It generates temporary sign-ins using the existing password helper. No stored
demo passwords are required. The original 65 checks are included.
