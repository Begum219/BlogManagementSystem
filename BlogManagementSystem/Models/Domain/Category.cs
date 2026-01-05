using System.ComponentModel.DataAnnotations;

namespace BlogManagementSystem.Models.Domain
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Kategori adı 3 ile 100 karakter arasında olmalıdır")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; } = null!;

        [StringLength(500, MinimumLength = 5,
            ErrorMessage = "Açıklama 5 ile 500 karakter arasında olmalıdır")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}