
namespace NotesAPI.Models
{
    public class User
    {

        public int ID { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public ICollection<Note> Notes { get; set; } = new List<Note>();

    }
}
