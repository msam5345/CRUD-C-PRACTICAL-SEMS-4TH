using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using crud.Models;

namespace crud.Data;

public partial class WorkersContext : DbContext
{
    public WorkersContext()
    {
    }

    public WorkersContext(DbContextOptions<WorkersContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Worker> Workers { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__workers__3214EC07DF5B7757");

            entity.ToTable("workers");

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Post)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
