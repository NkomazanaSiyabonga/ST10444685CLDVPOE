using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    public class UploadController : Controller
    {
        private readonly IAzureStorageService _storageService;

        public UploadController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new FileUploadModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // extra security
        public async Task<IActionResult> Index(FileUploadModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.ProofOfPayment == null || model.ProofOfPayment.Length == 0)
            {
                ModelState.AddModelError("ProofOfPayment", "Please choose a valid file.");
                return View(model);
            }

            try
            {
                var containerName = "proof-of-payments"; // must exist in Azure
                var fileUrl = await _storageService.UploadFileAsync(model.ProofOfPayment, containerName);

                TempData["SuccessMessage"] = $"File uploaded successfully! Saved at: {fileUrl}";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Log ex if needed
                ModelState.AddModelError("", $"Upload failed: {ex.Message}");
                return View(model);
            }
        }
    }
}
