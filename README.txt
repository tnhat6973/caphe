
CoffeeInvoice - Complete version (Turnkey)
This project is prepared for Visual Studio 2022, .NET 6 Windows Forms (VB.NET).
What's improved in this "complete" package:
- Proper forms for creating invoices (InvoiceCreateForm) with product list, cart grid and totals.
- Parameterized SQL queries to avoid SQL injection.
- Passwords hashed with SHA256 (Auth.HashPassword) and employee create/edit form handles hashing.
- Add/Edit forms for Employees, Customers, Menu with validation.
- Invoice items saved in InvoiceItems table, and invoices saved with totals.

How to run:
1. Extract the zip and open CoffeeInvoice.sln in Visual Studio 2022.
2. Create the database:
   - Run the included database.sql script on SQL Server LocalDB (or any SQL Server instance).
   - The script now inserts admin with hashed password 'admin123'. If using another server, update DataAccess.ConnectionString in DataAccess.vb.
3. Build and Run. Login sample: admin / admin123

Notes:
- Printing/export to PDF is not implemented to keep project dependency-free. If you want PDF export, I can add it (requires a library or printing code).
- UI is functional but simple; you can style it later.
