using JobBoardMini.Web.ValidationAttributes;
using JobBoardMini.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace JobBoardMini.Web.ViewModels.Internships
{
    public class InternshipCreateViewModel
    {
        [Required(ErrorMessage = "Позицията е задължителна.")]
        [MaxLength(100, ErrorMessage = "Позицията не може да надвишава 100 символа.")]
        [Display(Name = "Позиция")]
        public string Position { get; set; } = string.Empty;


        [Required(ErrorMessage = "Градът е задължителен.")]
        [MaxLength(100, ErrorMessage = "Градът не може да надвишава 100 символа.")]
        [Display(Name = "Град")]
        public string City { get; set; } = string.Empty;


        [InternshipDuration]
        [Display(Name = "Продължителност (седмици)")]
        public int DurationWeeks { get; set; }


        [Required(ErrorMessage = "Описанието е задължително.")]
        [MaxLength(1000, ErrorMessage = "Описанието не може да надвишава 1000 символа.")]
        [Display(Name = "Описание")]
        public string Description { get; set; } = string.Empty;


        [Range(1, int.MaxValue, ErrorMessage = "Избери компания.")]
        [Display(Name = "Компания")]
        public int CompanyId { get; set; }


        [Range(1, int.MaxValue, ErrorMessage = "Избери категория.")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }


        public List<Company> Companies { get; set; } = new();

        public List<Category> Categories { get; set; } = new();
    }
}
