using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class GameMedium
{
    public int MediaId { get; set; }

    public int GameId { get; set; }

    public string MediaType { get; set; } = null!;

    public string MediaUrl { get; set; } = null!;

    public string? CloudinaryPublicId { get; set; }

    public DateTime? UploadDate { get; set; }

    public virtual Game Game { get; set; } = null!;
}
