using BLL.Dtos;
using DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IGameUploadService
    {
        Task<string> UploadImageAsync(IFormFile file, int gameId);
        Task<string> UploadFileAsync(IFormFile file, int gameId);
        Task<GameMedium> UploadMediaAsync(GameMediaUploadDto dto);
        Task<GameFile> UploadGameFileAsync(GameFileUploadDto dto);
        Task DeleteFileAsync(string publicId);
    }
}
