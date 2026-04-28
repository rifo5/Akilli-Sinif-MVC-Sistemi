using System;
using System.Collections.Generic;

namespace AkilliSinifWebApp.Models;

public partial class VwSinifOlcumRaporu
{
    public string SinifAdi { get; set; } = null!;

    public string SensorTipi { get; set; } = null!;

    public decimal? Sicaklik { get; set; }

    public int? Co2Degeri { get; set; }

    public decimal? Nem { get; set; }

    public int? IsikOrani { get; set; }

    public string SinifDurumu { get; set; } = null!;

    public DateTime? KayitZamani { get; set; }
}
