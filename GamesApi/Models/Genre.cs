using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GamesApi.Models;

public partial class Genre
{
    public int Id { get; set; }

    public string? GenreName { get; set; }

    [JsonIgnore]
    public virtual ICollection<Game> Games { get; set; } = [];

    public override string ToString()
    {
        return $"Genre(Id={Id}, GenreName={GenreName})";
    }


}
