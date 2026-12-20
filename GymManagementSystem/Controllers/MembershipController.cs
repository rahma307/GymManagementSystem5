using GymManagementSystem.Entities;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.Services;
using GymManagementSystem.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class MembershipController:Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
            {
            _membershipService = membershipService;
        }

            [HttpGet]
            public async Task<IActionResult> Index(CancellationToken ct)
            {
                var memberships = await _membershipService.GetAllMembershipsAsync(ct);
                return View(memberships);
            }

        [HttpGet]

        public async Task<IActionResult> Create(int? memberId,CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateMembershipViewModel() { MemberId=memberId??0 ,StartDate = DateTime.Now});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync(ct);
                return View(model);
            }

            var result = await _membershipService.CreateMembersipAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError("", "Membership Cannot be created");
                await PopulateDropDownAsync(ct);
                return View(model);
            }
            TempData["SuccessMessage"] = "Membership Created Successfully";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct)
        {
            var result = await _membershipService.CancelMembersShipAsync(id, ct);

            if (!result)
                TempData["ErrorMessage"] = "Failed to Cancel ";
            else
                TempData["SuccessMessage"] = "Successfully Canceled ";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetAllPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetAllMembersForDropDownAsync(ct), "Id", "Name");
        }

    }
}
