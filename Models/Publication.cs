using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Instagram.Models
{
    public class Publication
    {
        public int Id { get; set; }

        [Display(Name = "Прикрепите изображение")]
        public string? Picture { get; set; }

        [Required]
        [Display(Name = "Добавьте описание")]
        public string Description { get; set; }
        public DateTime CreateDate { get; set; }
        public int? CountLike { get; set; }
        public int? CountReview { get; set; }

        public int UserId { get; set; }
        [ValidateNever]
        public User User { get; set; }
    }
}
