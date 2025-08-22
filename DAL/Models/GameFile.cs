using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class GameFile
{
    public int FileId { get; set; }

    public int GameId { get; set; }

    public string FileName { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public long FileSize { get; set; }

    public string FileType { get; set; } = null!;

    public string? Platform { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? UploadDate { get; set; }

    public int? DownloadCount { get; set; }

    public virtual Game Game { get; set; } = null!;
}
