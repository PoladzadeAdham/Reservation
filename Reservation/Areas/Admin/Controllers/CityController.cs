using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reservation.Context;
using Reservation.Models;
using Reservation.ViewModel.City;

namespace Reservation.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CityController(AppDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var cities = await context.Cities.ToListAsync();

            return View(cities);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CityVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            City city = new()
            {
                Name = vm.Name,
                CreatedDate = DateTime.Now
            };

            await context.Cities.AddAsync(city);
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


    }
}
