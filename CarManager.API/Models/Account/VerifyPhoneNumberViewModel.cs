using System.ComponentModel.DataAnnotations;

namespace CarManager.API.Models.Account
{
    public class VerifyPhoneNumberViewModel
    {
        [Required(ErrorMessage = "Введите код подтверждения")]
        [Display(Name = "Код подтверждения")]
        public /*required*/ string Code { get; set; }

        [Required]
        [Phone]
        public /*required*/ string PhoneNumber { get; set; }
    }
}
