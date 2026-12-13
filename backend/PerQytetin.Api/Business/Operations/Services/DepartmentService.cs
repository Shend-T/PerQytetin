using Microsoft.EntityFrameworkCore;
using PerQytetin.Api.Data;
using PerQytetin.Api.Data.Operations;
using PerQytetin.Api.DTOs.Operations;
using PerQytetin.Api.Exceptions;
using PerQytetin.Api.Mappings.Operations;

namespace PerQytetin.Api.Business.Operations.Services;

public class DepartmentService : IDepartmentService
{
    private readonly AppDbContext _context;

    public DepartmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DepartmentResponse>> GetAllAsync(CancellationToken ct)
    {
        var departments = await _context
            .Departments.AsNoTracking()
            .OrderBy(d => d.Municipality)
            .ThenBy(d => d.Name)
            .ToListAsync(ct);

        return departments.Select(d => d.ToDepartmentResponse()).ToList();
    }

    public async Task<DepartmentResponse?> GetByIdAsync(int id, CancellationToken ct)
    {
        var department = await _context
            .Departments.AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        return department?.ToDepartmentResponse();
    }

    public async Task<DepartmentResponse> CreateAsync(
        CreateDepartmentRequest request,
        CancellationToken ct
    )
    {
        if (
            string.IsNullOrWhiteSpace(request.Name)
            || string.IsNullOrWhiteSpace(request.Municipality)
            || string.IsNullOrWhiteSpace(request.ContactEmail)
        )
        {
            throw new BusinessRuleException("Cdo fushe duhet te plotesohet.");
        }

        var name = request.Name.Trim();
        var municipality = request.Municipality.Trim();
        var email = request.ContactEmail.Trim();

        var duplicate = await _context.Departments.AnyAsync(
            d => d.Name == name && d.Municipality == municipality,
            ct
        );

        if (duplicate)
        {
            throw new BusinessRuleException("Ky departament vetem se ekziston.");
        }

        var department = new Department
        {
            Name = name,
            Municipality = municipality,
            ContactEmail = email,
        };

        _context.Departments.Add(department);

        await _context.SaveChangesAsync(ct);

        return department.ToDepartmentResponse();
    }
}
