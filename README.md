# MyPortfolio — Personal Portfolio & Live Admin CMS

Full-stack personal portfolio built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, and **SQL Server**, featuring a built-in **Admin Studio (`/Admin`)** for managing all portfolio sections live without rehosting.

## Features

- **Dynamic Hero & Profile**: Configurable bio, headline, status badge, social/contact links, profile photo upload, and live Resume PDF download (`Nimshan_Resume.pdf`).
- **Work & Industry Experience**: Dedicated Experience showcase (`#experience`) with role, company, employment type, dates, description, and tech stack tags.
- **Technical Arsenal (`#skills`)**: Categorized skills matrix.
- **Featured Projects (`#projects`)**: Project cards with detailed case-study views, tech tags, GitHub links, and live demo links.
- **Certificates & Courses**: Verified credentials and completed coursework sections.
- **Contact Form & Email Alerts**: Saves messages to SQL Server and dispatches SMTP notifications via MailKit.
- **Admin Studio (`/Admin`)**: Cookie-authenticated dashboard (`PBKDF2-SHA256` hashed password) to add, edit, and delete Experience, Projects, Certificates, Courses, Skills, Profile/Photo/CV, review Contact Messages, and change the Admin password.

## Setup & Configuration

1. Copy `MyPortfolio/appsettings.Example.json` to `MyPortfolio/appsettings.json` and fill in your SQL Server connection string, SMTP email settings, and initial Admin credentials.
2. Restore and run:
   ```bash
   cd MyPortfolio
   dotnet restore
   dotnet run
   ```
3. On first startup, `DbInitializer` automatically creates missing tables/columns and seeds initial portfolio data.
4. Visit `/Admin` to sign in and manage your portfolio content live (change the default admin password immediately under the **Password** tab).
