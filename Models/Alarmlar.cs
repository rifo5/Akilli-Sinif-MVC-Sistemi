using System;
using System.Collections.Generic;

namespace AkilliSinifWebApp.Models;

public partial class Alarmlar
{
    public int AlarmId { get; set; }

    public int? OlcumId { get; set; }

    public string? AlarmMesaji { get; set; }

    public DateTime? AlarmZamani { get; set; }
}
