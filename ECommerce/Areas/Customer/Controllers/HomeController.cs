using ECommerce.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ECommerce.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private ApplicationDbContext _context = new ApplicationDbContext();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(FilterProductVM filterProductVM, int page = 1)
        {
            // https://localhost:7225/Customer/home/index?name=iphone&minprice=40000&maxprice=150000&categoryid=1&brandid=1&ishot=true

            var Products = _context.Products.Include(p => p.Category).AsQueryable();

            if (filterProductVM.Name is not null)
            {
                Products = Products.Where(p => p.Name.Contains(filterProductVM.Name));
                ViewBag.Name = filterProductVM.Name;
            }
            if (filterProductVM.MinPrice is not null)
            {
                Products = Products.Where(p => p.Price - p.Price * (p.Discount / 100) >= filterProductVM.MinPrice);
                ViewBag.MinPrice = filterProductVM.MinPrice;
            }
            if (filterProductVM.MaxPrice is not null)
            {
                Products = Products.Where(p => p.Price - p.Price * (p.Discount / 100) <= filterProductVM.MaxPrice);
                ViewBag.MaxPrice = filterProductVM.MaxPrice;
            }
            if (filterProductVM.CategoryId is not null)
            {
                Products = Products.Where(p => p.CategoryId == filterProductVM.CategoryId);
                ViewBag.CategoryId = filterProductVM.CategoryId;
            }
            if (filterProductVM.BrandId is not null)
            {
                Products = Products.Where(p => p.BrandId == filterProductVM.BrandId);
                ViewBag.BrandId = filterProductVM.BrandId;
            }
            if (filterProductVM.IsHot is not null)
            {
                Products = Products.Where(p => p.Discount >= 50);
                ViewBag.IsHot = filterProductVM.IsHot;
            }

            // Fill Categories ViewData
            //var categories = _context.Categories.AsQueryable();
            //ViewData["categories"] = categories.AsEnumerable();

            // Fill Categories ViewBag
            var categories = _context.Categories.AsQueryable();
            ViewBag.Categories = categories.AsEnumerable();

            // Fill Brands ViewBag
            var brands = _context.Brands.AsQueryable();
            ViewBag.Brands = brands.AsEnumerable();

            ViewBag.TotalPages = Math.Ceiling(Products.Count() / 8.0);
            ViewBag.CurrentPage = page;

            Products = Products.Skip((page - 1) * 8).Take(8);

            return View(Products.AsEnumerable());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public ViewResult Welcome()
        {
            return View();
        }

        public ViewResult PersonalInfo(FilterPersonVM filterPersonVM)
        {
            var persons = new List<Person>()

            {
                new Person (){Id=1,Name="Hussien",Age=30,Email="hussien@gmail.com" },
                new Person (){Id=2,Name="Mohammed",Age=30,Email="hussien@gmail.com" },
                new Person (){Id=3,Name="Adel",Age=30,Email="hussien@gmail.com" }
            };

            var personsDB = persons.AsQueryable();
            personsDB = personsDB.Where(p => p.Id == filterPersonVM.Id && p.Name.Contains(filterPersonVM.Name));

            var personsVM = new PersonVM()
            {
                Person = personsDB.ToList(),
                Count = personsDB.ToList().Count()
            };

            return View(personsVM);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
