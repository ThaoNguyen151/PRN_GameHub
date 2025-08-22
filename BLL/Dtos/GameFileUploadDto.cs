using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Dtos
{
    public class GameFileUploadDto
    {
        public int GameId { get; set; }
        public string Platform { get; set; } = null!;
        public IFormFile File { get; set; } = null!;
    }
}
