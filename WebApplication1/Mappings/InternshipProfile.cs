
using AutoMapper;
using JobBoardMini.Services.DTOs.Internships;
using JobBoardMini.Web.ViewModels.Internships;

namespace JobBoardMini.Web.Mappings
{
    public class InternshipProfile : Profile
    {
        public InternshipProfile()
        {
            CreateMap<InternshipCreateViewModel, InternshipCreateDto>();
        }
    }
}
