using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Models.Domain
{
    public class Comment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Yorum boş bırakılamaz")]
        [StringLength(1000, MinimumLength = 2, ErrorMessage = "Yorum 2 ile 1000 karakter arasında olmalıdır")]
        [Display(Name = "Yorum")]
        public string Content { get; set; } = null!;

        [Display(Name = "Blog Yazısı")]
        public int PostId { get; set; }

        [ForeignKey("PostId")]
        public Post Post { get; set; } = null!;

        [Display(Name = "Yorum Yapan")]
        public string UserId { get; set; } = null!;

        [ForeignKey("UserId")]
        public IdentityUser User { get; set; } = null!;

        [Display(Name = "Onaylı")]
        public bool IsApproved { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        // YENI: Reply sistemi
        [Display(Name = "Üst Yorum")]
        public int? ParentCommentId { get; set; }
        [ForeignKey("ParentCommentId")]
        public Comment? ParentComment { get; set; }

        // Child comments
        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    }
}