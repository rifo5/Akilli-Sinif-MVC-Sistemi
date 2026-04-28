using System;
using System.Collections.Generic;

namespace AkilliSinifWebApp.Models;

public partial class Siniflar
{
    public int SinifId { get; set; }

    public string SinifAdi { get; set; } = null!;

    public int? Kapasite { get; set; }

    public int? Kat { get; set; }

    public virtual ICollection<Sensorler> Sensorlers { get; set; } = new List<Sensorler>();
}
