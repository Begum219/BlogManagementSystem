using System.ComponentModel.DataAnnotations;

namespace BlogManagementSystem.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Kullanıcı adı 3 ile 100 karakter arasında olmalıdır")]
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "E-posta zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        [Display(Name = "E-Posta")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Şifre zorunludur")]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Şifre tekrarı zorunludur")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor")]
        [Display(Name = "Şifre Tekrarı")]
        public string ConfirmPassword { get; set; } = null!;

        [Required(ErrorMessage = "Rol seçimi zorunludur")]
        [Display(Name = "Rolü Seçin")]
        public string SelectedRole { get; set; } = null!;
    }
}