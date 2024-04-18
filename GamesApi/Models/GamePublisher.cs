using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GamesApi.Models;

public partial class GamePublisher
{
    public int Id { get; set; }

    public int? GameId { get; set; }

    public int? PublisherId { get; set; }

    [JsonIgnore]
    public virtual Game? Game { get; set; }

    [JsonIgnore]
    public virtual ICollection<GamePlatform> GamePlatforms { get; set; } = new List<GamePlatform>();

    [JsonIgnore]
    public virtual Publisher? Publisher { get; set; }

    public override string ToString()
    {
        return $"GamePublisher(Id={Id}, GameId={GameId}, PublisherId={PublisherId})";
    }
}
