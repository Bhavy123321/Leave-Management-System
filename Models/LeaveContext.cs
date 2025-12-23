using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LeaveAPI.Models;

public partial class LeaveContext : DbContext
{
    public LeaveContext()
    {
    }

    public LeaveContext(DbContextOptions<LeaveContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LeaveTable> LeaveTables { get; set; }

    public virtual DbSet<LeaveTypewiseLeave> LeaveTypewiseLeaves { get; set; }

    
}
