
namespace JobBoardMini.Services.DTOs.Internships
{
    public class InternshipCreateDto
    {
        public string Position { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public int DurationWeeks { get; set; }

        public string Description { get; set; } = string.Empty;

        public int CompanyId { get; set; }

        public int CategoryId { get; set; }
    }
}
