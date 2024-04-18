using System;
using System.Collections.Generic;

namespace GamesApi.Models;

public partial class Region
{
    public int Id { get; set; }

    public string? RegionName { get; set; }

    public override string ToString()
    {
        return $"Region(Id={Id}, RegionName={RegionName})";
    }
}
