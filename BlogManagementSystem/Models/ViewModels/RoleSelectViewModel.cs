using System.ComponentModel.DataAnnotations;

namespace BlogManagementSystem.Models.ViewModels
{
    public class RoleSelectViewModel
    {
        [Required(ErrorMessage = "Rol seçimi zorunludur")]
        [Display(Name = "Bir Rol Seçiniz")]
        public string SelectedRole { get; set; } = null!;

        public List<RoleOption> AvailableRoles { get; set; } = new List<RoleOption>();
    }

    public class RoleOption
    {
        public string RoleId { get; set; } = null!;
        public string RoleName { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}