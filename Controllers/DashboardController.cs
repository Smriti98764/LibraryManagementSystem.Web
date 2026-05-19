using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Web.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagementSystem.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ILoanRepository _loanRepository;

        public DashboardController(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<IActionResult> Index()
        {
            var stats = await _loanRepository.GetDashboardStatsAsync();
            return View(stats);
        }
    }
}
