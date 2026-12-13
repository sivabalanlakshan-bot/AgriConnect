using AgriConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Data;

public static class DbSeeder
{
    private const string DemoEmail = "officer@agriconnect.lk";
    private const string DemoPassword = "Demo@123";

    public static void Run(AppDbContext context)
    {
        context.Database.Migrate();

        if (context.Officers.Any(o => o.Email == DemoEmail))
            return;

        var hash = BCrypt.Net.BCrypt.HashPassword(DemoPassword);

        var officers = new List<Officer>
        {
            new() { FullName = "Nuwan Perera", Email = DemoEmail, PasswordHash = hash, Region = "Colombo" },
            new() { FullName = "Dilani Fernando", Email = "dilani.fernando@agriconnect.lk", PasswordHash = hash, Region = "Kandy" },
            new() { FullName = "Kasun Wickramasinghe", Email = "kasun.w@agriconnect.lk", PasswordHash = hash, Region = "Galle" }
        };
        context.Officers.AddRange(officers);
        context.SaveChanges();

        var requests = new (int Id, int Farmer, string Crop, decimal Qty, VerificationStatus Status, int Reviewer, string? Remarks, int DaysAgo)[]
        {
            (101, 1, "Paddy seed (Bg 300)", 500, VerificationStatus.Approved, 0, "Documents verified", 12),
            (102, 2, "Urea fertilizer", 200, VerificationStatus.Approved, 0, "Quantity within permitted limit", 11),
            (103, 3, "TSP fertilizer", 150, VerificationStatus.Pending, 0, null, 2),
            (104, 4, "Maize seed", 80, VerificationStatus.Approved, 0, "Approved after field check", 10),
            (105, 5, "Pesticide spray", 40, VerificationStatus.Rejected, 0, "Requested pesticide is not approved for this crop", 9),
            (106, 1, "MOP fertilizer", 120, VerificationStatus.Pending, 0, null, 1),
            (107, 2, "Carrot seed", 25, VerificationStatus.Approved, 0, "Documents verified", 8),
            (108, 3, "Tea saplings", 1000, VerificationStatus.Approved, 0, "Plantation size confirmed", 7),
            (109, 4, "Urea fertilizer", 300, VerificationStatus.Pending, 0, null, 3),
            (110, 5, "Paddy seed (At 362)", 400, VerificationStatus.Approved, 1, "Documents verified", 6),
            (111, 1, "Chilli seed", 15, VerificationStatus.Approved, 1, "Approved", 5),
            (112, 3, "Urea fertilizer (bulk)", 5000, VerificationStatus.Rejected, 1, "Quantity exceeds the permitted limit for this farm size", 5),
            (113, 2, "Organic compost", 600, VerificationStatus.Pending, 0, null, 1),
            (114, 4, "Potato seed", 350, VerificationStatus.Pending, 0, null, 0),
            (115, 5, "TSP fertilizer", 100, VerificationStatus.Approved, 2, "Approved", 4)
        };

        context.VerificationRequests.AddRange(requests.Select(r =>
        {
            var submitted = DateTime.UtcNow.AddDays(-r.DaysAgo).AddHours(-1);
            var pending = r.Status == VerificationStatus.Pending;
            return new VerificationRequest
            {
                SupplyRequestId = r.Id,
                FarmerId = r.Farmer,
                CropType = r.Crop,
                Quantity = r.Qty,
                Status = r.Status,
                OfficerId = pending ? null : officers[r.Reviewer].Id,
                Remarks = r.Remarks,
                SubmittedAt = submitted,
                ReviewedAt = pending ? null : submitted.AddHours(5)
            };
        }));

        var reports = new (int Officer, int Supplier, string Title, string Findings, bool Ok, int DaysAgo)[]
        {
            (0, 1, "Fertilizer storage inspection", "Storage meets safety standards. Labels and batch records are in order.", true, 10),
            (0, 2, "Seed quality audit", "Germination rate was below the required level in two batches.", false, 8),
            (1, 3, "Pesticide handling check", "Staff are trained, records are complete and storage is safe.", true, 7),
            (0, 1, "Delivery vehicle inspection", "One delivery vehicle is missing a valid transport permit.", false, 4),
            (2, 2, "Annual licence review", "Licence is valid and all documents were submitted on time.", true, 2)
        };
        context.ComplianceReports.AddRange(reports.Select(r => new ComplianceReport
        {
            OfficerId = officers[r.Officer].Id,
            SupplierId = r.Supplier,
            Title = r.Title,
            Findings = r.Findings,
            IsCompliant = r.Ok,
            CreatedAt = DateTime.UtcNow.AddDays(-r.DaysAgo)
        }));

        var advice = new (int Officer, int Farmer, string Message, int DaysAgo)[]
        {
            (0, 1, "Apply urea in two split doses, the first at 14 days and the second at 35 days after sowing.", 9),
            (0, 2, "Keep the carrot beds well drained during the rainy weeks to reduce root rot.", 7),
            (0, 3, "Intercrop tea saplings with shade trees for the first two years.", 6),
            (1, 5, "Drain the paddy field one week before harvest to help the grain dry evenly.", 5),
            (0, 4, "Rotate maize with a legume next season to restore soil nitrogen.", 3),
            (2, 5, "Use only pesticides registered for your crop and follow the label dosage.", 1)
        };
        context.Recommendations.AddRange(advice.Select(a => new Recommendation
        {
            OfficerId = officers[a.Officer].Id,
            FarmerId = a.Farmer,
            Message = a.Message,
            CreatedAt = DateTime.UtcNow.AddDays(-a.DaysAgo)
        }));

        context.SaveChanges();
    }
}
