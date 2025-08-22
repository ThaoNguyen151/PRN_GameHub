using CloudinaryDotNet;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    internal class CloudinaryTestService
    {
        private readonly Cloudinary _cloudinary;
        private readonly ILogger<CloudinaryTestService> _logger;

        public CloudinaryTestService(Cloudinary cloudinary, ILogger<CloudinaryTestService> logger)
        {
            _cloudinary = cloudinary;
            _logger = logger;
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                _logger.LogInformation("Testing Cloudinary connection...");

                // Test basic connection
                var pingResult = await _cloudinary.PingAsync();
                _logger.LogInformation("Ping result: {StatusCode}", pingResult.StatusCode);

                // Test account info
                var usage = await _cloudinary.GetUsageAsync();
                _logger.LogInformation("Account usage - Credits: {Credits}, Bandwidth: {Bandwidth}",
                    usage.Credits, usage.Bandwidth);

                return pingResult.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cloudinary connection test failed");
                return false;
            }
        }
    }
}
