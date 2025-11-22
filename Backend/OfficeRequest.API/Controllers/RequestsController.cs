using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeRequest.API.DTOs;
using OfficeRequest.API.Models;
using OfficeRequest.API.Services;
using System.Security.Claims;

namespace OfficeRequest.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RequestsController : ControllerBase
    {
        private readonly IRequestService _requestService;

        public RequestsController(IRequestService requestService)
        {
            _requestService = requestService;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        private string GetUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        // GET: api/requests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RequestDto>>> GetRequests()
        {
            var userId = GetUserId();
            var userRole = GetUserRole();

            IEnumerable<RequestDto> requests;

            if (userRole == UserRole.Admin)
            {
                // Admins see all requests
                requests = await _requestService.GetAllRequestsAsync();
            }
            else
            {
                // Users see only their own requests
                requests = await _requestService.GetUserRequestsAsync(userId);
            }

            return Ok(requests);
        }

        // GET: api/requests/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RequestDto>> GetRequest(int id)
        {
            var userId = GetUserId();
            var userRole = GetUserRole();

            var request = await _requestService.GetRequestByIdAsync(id, userId, userRole);

            if (request == null)
            {
                return NotFound();
            }

            return Ok(request);
        }

        // POST: api/requests
        [HttpPost]
        public async Task<ActionResult<RequestDto>> CreateRequest([FromBody] CreateRequestDto dto)
        {
            var userId = GetUserId();

            if (userId == 0)
            {
                return Unauthorized();
            }

            var request = await _requestService.CreateRequestAsync(dto, userId);

            if (request == null)
            {
                return BadRequest(new { message = "Failed to create request" });
            }

            return CreatedAtAction(nameof(GetRequest), new { id = request.Id }, request);
        }

        // PUT: api/requests/5
        [HttpPut("{id}")]
        public async Task<ActionResult<RequestDto>> UpdateRequest(int id, [FromBody] UpdateRequestDto dto)
        {
            var userId = GetUserId();

            var request = await _requestService.UpdateRequestAsync(id, dto, userId);

            if (request == null)
            {
                return NotFound(new { message = "Request not found or cannot be updated" });
            }

            return Ok(request);
        }

        // DELETE: api/requests/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var userId = GetUserId();
            var userRole = GetUserRole();

            var result = await _requestService.DeleteRequestAsync(id, userId, userRole);

            if (!result)
            {
                return NotFound(new { message = "Request not found or cannot be deleted" });
            }

            return NoContent();
        }

        // POST: api/requests/5/review
        [HttpPost("{id}/review")]
        [Authorize(Roles = UserRole.Admin)]
        public async Task<ActionResult<RequestDto>> ReviewRequest(int id, [FromBody] ReviewRequestDto dto)
        {
            var userId = GetUserId();

            var request = await _requestService.ReviewRequestAsync(id, dto, userId);

            if (request == null)
            {
                return NotFound(new { message = "Request not found or cannot be reviewed" });
            }

            return Ok(request);
        }
    }
}
