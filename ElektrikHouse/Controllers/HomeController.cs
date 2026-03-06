using ElektrikHouse.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElektrikHouse;
using System.Diagnostics;
using ElektrikHouse.Data;

namespace ElektrikHouse.Controllers
{
    public class HomeController : Controller
    {


        private readonly AppDbContext _dbContext;

        public HomeController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {

            var categories = await _dbContext.Categories.ToListAsync();
            var products = await _dbContext.Products.ToListAsync();

            var homeViewModel = new HomeViewModel
            {

                Categories = categories,
                Products = products,
            };

            return View(homeViewModel);
        }
    }
}