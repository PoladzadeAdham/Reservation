using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reservation.Context;
using Reservation.ViewModel.Coupon;

namespace Reservation.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CouponController(AppDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var vm = await context.Coupons.Select(x=> new CouponVm
            {
                Id = x.Id,
                Title = x.Title,
                ExpireDate = x.ExpireDate
            }).ToListAsync();


            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CouponVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            Models.Coupon coupon = new()
            {
                Title = vm.Title,
                ExpireDate = vm.ExpireDate,
                CreatedDate = DateTime.Now
            };
            await context.Coupons.AddAsync(coupon);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }


    }
}
