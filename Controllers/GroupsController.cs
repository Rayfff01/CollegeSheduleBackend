using CollegeSchedule.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeSchedule.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GroupsController : ControllerBase
    {
        private readonly AppDbContext _context; // Твой контекст базы данных

        public GroupsController(AppDbContext context)
        {
            _context = context;
        }

        // Тот самый эндпоинт GET /api/groups
        [HttpGet]
        public async Task<IActionResult> GetGroups()
        {
            // Извлекаем ID и Название группы из таблицы student_group
            var groups = await _context.StudentGroups
                .Select(g => new { g.GroupId, g.GroupName })
                .OrderBy(g => g.GroupName)
                .ToListAsync();

            return Ok(groups);
        }
    }
}
