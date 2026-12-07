using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UploadFiles.Models;

public partial class FileStoreContext : DbContext
{
    public FileStoreContext()
    {
    }

    public FileStoreContext(DbContextOptions<FileStoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<File> Files { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=localhost;database=FileStore;username=root;password=password");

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
