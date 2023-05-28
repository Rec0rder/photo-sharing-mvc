using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Instagram.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string ReviewDescription { get; set; }

        public int PublicationId { get; set; }
        [ValidateNever]
        public Publication Publication { get; set; }

        public int UserId { get; set; }
        [ValidateNever]
        public User User { get; set; }
    }
}
