using System;
using System.Collections.Generic;

namespace Restaurant.Models;

public partial class MasterWorkingHours : BaseEntity
{
    public int MasterWorkingHoursId { get; set; }

    public string MasterWorkingHoursName { get; set; } = null!;

    public string MasterWorkingHoursTimeFormTo { get; set; } = null!;
}
