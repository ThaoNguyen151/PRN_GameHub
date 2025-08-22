using BLL.Dtos;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using DAL.Models;
using DAL.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class GameUploadService : IGameUploadService
    {
        private readonly IGameMediaRepository _mediaRepo;
        private readonly IGameFileRepository _fileRepo;
        private readonly Cloudinary _cloudinary;
        private readonly ILogger<GameUploadService> _logger;

        public GameUploadService(IGameMediaRepository mediaRepo,
                                 IGameFileRepository fileRepo,
                                 Cloudinary cloudinary, ILogger<GameUploadService> logger)
        {
            _mediaRepo = mediaRepo;
            _fileRepo = fileRepo;
            _cloudinary = cloudinary;
            _logger = logger;
        }

        public async Task<string> UploadImageAsync(IFormFile file, int gameId)
        {
            _logger.LogInformation("Starting image upload for GameId: {GameId}, FileName: {FileName}, Size: {Size}",
                gameId, file.FileName, file.Length);
            Console.WriteLine($"[UploadImageAsync] Start -> GameId={gameId}, FileName={file.FileName}, Size={file.Length}");

            try
            {
                var pingResult = await _cloudinary.PingAsync();
                _logger.LogInformation("Cloudinary ping result: {Status}", pingResult.StatusCode);
                Console.WriteLine($"[UploadImageAsync] Cloudinary Ping: {pingResult.StatusCode}");

                var dto = new GameMediaUploadDto
                {
                    GameId = gameId,
                    File = file,
                    MediaType = "image"
                };

                var result = await UploadMediaAsync(dto);
                _logger.LogInformation("Upload successful. MediaUrl: {MediaUrl}", result.MediaUrl);
                Console.WriteLine($"[UploadImageAsync] SUCCESS -> MediaUrl={result.MediaUrl}");
                return result.MediaUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to upload image for GameId: {GameId}", gameId);
                Console.WriteLine($"[UploadImageAsync] ERROR -> {ex.Message}");
                throw;
            }
        }

        public async Task<string> UploadFileAsync(IFormFile file, int gameId)
        {
            _logger.LogInformation("Starting file upload for GameId: {GameId}, FileName: {FileName}, Size: {Size}",
                gameId, file.FileName, file.Length);
            Console.WriteLine($"[UploadFileAsync] Start -> GameId={gameId}, FileName={file.FileName}, Size={file.Length}");

            try
            {
                var dto = new GameFileUploadDto
                {
                    GameId = gameId,
                    File = file,
                    Platform = "PC"
                };

                var result = await UploadGameFileAsync(dto);
                _logger.LogInformation("Upload successful. FileUrl: {FileUrl}", result.FileUrl);
                Console.WriteLine($"[UploadFileAsync] SUCCESS -> FileUrl={result.FileUrl}");
                return result.FileUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to upload file for GameId: {GameId}", gameId);
                Console.WriteLine($"[UploadFileAsync] ERROR -> {ex.Message}");
                throw;
            }
        }

        public async Task<GameMedium> UploadMediaAsync(GameMediaUploadDto dto)
        {
            try
            {
                _logger.LogInformation("Uploading to Cloudinary: {FileName}, Size: {Size}",
                    dto.File.FileName, dto.File.Length);
                Console.WriteLine($"[UploadMediaAsync] Uploading -> FileName={dto.File.FileName}, Size={dto.File.Length}");

                using var memoryStream = new MemoryStream();
                await dto.File.CopyToAsync(memoryStream);
                memoryStream.Position = 0;

                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(dto.File.FileName, memoryStream),
                    Folder = "GameHub",
                    PublicId = $"game_{dto.GameId}_{Guid.NewGuid():N}",
                    UseFilename = false,
                    UniqueFilename = true,
                    Overwrite = true
                };

                Console.WriteLine($"[UploadMediaAsync] Params -> Folder={uploadParams.Folder}, PublicId={uploadParams.PublicId}");

                Console.WriteLine("Calling Cloudinary.UploadAsync...");
                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                Console.WriteLine("Cloudinary.UploadAsync completed.");

                Console.WriteLine($"[UploadMediaAsync] Response -> Status={uploadResult?.StatusCode}, Url={uploadResult?.SecureUrl}, Error={uploadResult?.Error?.Message}");

                if (uploadResult.Error != null)
                    throw new Exception($"Cloudinary upload failed: {uploadResult.Error.Message}");

                if (string.IsNullOrEmpty(uploadResult.SecureUrl?.ToString()))
                    throw new Exception("Cloudinary upload failed: No URL returned");

                var media = new GameMedium
                {
                    GameId = dto.GameId,
                    MediaType = dto.MediaType,
                    MediaUrl = uploadResult.SecureUrl.ToString(),
                    CloudinaryPublicId = uploadResult.PublicId,
                    UploadDate = DateTime.UtcNow
                };

                Console.WriteLine($"[UploadMediaAsync] Saving to DB -> GameId={media.GameId}, MediaUrl={media.MediaUrl}");

                var savedMedia = await _mediaRepo.AddMediaAsync(media);

                Console.WriteLine($"[UploadMediaAsync] Saved SUCCESS -> MediaId={savedMedia.MediaId}");
                return savedMedia;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UploadMediaAsync] ERROR -> {ex.Message}");
                throw;
            }
        }

        public async Task<GameFile> UploadGameFileAsync(GameFileUploadDto dto)
        {
            try
            {
                Console.WriteLine($"[UploadGameFileAsync] Uploading RAW file -> {dto.File.FileName}");

                using var memoryStream = new MemoryStream();
                await dto.File.CopyToAsync(memoryStream);
                memoryStream.Position = 0;

                var uploadParams = new RawUploadParams
                {
                    File = new FileDescription(dto.File.FileName, memoryStream),
                    Folder = "GameHub",
                    PublicId = $"file_{dto.GameId}_{Guid.NewGuid()}"
                };

                Console.WriteLine("Calling Cloudinary.UploadAsync...");
                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                Console.WriteLine("Cloudinary.UploadAsync completed.");

                Console.WriteLine($"[UploadGameFileAsync] Response -> Url={uploadResult?.SecureUrl}, Error={uploadResult?.Error?.Message}");

                if (uploadResult.Error != null)
                    throw new Exception($"Cloudinary upload failed: {uploadResult.Error.Message}");

                var file = new GameFile
                {
                    GameId = dto.GameId,
                    FileName = dto.File.FileName,
                    FileUrl = uploadResult.SecureUrl.ToString(),
                    FileSize = dto.File.Length,
                    FileType = dto.File.ContentType ?? "application/octet-stream",
                    Platform = dto.Platform,
                    IsActive = true,
                    UploadDate = DateTime.UtcNow,
                    DownloadCount = 0
                };

                var savedFile = await _fileRepo.AddFileAsync(file);
                Console.WriteLine($"[UploadGameFileAsync] Saved SUCCESS -> FileId={savedFile.FileId}, Url={savedFile.FileUrl}");
                return savedFile;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[UploadGameFileAsync] ERROR -> {ex.Message}");
                throw;
            }
        }

        public async Task DeleteFileAsync(string publicId)
        {
            try
            {
                Console.WriteLine($"[DeleteFileAsync] Deleting -> PublicId={publicId}");

                var delParams = new DeletionParams(publicId);
                var result = await _cloudinary.DestroyAsync(delParams);

                if (result.Error != null)
                    throw new Exception($"Failed to delete file: {result.Error.Message}");

                Console.WriteLine($"[DeleteFileAsync] Deleted SUCCESS -> PublicId={publicId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteFileAsync] ERROR -> {ex.Message}");
                throw;
            }
        }
    }
}
