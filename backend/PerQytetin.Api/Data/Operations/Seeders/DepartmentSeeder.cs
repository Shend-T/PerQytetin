using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data.Operations;

namespace PerQytetin.Api.Data.Operations.Seeders;

public static class DepartmentSeeder
{
    // https://prishtina.rks-gov.net/kontakti
    private static readonly Department[] Departments =
    [
        new()
        {
            Name = "Drejtoria e Administratës",
            Municipality = "Prishtina",
            ContactEmail = "bersant.beka@rks-gov.net",
        },
        new()
        {
            Name = "Drejtoria e Urbanizmit, Ndërtimit dhe Mbrojtjes së Mjedisit",
            Municipality = "Prishtina",
            ContactEmail = "arber.sadiki@rks-gov.net",
        },
        new()
        {
            Name = "Drejtoria e Kadastrit",
            Municipality = "Prishtina",
            ContactEmail = "donat.lushaku@rks-gov.net",
        },
        new()
        {
            Name = "Drejtoria e Shërbimeve Publike",
            Municipality = "Prishtina",
            ContactEmail = "ilirik.musliu@rks-gov.net",
        },
        new()
        {
            Name = "Drejtoria e Inspeksionit",
            Municipality = "Prishtina",
            ContactEmail = "florian.dushi@rks-gov.net",
        },
        new()
        {
            Name = "Drejtoria e Parqeve",
            Municipality = "Prishtina",
            ContactEmail = "donika.cetta@rks-gov.net",
        },
    ];

    public static async Task SeedAsync(AppDbContext context)
    {
        foreach (var department in Departments)
        {
            var exists = await context.Departments.AnyAsync(d =>
                d.Name == department.Name && d.Municipality == department.Municipality
            );

            if (!exists)
                context.Departments.Add(department);
        }

        await context.SaveChangesAsync();
    }
}
