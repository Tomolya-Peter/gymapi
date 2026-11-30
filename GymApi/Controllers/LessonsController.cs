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
                Lesson lesson = new Lesson();
                lesson.Id = Guid.NewGuid();
                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;
                lesson.RegTime = DateTime.Now;

                _context.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Az óra rögzítve lett." });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba: " + ex.Message });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (lessons.Count == 0)
                {
                    return StatusCode(404, new { message = "Nincs óra az adatbázisban." });
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés." });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba: " + ex.Message });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen óra." });
                }

                return StatusCode(200, new { message = "Az óra megtalálva." });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba: " + ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(Guid id, UpdateLessonDto dto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen óra." });
                }

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Az óra módosítva lett."  });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba: " + ex.Message });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen óra." });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Az óra törölve lett.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = "Hiba: " + ex.Message });
            }
        }
    }
}