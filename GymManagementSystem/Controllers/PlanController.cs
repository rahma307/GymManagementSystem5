using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {

        //private PlanRepository planRepository = new PlanRepository();

        //private IPlanRepository planRepository = new PlanRepository();

        //private readonly IPlanRepository _planRepository;
        //private readonly IMembershipRepository _membershipRepository;
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            //_planRepository = planRepository;
            //_membershipRepository = membershipRepository;
            _planService = planService;
        }



        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansViweModels = await _planService.GetAllPlansAsync(ct);
            return View(plansViweModels);
        }


        [HttpGet]

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var palnToUpdate = await _planService.GetPlanToUpdate(id,ct);
            if(palnToUpdate is null)
            {
                TempData["ErrorMessage"] = "This Plan Can not be updated ";
                return RedirectToAction(nameof(Index));
            }

            return View(palnToUpdate);
        }


        [HttpPost]

        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel UpdatedPlan,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }
            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan,ct);


            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully ";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("","plan can not be updated");
                return View(UpdatedPlan);

            }

        }


        [ValidateAntiForgeryToken]
        [HttpPost]

        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id);

            if (result)
               TempData["SuccessMessage"] = "Plan Activity Changed ";


            else

                TempData["ErrorMessage"] = "Failed to change activity ";

            return RedirectToAction(nameof(Index));
        }

    }


}

