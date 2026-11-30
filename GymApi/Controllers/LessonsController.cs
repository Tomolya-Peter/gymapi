using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson(NewLessonDto dto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.Now
                };
                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();
                return StatusCode(201, new { message = "Az óra sikeresen rögzítve.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();
                if (lessons.Count == 0)
                    return NotFound(new { message = "Nincs rögzített óra.", result = (object?)null });
                return Ok(new { message = "Az órák lekérdezve.", result = lessons });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson == null)
                    return NotFound(new { message = "Nincs ilyen óra.", result = (object?)null });
                return Ok(new { message = "Az óra megtalálva.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(Guid id, UpdateLessonDto dto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson == null)
                    return NotFound(new { message = "Nincs ilyen óra.", result = (object?)null });

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;
                await _context.SaveChangesAsync();
                return Ok(new { message = "Az óra módosítva.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson == null)
                    return NotFound(new { message = "Nincs ilyen óra.", result = (object?)null });

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Az óra törölve.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Hiba történt: " + ex.Message, result = (object?)null });
            }
        }
    }
}
