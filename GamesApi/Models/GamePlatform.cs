using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GamesApi.Models;

public partial class GamePlatform
{
    public int Id { get; set; }

    public int? GamePublisherId { get; set; }

    public int? PlatformId { get; set; }

    public int? ReleaseYear { get; set; }

    [JsonIgnore]
    public virtual GamePublisher? GamePublisher { get; set; }

    [JsonIgnore]
    public virtual Platform? Platform { get; set; }

    public override string ToString()
    {
        return $"GamePlatform(Id={Id}, GamePublisherId={GamePublisherId}, PlatformId={PlatformId}, ReleaseYear={ReleaseYear})";
    }
}
