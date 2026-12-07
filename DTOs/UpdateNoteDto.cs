using System.ComponentModel.DataAnnotations;

namespace NotesAPI.DTOs
{
    public class UpdateNoteDto
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
