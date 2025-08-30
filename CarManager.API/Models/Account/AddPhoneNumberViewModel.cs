using System.ComponentModel.DataAnnotations;

namespace CarManager.API.Models.Account
{
    public class AddPhoneNumberViewModel
    {
        [Required(ErrorMessage = "Введите номер телефона")]
        [Phone(ErrorMessage = "Некорректный формат номера телефона")]
        [Display(Name = "Номер телефона")]
        public /*required*/ string PhoneNumber { get; set; }
    }
}
