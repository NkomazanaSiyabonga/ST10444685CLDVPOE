using ABCRetailers.Models;
using ABCRetailers.Models.ViewModels;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ABCRetailers.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAzureStorageService _storage;

        public HomeController(IAzureStorageService storage)
        {
            _storage = storage;
        }

        public async Task<IActionResult> Index()
        {
            var products = (await _storage.GetEntitiesAsync<Product>("Products"))?.ToList() ?? new List<Product>();
            var customers = (await _storage.GetEntitiesAsync<Customer>("Customers"))?.ToList() ?? new List<Customer>();
            var orders = (await _storage.GetEntitiesAsync<Order>("Orders"))?.ToList() ?? new List<Order>();

            var viewModel = new HomeViewModel
            {
                FeaturedProducts = products.Take(6).ToList(),
                ProductCount = products.Count,
                CustomerCount = customers.Count,
                OrderCount = orders.Count
            };

            return View(viewModel);
        }
    }
}