using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Dtos
{
    public class GameMediaUploadDto
    {
        public int GameId { get; set; }
        public string MediaType { get; set; } = null!; // "image", "trailer", ...
        public IFormFile File { get; set; } = null!;
    }
}
