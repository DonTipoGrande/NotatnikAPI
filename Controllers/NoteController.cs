using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesAPI.Data;
using NotesAPI.DTOs;
using NotesAPI.Models;

namespace NotesAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("notes")]
    public class NoteController : ControllerBase
    {
        private readonly AppDBContext _context;

        public NoteController(AppDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NoteDto>>> GetNotes()
        {
            var userId = GetUserId();

            var notes = await _context.Notes
                .Where(n => n.UserId == userId)
                .Select(n => new NoteDto
                {
                    Id = n.Id,
                    Content = n.Content
                })
                .ToListAsync();

            return Ok(notes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NoteDto>> GetNote(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null)
            {
                return NotFound();
            }

            if (note.UserId != GetUserId())
            {
                return Forbid();
            }

            return Ok(new NoteDto
            {
                Id = note.Id,
                Content = note.Content
            });
        }

        [HttpPost]
        public async Task<ActionResult<NoteDto>> CreateNote(CreateNoteDto dto)
        {
            var note = new Note
            {
                Content = dto.Content,
                UserId = GetUserId()
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            var result = new NoteDto
            {
                Id = note.Id,
                Content = note.Content
            };

            return CreatedAtAction(nameof(GetNote), new { id = note.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, UpdateNoteDto dto)
        {
            if (dto.Id != 0 && dto.Id != id)
            {
                return BadRequest();
            }

            var note = await _context.Notes.FindAsync(id);
            if (note == null)
            {
                return NotFound();
            }

            if (note.UserId != GetUserId())
            {
                return Forbid();
            }

            note.Content = dto.Content;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null)
            {
                return NotFound();
            }

            if (note.UserId != GetUserId())
            {
                return Forbid();
            }

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private int GetUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var userId))
            {
                throw new UnauthorizedAccessException("Nieprawidłowy identyfikator użytkownika w tokenie.");
            }

            return userId;
        }
    }
}
