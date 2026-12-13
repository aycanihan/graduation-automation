# Graduation Automation

A web application that manages the graduation application workflow of a university department, from the student's application through advisor review and commission voting to the final graduation list.

**Status:** in development

Screenshots coming soon

## What it does

The app models the real approval chain of a graduation application. Each role has its own panel:

**Student**
- Signs in with a student number and password.
- Completes contact details: employment status (the workplace is required when employed), email and mobile phone. The email is validated and the phone number is normalised to the `05XXXXXXXXX` format.
- Starts a graduation application. This is only possible once the contact details are complete, and only one application can be in progress at a time.
- The application is automatically assigned to the nearest upcoming planned graduation session.
- Follows the application status and the full history of actions taken on it.

**Advisor**
- Sees applications from their own students only.
- Approves, returns (sends back to the student) or rejects an application. Returning and rejecting require a written reason.
- An approved application moves on to the commission.

**Commission member**
- Votes to approve or reject each application under commission review, with an optional comment.
- Each member can vote once per application (enforced by a unique index as well as in the controller).
- An application is approved by the commission once it reaches 3 approval votes.

**Head of department**
- Plans graduation sessions, each marked as mid-month or end-of-month. Sessions must be in the future and dates cannot repeat.
- Generates the graduation list for a session: the session is closed, and every application in it that the commission approved becomes a graduate record. The panel warns about applications still in progress.
- Browses and searches graduates by name or student number.
- **Reports page:** total graduates, graduates of the most recently closed session, pending and total applications, graduates per session and the distribution of application statuses, all filterable by a date range.
- **CSV export of graduates** for the selected date range (semicolon-separated UTF-8 with BOM so it opens correctly in Turkish Excel; cells that start with `=`, `+`, `-` or `@` are escaped against formula injection).

**Department secretary**
- Picks a graduation session and sees the students graduating (or already graduated) in it, limited to student number, full name and GPA.

**Across the app**
- Password sign-in for students and staff. Passwords are stored only as salted PBKDF2 hashes (ASP.NET Core Identity `PasswordHasher`).
- **Automatic session planning:** a background service runs at startup and then every 6 hours. It keeps planned sessions ready for the next two months (the 15th and the last day of each month) and generates the graduation list for any planned session whose date has passed, including sessions missed while the app was down.
- Every important action (application, decisions, votes, sessions, lists) is written to an audit log.
- Multi-step changes are saved in a single transaction, and conditional updates protect against double submissions (for example two clicks creating the same list twice).
- The user interface is in Turkish.

### Planned

These parts of the workflow are designed but **not implemented yet**:

- Application windows that open on the 1st and the 15th of each month (today the app works with planned mid-month and end-of-month sessions).
- Upload and verification of mandatory documents.
- A revision request from the commission back to the student (today only the advisor can return an application).
- Dynamic clearance status for each student: Clear, Pending or Exempt (Temiz / Bekliyor / Muaf).

## Tech stack

- **ASP.NET Core MVC** (.NET 9) with **Razor** views
- **Entity Framework Core 9** (code-first, migrations, seed data)
- **SQL Server** (developed on LocalDB)
- Session-based sign-in with hashed passwords, custom CSS

## How to run

Requirements: [.NET 9 SDK](https://dotnet.microsoft.com/download) and SQL Server or SQL Server Express LocalDB (included with Visual Studio).

1. Clone the repository:
   ```bash
   git clone https://github.com/aycanihan/graduation-automation.git
   cd graduation-automation
   ```
2. Create your local settings file. It is gitignored, so connection strings never end up in the repository:
   ```bash
   cp appsettings.Development.example.json appsettings.Development.json
   ```
   The example points to LocalDB (`Server=(localdb)\MSSQLLocalDB;Database=MezuniyetOtomasyonuDb;Trusted_Connection=True`). Change it if you use another SQL Server.
3. Create the database and load the sample data:
   ```bash
   dotnet tool install --global dotnet-ef   # once
   dotnet ef database update
   ```
4. Run the app:
   ```bash
   dotnet run
   ```
   Then open `https://localhost:7072` (or `http://localhost:5121`).

### Sample data

The seed data is for testing purposes only. To try the student side, sign in with student number `22118011045`. To try the staff side, use "Personel girişi" (staff sign-in) and pick an advisor, a commission member or the head of department from the list.

## Project structure

```
Controllers/   One controller per role: Account, Ogrenci (student), Danisman (advisor),
               Komisyon (commission), Yonetici (head of department), Personel (secretary)
Models/        Entities, enums and business rules (BasvuruKurallari)
ViewModels/    View models for each screen
Views/         Razor views
Data/          DbContext and seed data
Migrations/    EF Core migrations
Helpers/       Phone number normalisation
wwwroot/       CSS, JavaScript and static files
veri_sozlugu.md     Data dictionary (Turkish)
test_senaryosu.md   Test scenarios and results (Turkish)
ornek_sorgular.sql  Sample SQL queries
```
