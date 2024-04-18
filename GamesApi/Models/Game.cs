using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GamesApi.Models;

public partial class Game
{
    public int Id { get; set; }

    public int? GenreId { get; set; }

    public string? GameName { get; set; }

    [JsonIgnore]
    public virtual ICollection<GamePublisher> GamePublishers { get; set; } = new List<GamePublisher>();

    [JsonIgnore]
    public virtual Genre? Genre { get; set; }

    public override string ToString()
    {
        return $"Game(Id={Id}, GenreId={GenreId}, GameName={GameName})";
    }
}
