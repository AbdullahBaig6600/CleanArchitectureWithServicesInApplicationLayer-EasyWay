using System;
using System.Collections.Generic;

namespace SyncloClient.Infrastructure.Entities;

public partial class AttendanceStatus
{
    public int AttendanceStatusId { get; set; }

    public string AttendanceStatusName { get; set; } = null!;
}
