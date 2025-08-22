using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Pages.Game
{
    public class UploadModel : PageModel
    {
        private readonly IGameUploadService _uploadService;
        private readonly ILogger<UploadModel> _logger;

        public UploadModel(IGameUploadService uploadService, ILogger<UploadModel> logger)
        {
            _uploadService = uploadService;
            _logger = logger;
            _logger.LogInformation("UploadModel constructor called");
        }

        [BindProperty]
        public int GameId { get; set; }

        [BindProperty]
        public IFormFile? UploadFile { get; set; }

        [BindProperty]
        public string MediaType { get; set; } = "image";

        public string? UploadResultUrl { get; set; }
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            _logger.LogInformation("=== ON GET CALLED ===");
            _logger.LogInformation("Upload page loaded");
            Console.WriteLine("=== ON GET CALLED ===");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _logger.LogInformation("=== ON POST ASYNC CALLED ===");
            Console.WriteLine("=== ON POST ASYNC CALLED ===");

            _logger.LogInformation($"ModelState.IsValid: {ModelState.IsValid}");
            _logger.LogInformation($"Request.Method: {Request.Method}");
            _logger.LogInformation($"Request.ContentType: {Request.ContentType}");
            _logger.LogInformation($"Request.ContentLength: {Request.ContentLength}");
            _logger.LogInformation($"GameId: {GameId}, MediaType: {MediaType}");

            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
            Console.WriteLine($"Request.Method: {Request.Method}");
            Console.WriteLine($"GameId: {GameId}, MediaType: {MediaType}");

            // Log ModelState errors
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState is invalid:");
                Console.WriteLine("ModelState is invalid:");
                foreach (var error in ModelState)
                {
                    _logger.LogWarning($"Key: {error.Key}, Errors: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                    Console.WriteLine($"Key: {error.Key}, Errors: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                }
            }

            // Log all form data
            foreach (var key in Request.Form.Keys)
            {
                _logger.LogInformation($"Form Key: {key}, Value: {Request.Form[key]}");
                Console.WriteLine($"Form Key: {key}, Value: {Request.Form[key]}");
            }

            // Log all files
            _logger.LogInformation($"Request.Form.Files.Count: {Request.Form.Files.Count}");
            Console.WriteLine($"Request.Form.Files.Count: {Request.Form.Files.Count}");

            foreach (var file in Request.Form.Files)
            {
                _logger.LogInformation($"Form File: {file.Name}, FileName: {file.FileName}, Length: {file.Length}");
                Console.WriteLine($"Form File: {file.Name}, FileName: {file.FileName}, Length: {file.Length}");
            }

            try
            {
                // Clear any previous errors
                ErrorMessage = null;

                // Manual validation
                if (UploadFile == null || UploadFile.Length == 0)
                {
                    _logger.LogWarning("No file selected");
                    Console.WriteLine("No file selected");
                    ErrorMessage = "Please select a file.";
                    return Page();
                }

                if (GameId <= 0)
                {
                    _logger.LogWarning($"Invalid GameId: {GameId}");
                    Console.WriteLine($"Invalid GameId: {GameId}");
                    ErrorMessage = "Please enter a valid Game ID.";
                    return Page();
                }

                _logger.LogInformation($"File details - Name: {UploadFile.FileName}, Size: {UploadFile.Length}, ContentType: {UploadFile.ContentType}");
                Console.WriteLine($"File details - Name: {UploadFile.FileName}, Size: {UploadFile.Length}, ContentType: {UploadFile.ContentType}");

                // Validate file size
                if (UploadFile.Length > 50 * 1024 * 1024)
                {
                    _logger.LogWarning($"File too large: {UploadFile.Length} bytes");
                    Console.WriteLine($"File too large: {UploadFile.Length} bytes");
                    ErrorMessage = "File size cannot exceed 50MB.";
                    return Page();
                }

                // Validate image files
                if (MediaType == "image")
                {
                    var allowedImageTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp" };
                    if (!allowedImageTypes.Contains(UploadFile.ContentType?.ToLower()))
                    {
                        _logger.LogWarning($"Invalid image type: {UploadFile.ContentType}");
                        Console.WriteLine($"Invalid image type: {UploadFile.ContentType}");
                        ErrorMessage = "Only image files (JPEG, PNG, GIF, WebP) are allowed.";
                        return Page();
                    }
                }

                _logger.LogInformation("Validation passed, starting upload...");
                Console.WriteLine("Validation passed, starting upload...");

                // Perform upload
                if (MediaType == "image")
                {
                    _logger.LogInformation("Uploading image...");
                    Console.WriteLine("Uploading image...");
                    UploadResultUrl = await _uploadService.UploadImageAsync(UploadFile, GameId);
                }
                else if (MediaType == "file")
                {
                    _logger.LogInformation("Uploading file...");
                    Console.WriteLine("Uploading file...");
                    UploadResultUrl = await _uploadService.UploadFileAsync(UploadFile, GameId);
                }

                _logger.LogInformation($"Upload completed successfully. Result URL: {UploadResultUrl}");
                Console.WriteLine($"Upload completed successfully. Result URL: {UploadResultUrl}");
                TempData["SuccessMessage"] = "File uploaded successfully!";

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload failed with exception");
                Console.WriteLine($"Upload failed with exception: {ex.Message}");
                ErrorMessage = $"Upload failed: {ex.Message}";
                return Page();
            }
        }
    }
}