using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Models.Domain
{
    public class Post
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Blog başlığı zorunludur")]
        [StringLength(200, MinimumLength = 5,
            ErrorMessage = "Blog başlığı 5 ile 200 karakter arasında olmalıdır")]
        [Display(Name = "Blog Başlığı")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Blog içeriği zorunludur")]
        [MinLength(10, ErrorMessage = "Blog içeriği en az 10 karakter olmalıdır")]
        [Display(Name = "Blog İçeriği")]
        public string Content { get; set; } = null!;

        [StringLength(500, MinimumLength = 10,
            ErrorMessage = "Özet 10 ile 500 karakter arasında olmalıdır")]
        [Display(Name = "Özet")]
        public string? Summary { get; set; }

        [Display(Name = "Kapak Resmi")]
        public string? FeaturedImage { get; set; }

        [Required(ErrorMessage = "Kategori seçimi zorunludur")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; } = null!;

        [Display(Name = "Yazar")]
        public string WriterId { get; set; } = null!;

        [ForeignKey("WriterId")]
        public IdentityUser Writer { get; set; } = null!;

        [Display(Name = "Yayın Durumu")]
        public bool IsPublished { get; set; } = false;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Güncellenme Tarihi")]
        public DateTime? UpdatedDate { get; set; }

        [Display(Name = "Görüntüleme Sayısı")]
        public int ViewCount { get; set; } = 0;

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    }
}