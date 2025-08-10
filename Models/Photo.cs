using System.ComponentModel.DataAnnotations;

namespace MariagePhotos.Models
{
    public class Photo
    {
        public int Id { get; set; }

        [Required]
        public required string Titre { get; set; }

        [Required]
        public required string NomFichier { get; set; }

        public DateTime DateUpload { get; set; } = DateTime.Now;
    }
}