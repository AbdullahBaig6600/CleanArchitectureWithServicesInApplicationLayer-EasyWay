using System;
using System.Collections.Generic;

namespace SyncloClient.Infrastructure.Entities;

public partial class ShiftType
{
    public int ShiftTypeId { get; set; }

    public string ShiftTypeName { get; set; } = null!;
}
