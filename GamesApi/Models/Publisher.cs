using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GamesApi.Models;

public partial class Publisher
{
    public int Id { get; set; }

    public string? PublisherName { get; set; }

    [JsonIgnore]
    public virtual ICollection<GamePublisher> GamePublishers { get; set; } = [];

    public override string ToString()
    {
        return $"Publisher(Id={Id}, PublisherName={PublisherName})";
    }
}
