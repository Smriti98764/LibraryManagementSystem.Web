using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Web.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagementSystem.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        private readonly ILoanRepository _loanRepository;

        public ReportController(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<IActionResult> Index()
        {
            var loans = await _loanRepository.GetAllLoansAsync();
            return View(loans);
        }
    }
}
