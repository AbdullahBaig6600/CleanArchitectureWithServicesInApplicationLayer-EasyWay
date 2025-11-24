using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SyncloClient.Infrastructure;

[Table("ShiftType")]
public partial class ShiftType
{
    [Key]
    public int ShiftTypeId { get; set; }

    [StringLength(50)]
    public string ShiftTypeName { get; set; } = null!;

    [InverseProperty("ShiftType")]
    public virtual ICollection<Shift> Shifts { get; set; } = new List<Shift>();
}
