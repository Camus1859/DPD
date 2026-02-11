using PhillyPropertyManager.API.Models;

namespace PhillyPropertyManager.API.Data;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext context)
    {
        if (context.Properties.Any()) return;

        var properties = new List<Property>
        {
            new() { ParcelId = "001-045-00123", Address = "1500 S 22nd St", ZipCode = "19145", ZoningDistrict = "RSA-5", OwnerName = "Maria Santos", YearBuilt = 1925 },
            new() { ParcelId = "001-045-00456", Address = "1234 Point Breeze Ave", ZipCode = "19145", ZoningDistrict = "CMX-2", OwnerName = "James Wilson", YearBuilt = 1930 },
            new() { ParcelId = "001-045-00789", Address = "2010 Wharton St", ZipCode = "19146", ZoningDistrict = "RSA-5", OwnerName = "Tanya Brooks", YearBuilt = 1920 },
            new() { ParcelId = "002-078-00101", Address = "1601 Frankford Ave", ZipCode = "19125", ZoningDistrict = "CMX-2", OwnerName = "Kevin O'Brien", YearBuilt = 1910 },
            new() { ParcelId = "002-078-00202", Address = "2437 Coral St", ZipCode = "19125", ZoningDistrict = "RSA-5", OwnerName = "Sarah Chen", YearBuilt = 1905 },
            new() { ParcelId = "002-078-00303", Address = "1035 Shackamaxon St", ZipCode = "19125", ZoningDistrict = "RM-1", OwnerName = "Fishtown Properties LLC", YearBuilt = 2018 },
            new() { ParcelId = "003-012-00111", Address = "3100 Kensington Ave", ZipCode = "19134", ZoningDistrict = "ICMX", OwnerName = "David Martinez", YearBuilt = 1940 },
            new() { ParcelId = "003-012-00222", Address = "2847 Emerald St", ZipCode = "19134", ZoningDistrict = "RSA-5", OwnerName = "Linda Nguyen", YearBuilt = 1935 },
            new() { ParcelId = "003-012-00333", Address = "3215 F St", ZipCode = "19134", ZoningDistrict = "RSA-5", OwnerName = "Robert Johnson", YearBuilt = 1928 },
            new() { ParcelId = "004-001-00010", Address = "1500 Walnut St", ZipCode = "19102", ZoningDistrict = "CA-2", OwnerName = "Center City Holdings LLC", YearBuilt = 1965 },
            new() { ParcelId = "004-001-00020", Address = "1234 Chestnut St", ZipCode = "19107", ZoningDistrict = "CA-2", OwnerName = "Broad Street Partners", YearBuilt = 1955 },
            new() { ParcelId = "004-001-00030", Address = "1801 Market St", ZipCode = "19103", ZoningDistrict = "CA-2", OwnerName = "Market Tower Associates", YearBuilt = 1985 },
            new() { ParcelId = "005-099-00001", Address = "4000 Spruce St", ZipCode = "19104", ZoningDistrict = "RM-1", OwnerName = "University Rentals Inc", YearBuilt = 1960 },
            new() { ParcelId = "005-099-00002", Address = "4312 Baltimore Ave", ZipCode = "19104", ZoningDistrict = "CMX-2", OwnerName = "Angela Davis", YearBuilt = 1945 },
            new() { ParcelId = "005-099-00003", Address = "3900 Chestnut St", ZipCode = "19104", ZoningDistrict = "CMX-2", OwnerName = "West Philly Development Corp", YearBuilt = 1950 },
        };

        context.Properties.AddRange(properties);
        context.SaveChanges();

        var permits = new List<Permit>
        {
            new() { PropertyId = properties[0].Id, PermitNumber = "PRM-2025-00001", PermitType = "Building", Description = "Rear addition, 2-story", Status = "Approved", ApplicantName = "Maria Santos", SubmittedDate = new DateTime(2025, 1, 15), EstimatedCost = 85000m },
            new() { PropertyId = properties[0].Id, PermitNumber = "PRM-2025-00002", PermitType = "Electrical", Description = "Rewire for addition", Status = "Approved", ApplicantName = "Spark Electric Co", SubmittedDate = new DateTime(2025, 2, 1), EstimatedCost = 12000m },
            new() { PropertyId = properties[1].Id, PermitNumber = "PRM-2025-00003", PermitType = "Zoning", Description = "Variance for mixed-use conversion", Status = "UnderReview", ApplicantName = "James Wilson", SubmittedDate = new DateTime(2025, 3, 10), EstimatedCost = 5000m },
            new() { PropertyId = properties[1].Id, PermitNumber = "PRM-2025-00004", PermitType = "Building", Description = "Commercial storefront renovation", Status = "Submitted", ApplicantName = "Wilson Contracting", SubmittedDate = new DateTime(2025, 4, 5), EstimatedCost = 120000m },
            new() { PropertyId = properties[2].Id, PermitNumber = "PRM-2025-00005", PermitType = "Plumbing", Description = "Replace main sewer line", Status = "Approved", ApplicantName = "City Plumbing Services", SubmittedDate = new DateTime(2025, 1, 20), EstimatedCost = 8500m },
            new() { PropertyId = properties[3].Id, PermitNumber = "PRM-2025-00006", PermitType = "Building", Description = "New construction, 3-unit residential", Status = "Approved", ApplicantName = "Fishtown Builders LLC", SubmittedDate = new DateTime(2025, 2, 14), EstimatedCost = 450000m },
            new() { PropertyId = properties[3].Id, PermitNumber = "PRM-2025-00007", PermitType = "Electrical", Description = "Full electrical for new construction", Status = "Approved", ApplicantName = "PowerUp Electric", SubmittedDate = new DateTime(2025, 3, 1), EstimatedCost = 35000m },
            new() { PropertyId = properties[3].Id, PermitNumber = "PRM-2025-00008", PermitType = "Plumbing", Description = "Rough-in plumbing for 3 units", Status = "UnderReview", ApplicantName = "Aqua Plumbing", SubmittedDate = new DateTime(2025, 3, 15), EstimatedCost = 28000m },
            new() { PropertyId = properties[4].Id, PermitNumber = "PRM-2025-00009", PermitType = "Building", Description = "Kitchen and bath remodel", Status = "Approved", ApplicantName = "Sarah Chen", SubmittedDate = new DateTime(2025, 1, 5), EstimatedCost = 45000m },
            new() { PropertyId = properties[5].Id, PermitNumber = "PRM-2025-00010", PermitType = "Demolition", Description = "Interior demo for gut rehab", Status = "Denied", ApplicantName = "Fishtown Properties LLC", SubmittedDate = new DateTime(2025, 2, 20), EstimatedCost = 15000m },
            new() { PropertyId = properties[5].Id, PermitNumber = "PRM-2025-00011", PermitType = "Zoning", Description = "Special exception for rooftop deck", Status = "Submitted", ApplicantName = "Fishtown Properties LLC", SubmittedDate = new DateTime(2025, 5, 1), EstimatedCost = 3000m },
            new() { PropertyId = properties[6].Id, PermitNumber = "PRM-2025-00012", PermitType = "Building", Description = "Facade repair and stabilization", Status = "UnderReview", ApplicantName = "Kensington Revival Inc", SubmittedDate = new DateTime(2025, 4, 12), EstimatedCost = 65000m },
            new() { PropertyId = properties[7].Id, PermitNumber = "PRM-2025-00013", PermitType = "Building", Description = "New roof installation", Status = "Approved", ApplicantName = "Top Notch Roofing", SubmittedDate = new DateTime(2025, 3, 8), EstimatedCost = 22000m },
            new() { PropertyId = properties[7].Id, PermitNumber = "PRM-2025-00014", PermitType = "Electrical", Description = "Solar panel installation", Status = "Submitted", ApplicantName = "Green Energy Philly", SubmittedDate = new DateTime(2025, 5, 15), EstimatedCost = 18000m },
            new() { PropertyId = properties[8].Id, PermitNumber = "PRM-2025-00015", PermitType = "Demolition", Description = "Partial demo of rear structure", Status = "Approved", ApplicantName = "Robert Johnson", SubmittedDate = new DateTime(2025, 2, 28), EstimatedCost = 9500m },
            new() { PropertyId = properties[9].Id, PermitNumber = "PRM-2025-00016", PermitType = "Building", Description = "Lobby renovation", Status = "Approved", ApplicantName = "Center City Holdings LLC", SubmittedDate = new DateTime(2025, 1, 10), EstimatedCost = 250000m },
            new() { PropertyId = properties[9].Id, PermitNumber = "PRM-2025-00017", PermitType = "Electrical", Description = "Elevator modernization electrical", Status = "UnderReview", ApplicantName = "Otis Elevator Co", SubmittedDate = new DateTime(2025, 4, 20), EstimatedCost = 175000m },
            new() { PropertyId = properties[10].Id, PermitNumber = "PRM-2025-00018", PermitType = "Building", Description = "ADA compliance upgrades", Status = "Approved", ApplicantName = "Access Builders Inc", SubmittedDate = new DateTime(2025, 2, 5), EstimatedCost = 95000m },
            new() { PropertyId = properties[10].Id, PermitNumber = "PRM-2025-00019", PermitType = "Plumbing", Description = "Fire sprinkler system upgrade", Status = "Submitted", ApplicantName = "FireSafe Plumbing", SubmittedDate = new DateTime(2025, 5, 10), EstimatedCost = 42000m },
            new() { PropertyId = properties[11].Id, PermitNumber = "PRM-2025-00020", PermitType = "Building", Description = "Office floor buildout", Status = "Denied", ApplicantName = "Market Tower Associates", SubmittedDate = new DateTime(2025, 3, 22), EstimatedCost = 380000m },
            new() { PropertyId = properties[11].Id, PermitNumber = "PRM-2025-00021", PermitType = "Zoning", Description = "Use variance for retail on floor 2", Status = "UnderReview", ApplicantName = "Market Tower Associates", SubmittedDate = new DateTime(2025, 4, 30), EstimatedCost = 2500m },
            new() { PropertyId = properties[12].Id, PermitNumber = "PRM-2025-00022", PermitType = "Building", Description = "Window replacement, all units", Status = "Approved", ApplicantName = "University Rentals Inc", SubmittedDate = new DateTime(2025, 1, 25), EstimatedCost = 55000m },
            new() { PropertyId = properties[12].Id, PermitNumber = "PRM-2025-00023", PermitType = "Plumbing", Description = "Boiler replacement", Status = "Approved", ApplicantName = "Comfort Heat & Plumbing", SubmittedDate = new DateTime(2025, 2, 10), EstimatedCost = 18000m },
            new() { PropertyId = properties[13].Id, PermitNumber = "PRM-2025-00024", PermitType = "Building", Description = "Porch reconstruction", Status = "Submitted", ApplicantName = "Angela Davis", SubmittedDate = new DateTime(2025, 5, 5), EstimatedCost = 12000m },
            new() { PropertyId = properties[13].Id, PermitNumber = "PRM-2025-00025", PermitType = "Zoning", Description = "Accessory dwelling unit application", Status = "UnderReview", ApplicantName = "Angela Davis", SubmittedDate = new DateTime(2025, 4, 15), EstimatedCost = 1500m },
            new() { PropertyId = properties[14].Id, PermitNumber = "PRM-2025-00026", PermitType = "Building", Description = "Ground floor commercial buildout", Status = "Approved", ApplicantName = "West Philly Development Corp", SubmittedDate = new DateTime(2025, 1, 30), EstimatedCost = 200000m },
            new() { PropertyId = properties[14].Id, PermitNumber = "PRM-2025-00027", PermitType = "Electrical", Description = "Commercial kitchen electrical", Status = "Approved", ApplicantName = "Volt Electric LLC", SubmittedDate = new DateTime(2025, 2, 15), EstimatedCost = 25000m },
            new() { PropertyId = properties[14].Id, PermitNumber = "PRM-2025-00028", PermitType = "Plumbing", Description = "Grease trap and kitchen plumbing", Status = "UnderReview", ApplicantName = "West Philly Plumbing", SubmittedDate = new DateTime(2025, 3, 5), EstimatedCost = 15000m },
            new() { PropertyId = properties[2].Id, PermitNumber = "PRM-2025-00029", PermitType = "Building", Description = "Basement waterproofing", Status = "Denied", ApplicantName = "Dry Basement Co", SubmittedDate = new DateTime(2025, 4, 1), EstimatedCost = 7500m },
            new() { PropertyId = properties[6].Id, PermitNumber = "PRM-2025-00030", PermitType = "Electrical", Description = "Service upgrade 100A to 200A", Status = "Submitted", ApplicantName = "David Martinez", SubmittedDate = new DateTime(2025, 5, 20), EstimatedCost = 4500m },
        };

        context.Permits.AddRange(permits);
        context.SaveChanges();
    }
}
