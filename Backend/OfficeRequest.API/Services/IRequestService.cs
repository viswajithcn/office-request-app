using OfficeRequest.API.DTOs;

namespace OfficeRequest.API.Services
{
    public interface IRequestService
    {
        Task<IEnumerable<RequestDto>> GetAllRequestsAsync();
        Task<IEnumerable<RequestDto>> GetUserRequestsAsync(int userId);
        Task<RequestDto?> GetRequestByIdAsync(int id, int? userId = null, string? userRole = null);
        Task<RequestDto?> CreateRequestAsync(CreateRequestDto dto, int userId);
        Task<RequestDto?> UpdateRequestAsync(int id, UpdateRequestDto dto, int userId);
        Task<bool> DeleteRequestAsync(int id, int userId, string userRole);
        Task<RequestDto?> ReviewRequestAsync(int id, ReviewRequestDto dto, int reviewerId);
    }
}
