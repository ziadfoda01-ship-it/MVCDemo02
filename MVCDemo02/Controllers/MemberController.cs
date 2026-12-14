using Microsoft.AspNetCore.Mvc;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Controllers
{
    public class MemberController :Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
           _memberService = memberService;
        }
        #region Get All Member 

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
        #endregion
        #region Get Member Details
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await _memberService.GetDetailsAsync(id, ct);
            if (result is null )
            {
                TempData["ErorrMessage"] = "Member Is Not Found ";
                return RedirectToAction(nameof(Index));
                    
            }
            return View(result);
        }
        #endregion
        #region AddMember
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel NewMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(NewMember);
            var result = await _memberService.AddAsync(NewMember, ct);
            if (result != true)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already exists");
                return View(NewMember);
            }

            TempData["SuccessMessage"] = "Member created successfully!";
            return RedirectToAction("Index");
        } 
        #endregion
        #region Update Member 
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdate(id, ct);
            if (member is null)
                return RedirectToAction(nameof(Index));
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel updateMember, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(updateMember);
            var result = await _memberService.UpdateMemberAsync(id, updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member updated successfully!";

            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region Delete Member
        [HttpGet]
        public async Task<IActionResult> Delete(int id , CancellationToken ct)
        {
            var MemberVM= await _memberService.GetDetailsAsync(id, ct);
            if(MemberVM is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(MemberVM);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Cannot delete member with active memberships";
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}

