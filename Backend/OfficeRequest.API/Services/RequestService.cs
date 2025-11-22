using Microsoft.EntityFrameworkCore;
using OfficeRequest.API.Data;
using OfficeRequest.API.DTOs;
using OfficeRequest.API.Models;

namespace OfficeRequest.API.Services
{
    public class RequestService : IRequestService
    {
        private readonly ApplicationDbContext _context;

        public RequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RequestDto>> GetAllRequestsAsync()
        {
            var requests = await _context.Requests
                .Include(r => r.User)
                .Include(r => r.Reviewer)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            return requests.Select(MapToRequestDto);
        }

        public async Task<IEnumerable<RequestDto>> GetUserRequestsAsync(int userId)
        {
            var requests = await _context.Requests
                .Include(r => r.User)
                .Include(r => r.Reviewer)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            return requests.Select(MapToRequestDto);
        }

        public async Task<RequestDto?> GetRequestByIdAsync(int id, int? userId = null, string? userRole = null)
        {
            var query = _context.Requests
                .Include(r => r.User)
                .Include(r => r.Reviewer)
                .AsQueryable();

            // If user is not Admin, only show their own requests
            if (userRole != UserRole.Admin && userId.HasValue)
            {
                query = query.Where(r => r.UserId == userId.Value);
            }

            var request = await query.FirstOrDefaultAsync(r => r.Id == id);

            return request != null ? MapToRequestDto(request) : null;
        }

        public async Task<RequestDto?> CreateRequestAsync(CreateRequestDto dto, int userId)
        {
            var request = new Request
            {
                UserId = userId,
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                Quantity = dto.Quantity,
                Status = RequestStatus.Pending,
                RequestedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Requests.Add(request);
            await _context.SaveChangesAsync();

            // Load navigation properties
            await _context.Entry(request).Reference(r => r.User).LoadAsync();

            return MapToRequestDto(request);
        }

        public async Task<RequestDto?> UpdateRequestAsync(int id, UpdateRequestDto dto, int userId)
        {
            var request = await _context.Requests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

            if (request == null)
            {
                return null;
            }

            // Only allow updates if request is still pending
            if (request.Status != RequestStatus.Pending)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(dto.Title))
                request.Title = dto.Title;

            if (dto.Description != null)
                request.Description = dto.Description;

            if (!string.IsNullOrEmpty(dto.Category))
                request.Category = dto.Category;

            if (dto.Quantity.HasValue)
                request.Quantity = dto.Quantity.Value;

            request.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToRequestDto(request);
        }

        public async Task<bool> DeleteRequestAsync(int id, int userId, string userRole)
        {
            var request = await _context.Requests.FindAsync(id);

            if (request == null)
            {
                return false;
            }

            // Users can only delete their own pending requests
            // Admins can delete any request
            if (userRole != UserRole.Admin && (request.UserId != userId || request.Status != RequestStatus.Pending))
            {
                return false;
            }

            _context.Requests.Remove(request);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<RequestDto?> ReviewRequestAsync(int id, ReviewRequestDto dto, int reviewerId)
        {
            var request = await _context.Requests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return null;
            }

            // Only allow review if request is pending
            if (request.Status != RequestStatus.Pending)
            {
                return null;
            }

            // Validate status
            if (dto.Status != RequestStatus.Approved && dto.Status != RequestStatus.Rejected)
            {
                return null;
            }

            request.Status = dto.Status;
            request.ReviewedBy = reviewerId;
            request.ReviewedAt = DateTime.UtcNow;
            request.ReviewComments = dto.ReviewComments;
            request.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Load reviewer information
            await _context.Entry(request).Reference(r => r.Reviewer).LoadAsync();

            return MapToRequestDto(request);
        }

        private RequestDto MapToRequestDto(Request request)
        {
            return new RequestDto
            {
                Id = request.Id,
                UserId = request.UserId,
                UserName = request.User?.Username ?? string.Empty,
                UserFullName = request.User?.FullName ?? string.Empty,
                Title = request.Title,
                Description = request.Description,
                Category = request.Category,
                Quantity = request.Quantity,
                Status = request.Status,
                RequestedAt = request.RequestedAt,
                ReviewedAt = request.ReviewedAt,
                ReviewedBy = request.ReviewedBy,
                ReviewerName = request.Reviewer?.FullName,
                ReviewComments = request.ReviewComments,
                UpdatedAt = request.UpdatedAt
            };
        }
    }
}
