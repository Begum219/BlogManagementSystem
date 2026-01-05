using System.ComponentModel.DataAnnotations.Schema;

namespace BlogManagementSystem.Models.Domain
{
    public class PostTag
    {
        public int Id { get; set; }

        [ForeignKey("Post")]
        public int PostId { get; set; }
        public Post Post { get; set; } = null!;

        [ForeignKey("Tag")]
        public int TagId { get; set; }
        public Tag Tag { get; set; } = null!;
    }
}