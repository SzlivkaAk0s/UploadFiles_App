using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UploadFiles.Models;

public partial class FileStoreContext : DbContext
{
    public FileStoreContext(DbContextOptions<FileStoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<File> Files { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<File>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("files", "FileStore");

            entity.Property(e => e.ContenType).HasColumnType("text");
            entity.Property(e => e.FileName).HasColumnType("text");
            entity.Property(e => e.RegTime).HasColumnType("timestamp");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
