using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GamesApi.Models;

public partial class RegionSale
{
    public int? RegionId { get; set; }

    public int? GamePlatformId { get; set; }

    public decimal? NumSales { get; set; }

    [JsonIgnore]
    public virtual GamePlatform? GamePlatform { get; set; }

    [JsonIgnore]
    public virtual Region? Region { get; set; }

    public override string ToString()
    {
        return $"RegionSale(RegionId={RegionId}, GamePlatformId={GamePlatformId}, NumSales={NumSales})";
    }
}
