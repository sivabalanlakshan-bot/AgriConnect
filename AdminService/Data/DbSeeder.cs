using AdminService.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Data;

public static class DbSeeder
{
    private const string DemoEmail = "admin@agriconnect.lk";
    private const string DemoPassword = "Demo@123";

    public static void Run(AdminDbContext context)
    {
        context.Database.Migrate();

        if (context.Admins.Any(a => a.Email == DemoEmail))
            return;

        context.Admins.Add(new Admin
        {
            FullName = "Demo Admin",
            Email = DemoEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(DemoPassword)
        });

        var users = new (int ExternalId, string Name, string Email, UserRole Role, bool Active, int DaysAgo)[]
        {
            (1, "Sunil Jayasinghe", "sunil.jayasinghe@example.lk", UserRole.Farmer, true, 20),
            (2, "Kamala Rathnayake", "kamala.rathnayake@example.lk", UserRole.Farmer, true, 19),
            (3, "Ruwan Silva", "ruwan.silva@example.lk", UserRole.Farmer, true, 18),
            (4, "Nimali Weerasinghe", "nimali.weerasinghe@example.lk", UserRole.Farmer, true, 17),
            (5, "Chaminda Bandara", "chaminda.bandara@example.lk", UserRole.Farmer, false, 16),
            (1, "Lanka Agro Supplies", "info@lankaagro.example.lk", UserRole.Supplier, true, 15),
            (2, "Ceylon Fertilizer Traders", "sales@ceylonfert.example.lk", UserRole.Supplier, true, 14),
            (3, "Green Valley Seeds", "hello@greenvalley.example.lk", UserRole.Supplier, false, 13),
            (1, "Nuwan Perera", "officer@agriconnect.lk", UserRole.Officer, true, 12),
            (2, "Dilani Fernando", "dilani.fernando@agriconnect.lk", UserRole.Officer, true, 12),
            (3, "Kasun Wickramasinghe", "kasun.w@agriconnect.lk", UserRole.Officer, true, 12)
        };
        context.ManagedUsers.AddRange(users.Select(u => new ManagedUser
        {
            ExternalUserId = u.ExternalId,
            FullName = u.Name,
            Email = u.Email,
            Role = u.Role,
            IsActive = u.Active,
            CreatedAt = DateTime.UtcNow.AddDays(-u.DaysAgo),
            UpdatedAt = u.Active ? null : DateTime.UtcNow.AddDays(-2)
        }));

        var transactions = new (int Request, int Farmer, int Supplier, decimal Amount, TransactionStatus Status, int DaysAgo)[]
        {
            (101, 1, 1, 125000, TransactionStatus.Completed, 10),
            (102, 2, 2, 48000, TransactionStatus.Completed, 9),
            (104, 4, 1, 96000, TransactionStatus.Completed, 8),
            (107, 2, 3, 18500, TransactionStatus.Pending, 6),
            (108, 3, 3, 310000, TransactionStatus.Completed, 5),
            (110, 5, 1, 100000, TransactionStatus.Completed, 4),
            (111, 1, 3, 22500, TransactionStatus.Cancelled, 3),
            (115, 5, 2, 37500, TransactionStatus.Pending, 1)
        };
        context.Transactions.AddRange(transactions.Select(t => new TransactionRecord
        {
            SupplyRequestId = t.Request,
            FarmerId = t.Farmer,
            SupplierId = t.Supplier,
            Amount = t.Amount,
            Status = t.Status,
            CreatedAt = DateTime.UtcNow.AddDays(-t.DaysAgo),
            UpdatedAt = t.Status == TransactionStatus.Pending ? null : DateTime.UtcNow.AddDays(-t.DaysAgo).AddHours(3)
        }));

        var activity = new (string Service, string Action, string By, string Details, int DaysAgo, int HoursAgo)[]
        {
            ("FarmerService", "Supply request submitted", "sunil.jayasinghe@example.lk", "Request 101, Paddy seed (Bg 300)", 6, 3),
            ("SupplierService", "Quotation submitted", "info@lankaagro.example.lk", "Request 101, LKR 250 per kg", 6, 1),
            ("OfficerService", "Request approved", "officer@agriconnect.lk", "Request 101", 5, 20),
            ("FarmerService", "Supply request submitted", "kamala.rathnayake@example.lk", "Request 102, Urea fertilizer", 5, 8),
            ("OfficerService", "Request approved", "officer@agriconnect.lk", "Request 102", 5, 2),
            ("SupplierService", "Delivery dispatched", "info@lankaagro.example.lk", "Order for request 101", 4, 10),
            ("OfficerService", "Request rejected", "officer@agriconnect.lk", "Request 105, pesticide not approved", 4, 4),
            ("SupplierService", "Delivery delivered", "info@lankaagro.example.lk", "Order for request 101", 3, 12),
            ("OfficerService", "Compliance report filed", "officer@agriconnect.lk", "Seed quality audit, supplier 2", 3, 6),
            ("FarmerService", "Supply request submitted", "ruwan.silva@example.lk", "Request 112, Urea fertilizer (bulk)", 2, 15),
            ("OfficerService", "Request rejected", "dilani.fernando@agriconnect.lk", "Request 112, quantity over the limit", 2, 9),
            ("AdminService", "User deactivated", DemoEmail, "Green Valley Seeds (Supplier)", 2, 5),
            ("SupplierService", "Quotation submitted", "sales@ceylonfert.example.lk", "Request 115, LKR 375 per kg", 1, 14),
            ("OfficerService", "Recommendation sent", "officer@agriconnect.lk", "Farmer 5, pesticide advice", 1, 7),
            ("FarmerService", "Order confirmed", "chaminda.bandara@example.lk", "Request 115", 0, 6)
        };
        context.ActivityLogs.AddRange(activity.Select(a => new ActivityLog
        {
            ServiceName = a.Service,
            Action = a.Action,
            PerformedBy = a.By,
            Details = a.Details,
            CreatedAt = DateTime.UtcNow.AddDays(-a.DaysAgo).AddHours(-a.HoursAgo)
        }));
        
        foreach (var u in context.ManagedUsers.Local.ToList())
         {
    if (context.ManagedUsers.Any(x => x.Role == u.Role && x.ExternalUserId == u.ExternalUserId))
        context.Entry(u).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
         }

        context.SaveChanges();
    }
}
