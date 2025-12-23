using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LeaveAPI.Models;

[Table("LeaveTypewiseLeave")]
public partial class LeaveTypewiseLeave
{
    [Key]
    public int Id { get; set; }

    [Column("leaveID")]
    public int LeaveId { get; set; }

    [Column("year")]
    public int Year { get; set; }

    [Column("count")]
    public int Count { get; set; }

    [ForeignKey("LeaveId")]
    [InverseProperty("LeaveTypewiseLeaves")]
    public virtual LeaveTable Leave { get; set; } = null!;
}
