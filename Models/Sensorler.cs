using System;
using System.Collections.Generic;

namespace AkilliSinifWebApp.Models;

public partial class Sensorler
{
    public int SensorId { get; set; }

    public int? SinifId { get; set; }

    public string SensorTipi { get; set; } = null!;

    public string? Durum { get; set; }

    public virtual ICollection<Olcumler> Olcumlers { get; set; } = new List<Olcumler>();

    public virtual Siniflar? Sinif { get; set; }
}
