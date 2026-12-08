
using AutoMapper;
using JobBoardMini.Services.DTOs.Internships;
using JobBoardMini.Services.Interfaces;
using JobBoardMini.Web.ViewModels.Internships;
using Microsoft.AspNetCore.Mvc;

namespace JobBoardMini.Web.Controllers
{
    public class InternshipsController : Controller
    {
        private readonly IInternshipService _internshipService;
        private readonly IMapper _mapper;

        public InternshipsController(
            IInternshipService internshipService,
            IMapper mapper)
        {
            _internshipService = internshipService;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var viewModel = new InternshipsIndexViewModel
            {
                Internships = _internshipService.GetAll()
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var viewModel = new InternshipCreateViewModel
            {
                Companies = _internshipService.GetCompanies(),
                Categories = _internshipService.GetCategories()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InternshipCreateViewModel viewModel)
        {
            if (_internshipService.Exists(
                viewModel.Position,
                viewModel.CompanyId))
            {
                ModelState.AddModelError(
                    nameof(viewModel.Position),
                    "Тази позиция вече съществува за избраната компания.");
            }

            if (!ModelState.IsValid)
            {
                viewModel.Companies = _internshipService.GetCompanies();
                viewModel.Categories = _internshipService.GetCategories();

                return View(viewModel);
            }

            InternshipCreateDto dto =
                _mapper.Map<InternshipCreateDto>(viewModel);

            _internshipService.Add(dto);

            return RedirectToAction(nameof(Index));
        }
    }
}
