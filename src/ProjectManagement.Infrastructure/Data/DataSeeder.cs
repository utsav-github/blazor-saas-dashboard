using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Enums;

namespace ProjectManagement.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (context.Users.Any()) return;

        var adminHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
        var userHash = BCrypt.Net.BCrypt.HashPassword("User@123");

        var users = new List<User>
        {
            new() { Name = "Alice Admin",    Email = "alice@demo.com", PasswordHash = adminHash, Role = "Admin" },
            new() { Name = "Bob Developer",  Email = "bob@demo.com",   PasswordHash = userHash,  Role = "User"  },
            new() { Name = "Carol Manager",  Email = "carol@demo.com", PasswordHash = userHash,  Role = "User"  },
            new() { Name = "David Designer", Email = "david@demo.com", PasswordHash = userHash,  Role = "User"  },
        };

        context.Users.AddRange(users);
        await context.SaveChangesAsync();

        var projects = new List<Project>
        {
            new() { Name = "SaaS Platform MVP",       Description = "Build the core SaaS platform with auth and billing.",         Status = ProjectStatus.Active,    OwnerId = users[0].Id, CreatedDate = DateTime.UtcNow.AddDays(-60) },
            new() { Name = "Mobile App Redesign",      Description = "Complete UI/UX overhaul for iOS and Android.",               Status = ProjectStatus.Active,    OwnerId = users[1].Id, CreatedDate = DateTime.UtcNow.AddDays(-45) },
            new() { Name = "API Integration Suite",    Description = "Third-party API integrations for CRM and payment gateways.", Status = ProjectStatus.Completed, OwnerId = users[1].Id, CreatedDate = DateTime.UtcNow.AddDays(-90) },
            new() { Name = "Data Analytics Dashboard", Description = "Real-time analytics dashboard using Chart.js and SignalR.",   Status = ProjectStatus.Active,    OwnerId = users[2].Id, CreatedDate = DateTime.UtcNow.AddDays(-30) },
            new() { Name = "Customer Portal",          Description = "Self-service customer portal with ticket and billing.",       Status = ProjectStatus.OnHold,    OwnerId = users[2].Id, CreatedDate = DateTime.UtcNow.AddDays(-20) },
            new() { Name = "DevOps Pipeline Setup",    Description = "CI/CD pipeline with Docker, GitHub Actions, and Azure.",     Status = ProjectStatus.Completed, OwnerId = users[0].Id, CreatedDate = DateTime.UtcNow.AddDays(-120) },
            new() { Name = "E-Commerce Module",        Description = "Add e-commerce capability to SaaS platform.",               Status = ProjectStatus.Active,    OwnerId = users[3].Id, CreatedDate = DateTime.UtcNow.AddDays(-15) },
            new() { Name = "Security Audit",           Description = "Penetration testing and OWASP compliance review.",           Status = ProjectStatus.Completed, OwnerId = users[0].Id, CreatedDate = DateTime.UtcNow.AddDays(-180) },
            new() { Name = "Multi-Tenant Support",     Description = "Implement multi-tenancy with row-level isolation.",          Status = ProjectStatus.OnHold,    OwnerId = users[1].Id, CreatedDate = DateTime.UtcNow.AddDays(-10) },
            new() { Name = "Notification Service",     Description = "Email and push notification microservice.",                  Status = ProjectStatus.Active,    OwnerId = users[3].Id, CreatedDate = DateTime.UtcNow.AddDays(-5) },
        };

        context.Projects.AddRange(projects);
        await context.SaveChangesAsync();
    }
}
