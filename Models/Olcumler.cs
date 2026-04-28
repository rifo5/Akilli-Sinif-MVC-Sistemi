using System;
using System.Collections.Generic;

namespace AkilliSinifWebApp.Models;

public partial class Olcumler
{
    public int OlcumId { get; set; }

    public int? SensorId { get; set; }

    public decimal? Sicaklik { get; set; }

    public int? Co2Degeri { get; set; }

    public decimal? Nem { get; set; }

    public int? IsikOrani { get; set; }

    public bool? DolulukDurumu { get; set; }

    public DateTime? KayitZamani { get; set; }

    public virtual Sensorler? Sensor { get; set; }
}
