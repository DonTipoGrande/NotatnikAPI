using System.ComponentModel.DataAnnotations;

namespace NotesAPI.DTOs
{
    public class CreateNoteDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
