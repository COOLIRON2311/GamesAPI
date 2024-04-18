using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GamesApi.Models;

public partial class Platform
{
    public int Id { get; set; }

    public string? PlatformName { get; set; }

    [JsonIgnore]
    public virtual ICollection<GamePlatform> GamePlatforms { get; set; } = [];

    public override string ToString()
    {
        return $"Platform(Id={Id}, PlatformName={PlatformName})";
    }
}
