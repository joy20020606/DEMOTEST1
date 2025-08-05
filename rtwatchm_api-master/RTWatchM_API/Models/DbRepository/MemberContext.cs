using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RTWatchM_API.Models.DbRepository;

public partial class MemberContext : DbContext
{
    public MemberContext(DbContextOptions<MemberContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<LineUser> LineUsers { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<RefreshTokensView> RefreshTokensViews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Id)
                .HasMaxLength(32)
                .HasComment("使用Account進行 MD5 Hash");
            entity.Property(e => e.Account1)
                .HasMaxLength(70)
                .HasComment("登入帳號 進行 AES256加密")
                .HasColumnName("Account");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Icon)
                .HasComment("大頭照Base64")
                .HasColumnType("mediumtext");
            entity.Property(e => e.Name)
                .HasMaxLength(70)
                .HasComment("使用者名稱 進行AES256加密");
            entity.Property(e => e.Password)
                .HasMaxLength(32)
                .HasComment("密碼 進行md5 加密");
            entity.Property(e => e.RoleId)
                .HasComment("角色代碼 0:User,1:Admin,2:Manage,3:Device")
                .HasColumnType("int(11)");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<LineUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable(tb => tb.HasComment("LINE 使用者資訊"));

            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .HasComment("LINE ID");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("加入時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(50)
                .HasComment("暱稱");
            entity.Property(e => e.PictureUrl)
                .HasMaxLength(500)
                .HasComment("大頭貼");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Id)
                .HasComment("流水號")
                .HasColumnType("int(11) unsigned");
            entity.Property(e => e.AccountId)
                .HasMaxLength(32)
                .HasComment("AccountId");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.ExpirationTimestamp)
                .HasComment("token截止時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.StartTimestamp)
                .HasComment("token開始時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Token)
                .HasMaxLength(38)
                .HasComment("UUID or php uniqid");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        modelBuilder.Entity<RefreshTokensView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RefreshTokensView");

            entity.Property(e => e.AccountId)
                .HasMaxLength(32)
                .HasComment("AccountId");
            entity.Property(e => e.CreateTimestamp)
                .HasComment("建立時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.ExpirationTimestamp)
                .HasComment("token截止時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Id)
                .HasComment("流水號")
                .HasColumnType("int(11) unsigned");
            entity.Property(e => e.IsEnabled).HasColumnType("int(1)");
            entity.Property(e => e.RoleId).HasColumnType("int(11)");
            entity.Property(e => e.StartTimestamp)
                .HasComment("token開始時間")
                .HasColumnType("bigint(20)");
            entity.Property(e => e.Token)
                .HasMaxLength(38)
                .HasComment("UUID or php uniqid");
            entity.Property(e => e.UpdateTimestamp)
                .HasComment("修改時間")
                .HasColumnType("bigint(20)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
