using ABCRetailers.Models;
using ABCRetailers.Models.ViewModels;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ABCRetailers.Controllers
{
    public class ProductController : Controller
    {
        private readonly IAzureStorageService _storageService;

        public ProductController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _storageService.GetEntitiesAsync<Product>("Products");
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ProductViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            string blobUrl = null;
            if (model.Image != null && model.Image.Length > 0)
            {
                blobUrl = await _storageService.UploadImageAsync(model.Image, "products");
            }

            var product = new Product
            {
                PartitionKey = "Products",
                RowKey = Guid.NewGuid().ToString(),
                ProductId = Guid.NewGuid().ToString(),
                ProductName = model.Name,
                Description = model.Description,
                Price = model.Price,
                StockAvailable = model.StockAvailable,
                ProductImageUrl = blobUrl ?? string.Empty
            };

            await _storageService.AddEntityAsync(product);
            TempData["Success"] = "Product created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string rowKey)
        {
            if (string.IsNullOrEmpty(rowKey)) return NotFound();

            var product = await _storageService.GetEntityAsync<Product>("Products", rowKey);
            if (product == null) return NotFound();

            var vm = new ProductViewModel
            {
                Id = product.RowKey,
                Name = product.ProductName,
                Description = product.Description,
                Price = product.Price,
                StockAvailable = product.StockAvailable,
                ExistingImageUrl = product.ProductImageUrl
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            if (string.IsNullOrEmpty(model.Id)) return NotFound();

            var product = await _storageService.GetEntityAsync<Product>("Products", model.Id);
            if (product == null) return NotFound();

            if (model.Image != null && model.Image.Length > 0)
            {
                if (!string.IsNullOrEmpty(product.ProductImageUrl))
                {
                    await _storageService.DeleteBlobAsync(product.ProductImageUrl, "products");
                }
                product.ProductImageUrl = await _storageService.UploadImageAsync(model.Image, "products");
            }

            product.ProductName = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.StockAvailable = model.StockAvailable;

            await _storageService.UpdateEntityAsync(product);
            TempData["Success"] = "Product updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string rowKey)
        {
            if (string.IsNullOrEmpty(rowKey)) return RedirectToAction(nameof(Index));

            var product = await _storageService.GetEntityAsync<Product>("Products", rowKey);
            if (product != null)
            {
                if (!string.IsNullOrEmpty(product.ProductImageUrl))
                {
                    await _storageService.DeleteBlobAsync(product.ProductImageUrl, "products");
                }

                await _storageService.DeleteEntityAsync<Product>("Products", rowKey);
                TempData["Success"] = "Product deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}