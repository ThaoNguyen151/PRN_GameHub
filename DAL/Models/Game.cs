    using System;
    using System.Collections.Generic;

    namespace DAL.Models;

    public partial class Game
    {
        public int GameId { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public DateOnly? ReleaseDate { get; set; }

        public int? DeveloperId { get; set; }

        public int? CategoryId { get; set; }

        public string? AgeRating { get; set; }

        public long? GameSize { get; set; }

        public string? Version { get; set; }

        public bool? IsActive { get; set; }

        public int? CountPlayer { get; set; }

        public virtual GameCategory? Category { get; set; }

        public virtual Developer? Developer { get; set; }

        public virtual ICollection<GameFile> GameFiles { get; set; } = new List<GameFile>();

        public virtual ICollection<GameMedium> GameMedia { get; set; } = new List<GameMedium>();

        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public virtual ICollection<PlayerGame> PlayerGames { get; set; } = new List<PlayerGame>();
    }
