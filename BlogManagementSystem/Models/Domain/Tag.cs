using System.ComponentModel.DataAnnotations;

namespace BlogManagementSystem.Models.Domain
{
    public class Tag
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Etiket adı zorunludur")]
        [StringLength(50)]
        [Display(Name = "Etiket Adı")]
        public string Name { get; set; } = null!;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    }
}