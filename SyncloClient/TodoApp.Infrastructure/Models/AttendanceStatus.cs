using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SyncloClient.Infrastructure;

[Table("AttendanceStatus")]
public partial class AttendanceStatus
{
    [Key]
    public int AttendanceStatusId { get; set; }

    [StringLength(50)]
    public string AttendanceStatusName { get; set; } = null!;

    [InverseProperty("AttendanceStatus")]
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
