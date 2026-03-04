using JwtWithIdentity.Datas;
using JwtWithIdentity.Models.DTOS;
using JwtWithIdentity.Models.Entities.Concretes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JwtWithIdentity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoItemController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ToDoItemController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpPost("AddItem")]
        public async Task<IActionResult> AddItem([FromBody] ToDoItemDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized("UserId tapilmadi (token claim). Yeniden login edin.");

            // Qeyd: Daxil edilen tarixi UTC kimi saxlayin (best practice)
            var expireUtc = dto.ExpireDate.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(dto.ExpireDate, DateTimeKind.Utc)
                : dto.ExpireDate.ToUniversalTime();

            if (expireUtc <= DateTime.UtcNow)
                return BadRequest("ExpireDate kecmis tarix ola bilmez.");

            var item = new AddToDoItem
            {
                Title = dto.Title,
                Description = dto.Description,
                ExpireDate = expireUtc,
                UserId = userId,
                IsMailSent = false

            };

            await _context.ToDoItems.AddAsync(item);
            await _context.SaveChangesAsync();

            return Ok(item);

        }


    }
}
