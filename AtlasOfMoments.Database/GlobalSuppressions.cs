using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage("Design", "CA2227:Collection properties should be read only", Justification = "EF Core requires settable collection properties for navigation properties", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Database.Models")]
[assembly: SuppressMessage("Usage", "CA1062:Validate arguments of public methods", Justification = "MigrationBuilder is provided by EF Core and is guaranteed not null", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Database.Migrations")]
[assembly: SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments", Justification = "Migration code is auto-generated and executed once during database migration", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Database.Migrations")]
[assembly: SuppressMessage("Design", "CA1056:URI properties should not be strings", Justification = "URLs are stored as strings in the database for compatibility and simplicity", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Database.Models")]
[assembly: SuppressMessage("Performance", "CA1848:Use LoggerMessage delegates", Justification = "Simple logging calls are acceptable for seed operations that run infrequently", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Database.Seeders")]
[assembly: SuppressMessage("Performance", "CA1873:Evaluation may be expensive", Justification = "Seed operations are infrequent and clarity is prioritized", Scope = "namespaceanddescendants", Target = "~N:AtlasOfMoments.Database.Seeders")]


