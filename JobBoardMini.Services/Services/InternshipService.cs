using JobBoardMini.Data;
using JobBoardMini.Data.Models;
using JobBoardMini.Services.DTOs.Internships;
using JobBoardMini.Services.Interfaces;

namespace JobBoardMini.Services.Services
{
    public class InternshipService : IInternshipService
    {
        private readonly JobBoardDbContext _db;

        public InternshipService(JobBoardDbContext db)
        {
            _db = db;
        }

        public List<InternshipListDto> GetAll()
        {
            return _db.Internships
                .Select(i => new InternshipListDto
                {
                    Id = i.Id,
                    Position = i.Position,
                    City = i.City,
                    DurationWeeks = i.DurationWeeks,
                    Description = i.Description,
                    Organization = i.Company.Name,
                    Category = i.Category.Name
                })
                .ToList();
        }

        public List<Company> GetCompanies()
        {
            return _db.Companies.ToList();
        }

        public List<Category> GetCategories()
        {
            return _db.Categories.ToList();
        }

        public void Add(InternshipCreateDto dto)
        {
            var internship = new Internship
            {
                Position = dto.Position,
                City = dto.City,
                DurationWeeks = dto.DurationWeeks,
                Description = dto.Description,
                CompanyId = dto.CompanyId,
                CategoryId = dto.CategoryId
            };

            _db.Internships.Add(internship);
            _db.SaveChanges();
        }
        public bool Exists(string position, int companyId)
        {
            return _db.Internships.Any(i =>
                i.Position == position &&
                i.CompanyId == companyId);
        }
    }
}