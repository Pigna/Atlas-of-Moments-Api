using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Enums;
using AtlasOfMoments.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AtlasOfMoments.Database.Seeders;

public class DatabaseSeeder
{
    private readonly MomentDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;
    private static readonly Guid SystemUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public DatabaseSeeder(MomentDbContext context, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        // Check if database is empty
        var hasData = await _context.MapComponents.AnyAsync();
        if (hasData)
        {
            _logger.LogInformation("Database already contains data. Skipping seed.");
            return;
        }

        _logger.LogInformation("Seeding database with default Earth map components...");

        // Create system user if doesn't exist
        await EnsureSystemUserAsync();

        // Seed Earth hierarchy
        await SeedEarthHierarchyAsync();

        await _context.SaveChangesAsync();

        _logger.LogInformation("Database seeding completed successfully.");
    }

    private async Task EnsureSystemUserAsync()
    {
        var systemUser = await _context.Users.FindAsync(SystemUserId);
        if (systemUser == null)
        {
            systemUser = new User
            {
                Id = SystemUserId,
                Username = "System",
                Email = "system@atlasofmoments.com",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Users.Add(systemUser);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Created system user.");
        }
    }

    private async Task SeedEarthHierarchyAsync()
    {
        var now = DateTime.UtcNow;

        // World - Earth
        var earth = new MapComponent
        {
            Id = Guid.NewGuid(),
            UserId = SystemUserId,
            Name = "Earth",
            ComponentType = MapComponentType.World,
            NestingLevel = 0,
            PrivacySetting = PrivacySetting.Public,
            CreatedAt = now,
            UpdatedAt = now
        };
        _context.MapComponents.Add(earth);
        await _context.SaveChangesAsync();

        // Continents
        var continents = new List<MapComponent>
        {
            CreateMapComponent("Africa", MapComponentType.Continent, earth.Id, 1, now),
            CreateMapComponent("Antarctica", MapComponentType.Continent, earth.Id, 1, now),
            CreateMapComponent("Asia", MapComponentType.Continent, earth.Id, 1, now),
            CreateMapComponent("Europe", MapComponentType.Continent, earth.Id, 1, now),
            CreateMapComponent("North America", MapComponentType.Continent, earth.Id, 1, now),
            CreateMapComponent("Oceania", MapComponentType.Continent, earth.Id, 1, now),
            CreateMapComponent("South America", MapComponentType.Continent, earth.Id, 1, now)
        };
        _context.MapComponents.AddRange(continents);
        await _context.SaveChangesAsync();

        // Get specific continents for adding countries
        var europe = continents.First(c => c.Name == "Europe");
        var asia = continents.First(c => c.Name == "Asia");
        var northAmerica = continents.First(c => c.Name == "North America");
        var africa = continents.First(c => c.Name == "Africa");
        var southAmerica = continents.First(c => c.Name == "South America");
        var oceania = continents.First(c => c.Name == "Oceania");

        // Countries - Sample from each continent
        var countries = new List<MapComponent>
        {
            // Europe
            CreateMapComponent("Netherlands", MapComponentType.Country, europe.Id, 2, now),
            CreateMapComponent("Belgium", MapComponentType.Country, europe.Id, 2, now),
            CreateMapComponent("Germany", MapComponentType.Country, europe.Id, 2, now),
            CreateMapComponent("France", MapComponentType.Country, europe.Id, 2, now),
            CreateMapComponent("United Kingdom", MapComponentType.Country, europe.Id, 2, now),
            CreateMapComponent("Spain", MapComponentType.Country, europe.Id, 2, now),
            CreateMapComponent("Italy", MapComponentType.Country, europe.Id, 2, now),

            // Asia
            CreateMapComponent("Japan", MapComponentType.Country, asia.Id, 2, now),
            CreateMapComponent("China", MapComponentType.Country, asia.Id, 2, now),
            CreateMapComponent("India", MapComponentType.Country, asia.Id, 2, now),
            CreateMapComponent("South Korea", MapComponentType.Country, asia.Id, 2, now),
            CreateMapComponent("Thailand", MapComponentType.Country, asia.Id, 2, now),

            // North America
            CreateMapComponent("United States", MapComponentType.Country, northAmerica.Id, 2, now),
            CreateMapComponent("Canada", MapComponentType.Country, northAmerica.Id, 2, now),
            CreateMapComponent("Mexico", MapComponentType.Country, northAmerica.Id, 2, now),

            // Africa
            CreateMapComponent("Egypt", MapComponentType.Country, africa.Id, 2, now),
            CreateMapComponent("South Africa", MapComponentType.Country, africa.Id, 2, now),
            CreateMapComponent("Kenya", MapComponentType.Country, africa.Id, 2, now),
            CreateMapComponent("Morocco", MapComponentType.Country, africa.Id, 2, now),

            // South America
            CreateMapComponent("Brazil", MapComponentType.Country, southAmerica.Id, 2, now),
            CreateMapComponent("Argentina", MapComponentType.Country, southAmerica.Id, 2, now),
            CreateMapComponent("Chile", MapComponentType.Country, southAmerica.Id, 2, now),
            CreateMapComponent("Peru", MapComponentType.Country, southAmerica.Id, 2, now),

            // Oceania
            CreateMapComponent("Australia", MapComponentType.Country, oceania.Id, 2, now),
            CreateMapComponent("New Zealand", MapComponentType.Country, oceania.Id, 2, now)
        };
        _context.MapComponents.AddRange(countries);
        await _context.SaveChangesAsync();

        // Get Netherlands for detailed hierarchy
        var netherlands = countries.First(c => c.Name == "Netherlands");

        // Provinces in Netherlands (all 12 provinces)
        var provinces = new List<MapComponent>
        {
            CreateMapComponent("North Holland", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("South Holland", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("Utrecht", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("North Brabant", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("Gelderland", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("Limburg", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("Friesland", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("Groningen", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("Drenthe", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("Overijssel", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("Flevoland", MapComponentType.Province, netherlands.Id, 3, now),
            CreateMapComponent("Zeeland", MapComponentType.Province, netherlands.Id, 3, now)
        };
        _context.MapComponents.AddRange(provinces);
        await _context.SaveChangesAsync();

        // Get provinces for cities
        var northHolland = provinces.First(p => p.Name == "North Holland");
        var southHolland = provinces.First(p => p.Name == "South Holland");
        var utrechtProvince = provinces.First(p => p.Name == "Utrecht");

        // Cities
        var cities = new List<MapComponent>
        {
            CreateMapComponent("Amsterdam", MapComponentType.City, northHolland.Id, 4, now),
            CreateMapComponent("Haarlem", MapComponentType.City, northHolland.Id, 4, now),
            CreateMapComponent("Rotterdam", MapComponentType.City, southHolland.Id, 4, now),
            CreateMapComponent("The Hague", MapComponentType.City, southHolland.Id, 4, now),
            CreateMapComponent("Utrecht", MapComponentType.City, utrechtProvince.Id, 4, now)
        };
        _context.MapComponents.AddRange(cities);
        await _context.SaveChangesAsync();

        // Get Amsterdam for detailed hierarchy
        var amsterdam = cities.First(c => c.Name == "Amsterdam");

        // Neighborhoods in Amsterdam
        var neighborhoods = new List<MapComponent>
        {
            CreateMapComponent("Centrum", MapComponentType.Neighborhood, amsterdam.Id, 5, now),
            CreateMapComponent("De Pijp", MapComponentType.Neighborhood, amsterdam.Id, 5, now),
            CreateMapComponent("Jordaan", MapComponentType.Neighborhood, amsterdam.Id, 5, now),
            CreateMapComponent("Oud-West", MapComponentType.Neighborhood, amsterdam.Id, 5, now),
            CreateMapComponent("De Baarsjes", MapComponentType.Neighborhood, amsterdam.Id, 5, now)
        };
        _context.MapComponents.AddRange(neighborhoods);
        await _context.SaveChangesAsync();

        // Get Centrum for locations
        var centrum = neighborhoods.First(n => n.Name == "Centrum");

        // Locations
        var locations = new List<MapComponent>
        {
            CreateMapComponent("Dam Square", MapComponentType.Location, centrum.Id, 6, now),
            CreateMapComponent("Central Station", MapComponentType.Location, centrum.Id, 6, now),
            CreateMapComponent("Leidseplein", MapComponentType.Location, centrum.Id, 6, now)
        };
        _context.MapComponents.AddRange(locations);
        await _context.SaveChangesAsync();

        // Get Dam Square for building
        var damSquare = locations.First(l => l.Name == "Dam Square");

        // Building
        var building = CreateMapComponent("Royal Palace Amsterdam", MapComponentType.Building, damSquare.Id, 7, now);
        _context.MapComponents.Add(building);
        await _context.SaveChangesAsync();

        // Floors
        var floors = new List<MapComponent>
        {
            CreateMapComponent("Ground Floor", MapComponentType.Floor, building.Id, 8, now),
            CreateMapComponent("First Floor", MapComponentType.Floor, building.Id, 8, now),
            CreateMapComponent("Second Floor", MapComponentType.Floor, building.Id, 8, now)
        };
        _context.MapComponents.AddRange(floors);
        await _context.SaveChangesAsync();

        // Get Ground Floor for room
        var groundFloor = floors.First(f => f.Name == "Ground Floor");

        // Room
        var room = CreateMapComponent("Main Hall", MapComponentType.Room, groundFloor.Id, 9, now);
        _context.MapComponents.Add(room);
        await _context.SaveChangesAsync();

        var totalCount = await _context.MapComponents.CountAsync();
        _logger.LogInformation("Seeded {Count} map components in hierarchical structure.", totalCount);
    }

    private static MapComponent CreateMapComponent(string name, MapComponentType type, Guid parentId, int nestingLevel, DateTime timestamp)
    {
        return new MapComponent
        {
            Id = Guid.NewGuid(),
            UserId = SystemUserId,
            ParentComponentId = parentId,
            Name = name,
            ComponentType = type,
            NestingLevel = nestingLevel,
            PrivacySetting = PrivacySetting.Public,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }
}

