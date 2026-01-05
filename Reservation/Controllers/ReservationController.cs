using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reservation.Context;
using Reservation.ViewModel;

namespace Reservation.Controllers
{
    public class ReservationController(AppDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var cities = await context.Cities.ToListAsync();

            ViewBag.Cities = cities;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReservationVm vm)
        {

            var cities = await context.Cities.ToListAsync();

            ViewBag.Cities = cities;

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var coupon = await context.Coupons.FirstOrDefaultAsync(x => x.Title == vm.CouponName);

            if (coupon is null)
                return NotFound();

            Reservation.Models.Reservation reservation = new Reservation.Models.Reservation
            {
                CreatedDate = DateTime.UtcNow,
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                CityId = vm.CityId,
                CouponId = coupon.Id,
                IsBoarding = vm.IsBoarding,
                IsFooding = vm.IsFooding,
                IsSightSeeing = vm.IsSightSeeing,
                IsTermAccepted = vm.IsTermAccepted,

            };

            context.Reservations.Add(reservation);
            await context.SaveChangesAsync();

            return RedirectToAction("Success");
        }


        public IActionResult Success()
        {
            return View();
        }

    }
}
