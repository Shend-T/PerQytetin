using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.Data.Reporting;
using PerQytetin.Api.Data.Shared;

namespace PerQytetin.Api.Data.Operations.Seeders;

public static class DemoCategorySeeder
{
    // E gjeneruar me AI perkohsisht
    private static readonly Category[] Categories =
    [
        new()
        {
            Name = "Infrastructure",
            Description = "Roads, sidewalks, potholes and other public infrastructure.",
        },
        new()
        {
            Name = "Public Lighting",
            Description = "Damaged or non-functional street lights and public lighting.",
        },
        new()
        {
            Name = "Waste Management",
            Description = "Illegal dumping, overflowing bins and waste collection issues.",
        },
        new()
        {
            Name = "Parks and Green Spaces",
            Description = "Damaged parks, public gardens, trees and green spaces.",
        },
        new()
        {
            Name = "Water and Sewage",
            Description = "Water leaks, drainage problems and sewage-related issues.",
        },
        new()
        {
            Name = "Public Safety",
            Description = "Damaged public property and other issues affecting public safety.",
        },
    ];

    public static async Task SeedAsync(AppDbContext context)
    {
        foreach (var category in Categories)
        {
            var exists = await context.Categories.AnyAsync(c => c.Name == category.Name);

            if (!exists)
                context.Categories.Add(category);
        }

        await context.SaveChangesAsync();
    }
}
