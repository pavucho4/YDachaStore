using System;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Areas.Api.Models
{
    public class UpdateUserProfileModel
    {
        [Required(ErrorMessage = "Имя обязательно")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна")]
        public string LastName { get; set; }

        [Phone(ErrorMessage = "Некорректный формат телефона")]
        public string Phone { get; set; }

        public DateTime? Birthdate { get; set; }
    }
} 