using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MyPortfolio.Models.Entities;
using MyPortfolio.Services;

namespace MyPortfolio.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context, IConfiguration configuration)
        {
            await context.Database.EnsureCreatedAsync();
            await EnsureNewTablesExistAsync(context);

            // 1. Seed Projects
            if (!await context.Projects.AnyAsync())
            {
                await context.Projects.AddRangeAsync(
                    new Project
                    {
                        Title = "Diabetic Retinopathy Classification Using Lightweight Attention Based Models",
                        ShortSummary = "Multi-class retinal fundus image classification using PyTorch, custom attention layers, and GAN augmentation.",
                        FullDescription = "Engineered an integrated deep learning architecture with dual-attention mechanisms to combat class imbalances in medical diagnostic datasets.",
                        TechStack = "Python, PyTorch, Torchvision, OpenCV, Scikit-learn",
                        GitHubUrl = "https://github.com",
                        IsFeatured = true,
                        DisplayOrder = 1
                    },
                    new Project
                    {
                        Title = "Confectionery Wholesale ERP System",
                        ShortSummary = "ASP.NET Core ERP web system for confectionery distribution, dynamic billing, real-time financials, and automated print reporting.",
                        FullDescription = "Full-stack enterprise ERP platform built with ASP.NET Core MVC, EF Core, and SQL Server for wholesale confectionery distribution. Features real-time dynamic invoicing with inline price overrides and trade discounting, atomic database transactions for inventory deduction and multi-stage payment logging, customer/supplier ledger management, and dedicated @media print CSS layouts for standardized A4 corporate invoices and statements in Sri Lankan Rupees (LKR).",
                        TechStack = "ASP.NET Core, C#, Entity Framework Core, SQL Server, Razor Pages, Bootstrap",
                        GitHubUrl = "https://github.com/NimshanDilunika/ShanDistribution",
                        IsFeatured = true,
                        DisplayOrder = 2
                    },
                    new Project
                    {
                        Title = "Mobile Price Prediction System",
                        ShortSummary = "Python Flask web platform integrating trained Random Forest models for real-time price estimation.",
                        FullDescription = "End-to-end data science pipeline covering preprocessing, feature selection, serialized model deployment, and a dynamic frontend UI.",
                        TechStack = "Python, Flask, Machine Learning (Pickle), HTML, CSS, JavaScript",
                        GitHubUrl = "https://github.com/NimshanDilunika/Mobile-Price_2025",
                        IsFeatured = true,
                        DisplayOrder = 3
                    },
                    new Project
                    {
                        Title = "Job Management System - Generator Service Center",
                        ShortSummary = "Database-driven Job Management System streamlining generator maintenance operations and transaction records.",
                        FullDescription = "Full-stack enterprise solution with normalized MySQL relational architecture, administrative job dispatching, technician reporting, and integrated billing workflows.",
                        TechStack = "React, Laravel, MySQL, PHP, JavaScript, CSS",
                        GitHubUrl = "https://github.com/NimshanDilunika/Group-Phoenix-MES-System",
                        IsFeatured = true,
                        DisplayOrder = 4
                    },
                    new Project
                    {
                        Title = "AssetCore – Enterprise Asset & Custody Management System",
                        ShortSummary = "Enterprise ASP.NET Core MVC platform for serialized hardware inventory, custody allocation, and repair lifecycle governance.",
                        FullDescription = "An enterprise hardware governance system engineered with an N-Tier MVC architecture on .NET 10. Features an atomic custody engine (EmployeeAsset) that links company personnel to hardware via paired '[Serial Number] - [Asset Name]' selectors, automatically managing inventory states between Available and Assigned. Incorporates a complete maintenance ticketing lifecycle tracking repair stages (Scheduled, InProgress, Completed, Cancelled), vendor assignments, and cost accounting. Secured with a custom claim-based cookie authentication layer supporting four RBAC personas (Admin, ITTechnician, OfficeUser, Auditor) alongside brute-force lockout safeguards, confirmed deletion workflows, and instant client-side DOM search filtering.",
                        TechStack = "C# 12, ASP.NET Core MVC (.NET 10), Entity Framework Core (Code-First), SQL Server, Bootstrap 5.3, JavaScript (ES6)",
                        GitHubUrl = "https://github.com/NimshanDilunika/AssetCoreManagementSystem.git",
                        IsFeatured = true,
                        DisplayOrder = 5
                    }
                );
                await context.SaveChangesAsync();
            }

            // 2. Seed Skills
            if (!await context.Skills.AnyAsync())
            {
                await context.Skills.AddRangeAsync(
                    new Skill { Category = "Programming Languages", Name = "Python" },
                    new Skill { Category = "Programming Languages", Name = "Java" },
                    new Skill { Category = "Programming Languages", Name = "C++" },
                    new Skill { Category = "Programming Languages", Name = "C#" },
                    new Skill { Category = "Programming Languages", Name = "HTML" },
                    new Skill { Category = "Programming Languages", Name = "JavaScript" },
                    new Skill { Category = "Programming Languages", Name = "CSS" },
                    new Skill { Category = "Software Engineering", Name = "ASP.NET Core" },
                    new Skill { Category = "Software Engineering", Name = "React" },
                    new Skill { Category = "Software Engineering", Name = "Laravel" },
                    new Skill { Category = "Software Engineering", Name = "Node.js" },
                    new Skill { Category = "Database Management", Name = "MySQL" },
                    new Skill { Category = "Database Management", Name = "MongoDB" },
                    new Skill { Category = "Database Management", Name = "MSSQL" },
                    new Skill { Category = "Database Management", Name = "Microsoft SSMS" },
                    new Skill { Category = "Data Analysis", Name = "Power BI" },
                    new Skill { Category = "Data Science & Analysis", Name = "PyTorch" },
                    new Skill { Category = "Data Analysis", Name = "TensorFlow" },
                    new Skill { Category = "Data Science & Analysis", Name = "Scikit-learn" },
                    new Skill { Category = "Data Science & Analysis", Name = "Pandas" },
                    new Skill { Category = "Data Science & Analysis", Name = "NumPy" },
                    new Skill { Category = "Data Science & Analysis", Name = "Keras" },
                    new Skill { Category = "Data Science & Analysis", Name = "Matplotlib" },
                   new Skill { Category = "Data Science & Analysis", Name = "Kaggle Notebooks" },
                   new Skill { Category = "Data Science & Analysis", Name = "Google Colab" },

                  
                    new Skill { Category = "Systems & Administration", Name = "Linux Administration" },
                    new Skill { Category = "Systems & Administration", Name = "Visual Studio Code" },
                    new Skill { Category = "Systems & Administration", Name = "Microsoft Visual Studio" },
                    new Skill { Category = "Systems & Administration", Name = "MATLAB" },
                    new Skill { Category = "Systems & Administration", Name = "GitHub" },
                    new Skill { Category = "Systems & Administration", Name = "Postman" },
                    new Skill { Category = "Systems & Administration", Name = "Docker" }

                );
                await context.SaveChangesAsync();
            }

            // 3. Seed Certificates
            if (!await context.Certificates.AnyAsync())
            {
                await context.Certificates.AddRangeAsync(
                    new Certificate
                    {
                        Title = "YarlInsight Summer School",
                        IssuingOrganization = "IEEE Student Branch, University of Jaffna",
                        IssueDate = new DateTime(2024, 7, 1),
                        Category = "Academic & Research",
                        CredentialUrl = "https://example.com",
                        DisplayOrder = 1
                    },
                    new Certificate
                    {
                        Title = "exploreCSR Research Fellow",
                        IssuingOrganization = "Google Research & University Collaboration",
                        IssueDate = new DateTime(2026, 3, 1),
                        Category = "Computing Research",
                        CredentialUrl = "https://example.com",
                        DisplayOrder = 2
                    },
                    new Certificate
                    {
                        Title = "UoJCoders Algorithm Finalist",
                        IssuingOrganization = "Department of Computer Science",
                        IssueDate = new DateTime(2026, 3, 15),
                        Category = "Competitive Programming",
                        CredentialUrl = "https://example.com",
                        DisplayOrder = 3
                    }
                );
                await context.SaveChangesAsync();
            }

            // 4. Seed Courses
            if (!await context.Courses.AnyAsync())
            {
                await context.Courses.AddRangeAsync(
                    new Course
                    {
                        Title = "Python for Beginners",
                        PlatformOrInstitution = "CSE, University of Moratuwa",
                        FocusArea = "Basic Python Knowledge",
                        CompletionDate = new DateTime(2024, 1, 1), // Changed (2024, 0, 0) -> (2024, 1, 1)
                        CertificateUrl = "https://open.uom.lk/lms/mod/customcert/verify_certificate.php",
                        DisplayOrder = 1
                    },
                    new Course
                    {
                        Title = "AI/ML Engineer – Stage 1",
                        PlatformOrInstitution = "CODE, Faculty of Computing, SLIIT.",
                        FocusArea = "Machine Learning",
                        CompletionDate = new DateTime(2025, 1, 5),
                        CertificateUrl = "https://code.sliit.org/certificates/yltxhicz3h",
                        DisplayOrder = 2
                    },
                    new Course
                    {
                        Title = "Linux Server Administration & Security Hardening",
                        PlatformOrInstitution = "Red Hat / Linux Foundation Academy",
                        FocusArea = "System Administration",
                        CompletionDate = new DateTime(2026, 1, 10),
                        CertificateUrl = "https://example.com",
                        DisplayOrder = 3
                    }
                );
                await context.SaveChangesAsync();
            }

            // 5. Seed Experiences
            if (!await context.Experiences.AnyAsync())
            {
                await context.Experiences.AddRangeAsync(
                    new Experience
                    {
                        RoleTitle = "Full-Stack Developer Intern",
                        CompanyOrOrganization = "Star Garments Group",
                        EmploymentType = "Internship",
                        Location = "Sri Lanka",
                        StartDate = new DateTime(2026, 1, 1),
                        EndDate = null,
                        IsCurrent = true,
                        Description = "Contributing to enterprise internal web systems and full-stack software engineering workflows across ASP.NET Core, SQL Server, and modern frontend technologies.",
                        TechStack = "ASP.NET Core, C#, SQL Server, Entity Framework Core, JavaScript",
                        DisplayOrder = 1
                    }
                );
                await context.SaveChangesAsync();
            }

            // 6. Seed Site Profile (Hero & Contact Metadata)
            if (!await context.SiteProfiles.AnyAsync())
            {
                await context.SiteProfiles.AddAsync(new SiteProfile
                {
                    BadgeText = "Software & ML Engineer • Undergraduate at University of Jaffna",
                    FullName = "Nimshan Tharamasinghe",
                    Headline = "Building Intelligent Systems, Enterprise Applications & Data-Driven Solutions",
                    Bio = "Final-year Computer Science honours student and Full-Stack Developer Intern at Star Garments Group. Experienced in AI/ML, Deep Learning research, quantitative data analysis, and architecting modern web solutions across ASP.NET Core, React, and Laravel.",
                    Email = "nimshandilunika@gmail.com",
                    Phone = "+94 77 585 6145",
                    GitHubUrl = "https://github.com/NimshanDilunika",
                    LinkedInUrl = "https://linkedin.com/in/nimshan-tharamasinghe-790643298",
                    Location = "Veyangoda, Sri Lanka",
                    CvFilePath = "/files/Nimshan_Tharamasinghe_CV.pdf"
                });
                await context.SaveChangesAsync();
            }

            // 7. Seed Default Admin Account
            if (!await context.AdminUsers.AnyAsync())
            {
                var defaultUsername = configuration["AdminSettings:Username"];
                var defaultPassword = configuration["AdminSettings:Password"];
                if (string.IsNullOrWhiteSpace(defaultUsername)) defaultUsername = "admin";
                if (string.IsNullOrWhiteSpace(defaultPassword)) defaultPassword = "Admin@12345";

                await context.AdminUsers.AddAsync(new AdminUser
                {
                    Username = defaultUsername.Trim(),
                    PasswordHash = PasswordSecurity.HashPassword(defaultPassword),
                    UpdatedAt = DateTime.UtcNow
                });
                await context.SaveChangesAsync();
            }
        }

        private static async Task EnsureNewTablesExistAsync(ApplicationDbContext context)
        {
            const string sql = @"
IF OBJECT_ID(N'[dbo].[Experiences]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Experiences] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [RoleTitle] nvarchar(150) NOT NULL,
        [CompanyOrOrganization] nvarchar(150) NOT NULL,
        [EmploymentType] nvarchar(60) NOT NULL,
        [Location] nvarchar(120) NULL,
        [StartDate] datetime2 NOT NULL,
        [EndDate] datetime2 NULL,
        [IsCurrent] bit NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [TechStack] nvarchar(400) NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_Experiences] PRIMARY KEY ([Id])
    );
END;

IF OBJECT_ID(N'[dbo].[SiteProfiles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SiteProfiles] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [BadgeText] nvarchar(200) NOT NULL,
        [FullName] nvarchar(120) NOT NULL,
        [Headline] nvarchar(250) NOT NULL,
        [Bio] nvarchar(max) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [Phone] nvarchar(50) NULL,
        [GitHubUrl] nvarchar(250) NULL,
        [LinkedInUrl] nvarchar(250) NULL,
        [Location] nvarchar(120) NULL,
        [CvFilePath] nvarchar(300) NOT NULL,
        [ProfileImagePath] nvarchar(300) NULL,
        CONSTRAINT [PK_SiteProfiles] PRIMARY KEY ([Id])
    );
END;

IF COL_LENGTH(N'[dbo].[SiteProfiles]', N'ProfileImagePath') IS NULL
BEGIN
    ALTER TABLE [dbo].[SiteProfiles] ADD [ProfileImagePath] nvarchar(300) NULL;
END;

IF OBJECT_ID(N'[dbo].[AdminUsers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AdminUsers] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Username] nvarchar(80) NOT NULL,
        [PasswordHash] nvarchar(300) NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_AdminUsers] PRIMARY KEY ([Id])
    );
END;";
            await context.Database.ExecuteSqlRawAsync(sql);
        }
    }
}