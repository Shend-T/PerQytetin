using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Shared;
using PerQytetin.Api.Mappings;

namespace PerQytetin.Api.Business.Shared;

public class UserService
{
    private const int MaxPageSize = 100;

    private readonly UserRepository _userRepository;

    public UserService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<PagedResponse<UserResponse>> GetUsersAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var (items, totalCount) = await _userRepository.GetPageAsync(page, pageSize, cancellationToken);

        var responses = items.Select(i => i.User.ToUserResponse(i.Roles)).ToList();
        return new PagedResponse<UserResponse>(responses, page, pageSize, totalCount);
    }

    public async Task<UserResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var found = await _userRepository.GetByIdAsync(id, cancellationToken);
        return found?.User.ToUserResponse(found.Roles);
    }

    public async Task<UserResponse?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var found = await _userRepository.GetByEmailAsync(email, cancellationToken);
        return found?.User.ToUserResponse(found.Roles);
    }
}