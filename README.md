# MyPortfolio — Personal Portfolio & Live Admin CMS

A full-stack developer portfolio built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, and **SQL Server**, featuring a built-in **Admin Studio (`/Admin`)** that lets you add, edit, and delete every section of your portfolio live without rehosting.

---

## Key Features

### Public Portfolio
- **Two-Column Hero & Snapshot Card**: Displays your profile portrait (or monogram fallback), availability/role badge, headline, bio, social & contact links (Email, WhatsApp, GitHub, LinkedIn, Location), live project/certificate/course counters, and a **Download CV** button.
- **Consistent Resume Naming (`/Home/Resume`)**: Viewing or downloading the resume always serves the latest uploaded PDF under the filename `Nimshan_Resume.pdf`.
- **Work & Industry Experience (`#experience`)**: Dedicated experience cards displaying employment type, tenure, role title, company, location, responsibilities, and tech stack pills.
- **Technical Arsenal (`#skills`)**: Categorized technology and skill matrix.
- **Featured Work & Case Studies (`/Projects`, `/Projects/Details/{id}`)**: Highlighted projects with tech tags, full architectural descriptions, GitHub repository links, and live demo links.
- **Certificates & Courses (`#certifications`, `/Courses`)**: Verifiable credentials and professional coursework sections.
- **Contact Form (`/Contact`)**: Validates and persists inquiries to SQL Server (`ContactMessages`) and dispatches email notifications via **MailKit** SMTP.

### Built-In Admin Studio (`/Admin`)
- **Cookie Authentication & PBKDF2 Security**: Protected by ASP.NET Core Cookie Authentication (`HttpOnly` cookies, Anti-Forgery tokens) and salted `PBKDF2-SHA256` password hashing (`100,000` iterations).
- **Live Content Management (Zero Rehosting)**:
  - **Profile & Photo**: Update hero badge, name, headline, bio, contact links, upload a profile photo (`.jpg`, `.jpeg`, `.png`, `.webp`), or upload a new CV (`.pdf`).
  - **Experience**: Create, edit, reorder, and delete work/internship roles (including "Currently working here" toggle).
  - **Projects, Certificates, Courses & Skills**: Full CRUD management with display ordering.
  - **Messages & Password**: Review/delete contact form submissions and update the admin password directly from the dashboard.
- **Non-Destructive Schema Initialization**: On startup, `DbInitializer` safely ensures required tables/columns exist and seeds initial portfolio data without wiping existing records.

---

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Framework** | ASP.NET Core MVC (`.NET 10`) |
| **Database & ORM** | SQL Server, Entity Framework Core (`10.0.11`) |
| **Authentication** | ASP.NET Core Cookie Auth + `PBKDF2-SHA256` |
| **Email** | MailKit (`4.17.0`) |
| **Frontend** | Razor Views, Bootstrap `5.3.3`, Bootstrap Icons `1.11.3` |

---

## Project Structure

```text
MyPortfolio/
├── Controllers/
│   ├── AdminController.cs        # Auth + CRUD endpoints for Admin Studio
│   ├── ContactController.cs      # Contact form submission & MailKit dispatch
│   ├── CoursesController.cs      # Courses catalog view
│   ├── HomeController.cs         # Home page + /Home/Resume handler
│   └── ProjectsController.cs     # Projects listing & case study details
├── Data/
│   ├── ApplicationDbContext.cs   # EF Core DbSets
│   └── DbInitializer.cs          # Idempotent schema check & initial seed
├── Migrations/                   # EF Core code-first migrations
├── Models/
│   ├── Entities/                 # Project, Experience, Skill, Certificate, Course, SiteProfile, AdminUser, ContactMessage
│   └── ViewModels/               # Home, Contact, and Admin view models
├── Services/
│   ├── EmailService.cs           # SMTP email sender
│   ├── PasswordSecurity.cs       # PBKDF2-SHA256 password hashing/verification
│   ├── PortfolioAdminService.cs  # Admin CRUD & file upload handling
│   └── ProjectService.cs         # Public portfolio data queries
├── Views/                        # Razor views (Home, Projects, Courses, Contact, Admin, Shared)
├── wwwroot/                      # Static assets (CSS, JS, CV PDF, uploaded images)
├── appsettings.Example.json      # Safe configuration template
└── Program.cs                    # Service registration & middleware pipeline
```

---

## Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com/NimshanDilunika/MyPortfolio.git
cd MyPortfolio
```

### 2. Configure App Settings
Copy the example configuration file and add your own SQL Server, SMTP, and initial Admin credentials:
```bash
cp MyPortfolio/appsettings.Example.json MyPortfolio/appsettings.json
```

Edit `MyPortfolio/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SQL_SERVER; Database=YOUR_DATABASE; User Id=YOUR_DB_USER; Password=YOUR_DB_PASSWORD; Encrypt=False; MultipleActiveResultSets=True;"
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": 587,
    "SenderEmail": "your-email@gmail.com",
    "SenderPassword": "YOUR_GMAIL_APP_PASSWORD",
    "ReceiverEmail": "your-email@gmail.com"
  },
  "AdminSettings": {
    "Username": "admin",
    "Password": "CHANGE_THIS_ADMIN_PASSWORD"
  },
  "AllowedHosts": "*"
}
```
> **Note:** `appsettings.json` and `appsettings.Development.json` are excluded via `.gitignore` so credentials are never committed to GitHub.

### 3. Run Locally
```bash
cd MyPortfolio
dotnet restore
dotnet run
```
On first launch, `DbInitializer` initializes the database schema and seeds initial data automatically.

### 4. Access the Admin Studio
1. Navigate to `/Admin` (or click the **Admin** link in the footer).
2. Sign in using the credentials configured under `AdminSettings`.
3. Open the **Password** tab to set a new password, then manage your profile, photo, CV, experience, projects, certificates, courses, and skills live.

---

## Deployment Notes (IIS / MonsterASP.NET)
1. Publish the project in **Release** mode:
   ```bash
   dotnet publish MyPortfolio/MyPortfolio.csproj -c Release -o ./publish
   ```
2. Ensure your production `appsettings.json` is included in the deployment package (and exclude any local `appsettings.Development.json`).
3. Upload to `/wwwroot` on your host and restart the application pool. Once deployed, all portfolio updates can be made directly through `/Admin`.

---

## License
This project is maintained for personal portfolio use by **Nimshan Tharamasinghe**.
