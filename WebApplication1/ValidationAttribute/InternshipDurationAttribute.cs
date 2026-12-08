
using System.ComponentModel.DataAnnotations;

namespace JobBoardMini.Web.ValidationAttributes
{
    public class InternshipDurationAttribute : ValidationAttribute
    {
        public InternshipDurationAttribute()
        {
            ErrorMessage = "Продължителността на стажа трябва да е между 1 и 52 седмици.";
        }

        public override bool IsValid(object? value)
        {
            if (value is int duration)
            {
                return duration >= 1 && duration <= 52;
            }

            return false;
        }
    }
}
