using GymManagement.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCDemo03.Services.Interfaces;

namespace MVCDemo03.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipServicess membershipServicess;

        public MembershipController(IMembershipServicess membershipServicess)
                {
            this.membershipServicess = membershipServicess;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await membershipServicess.GetAllMemberAsync(ct);
            return View(result);
        }
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await membershipServicess.GetAllPlanAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await membershipServicess.GetAllMembersAsync(ct), "Id", "Name");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel createMemberShip, CancellationToken ct )
        {
            if (ModelState.IsValid)
            {
                var reuslt = await membershipServicess.CreatMembership(createMemberShip, ct);
            if(reuslt)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfuly";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Cannot Create This Membersipe");
            }
            

            return View(createMemberShip);
        }
        [HttpPost]

        public async Task<IActionResult> Cancel(int id , CancellationToken ct)
        {
            var result =await membershipServicess.CancelMembershipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership Canceled";
            }else
            {
                TempData["ErrorMessage"] = "Cannot Cancel This Membership ";
            }
           return RedirectToAction("Index");
            
        }
    }
}
