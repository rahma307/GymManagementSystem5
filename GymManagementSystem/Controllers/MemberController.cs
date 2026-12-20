using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GymManagementSystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachementsService _attachementsService;

        public MemberController(IMemberService memberService,IAttachementsService attachementsService){
            _memberService = memberService;
            _attachementsService = attachementsService;
        }

        [HttpGet]
        public async Task<IActionResult>Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]

        public async Task<IActionResult> Details([FromRoute]int id,CancellationToken ct)
        {

            var memberDetailsToRetrun = await _memberService.GetMemberDetailsWIthPlanAsync(id,ct);

            if (memberDetailsToRetrun is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetailsToRetrun);
        }

        [HttpGet]

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Cannot create member");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));

        }

        [HttpGet]

        public async Task<IActionResult>Edit([FromRoute]int id ,CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdate(id, ct);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult>Edit([FromRoute]int id,UpdateMemberViewModel model ,CancellationToken ct)
        {
            if(!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if (!result)
            {
                ModelState.AddModelError("", "Member Cannot be Edited");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Edited Successfully";
            return RedirectToAction(nameof(Index));

        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsWIthPlanAsync(id, ct);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            
            if(!result)   
                TempData["ErrorMessage"] = "Failed to Delete Member";
            else
                TempData["SuccessMessage"] = "Successfully Deleted Member";
            return RedirectToAction(nameof(Index));


        }

        //

        [HttpGet]
        public async Task<IActionResult>Picture(int id, CancellationToken ct)
        {
            var photo = await _memberService.CreateMemberPhotoAsync(id, ct);

            if (string.IsNullOrEmpty(photo))
                return NotFound();

            var file = _attachementsService.GetFile(photo, "MembersPhoto");
            if (file is null)
                return NotFound();

            return File(file.Value.stream, file.Value.contentType);
        }
}
}

