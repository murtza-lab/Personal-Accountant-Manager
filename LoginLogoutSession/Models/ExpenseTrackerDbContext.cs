using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LoginLogoutSession.Models;

public partial class ExpenseTrackerDbContext : DbContext
{
    public ExpenseTrackerDbContext()
    {
    }

    public ExpenseTrackerDbContext(DbContextOptions<ExpenseTrackerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BorrowPaidMoney> BorrowPaidMoneys { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Expense> Expenses { get; set; }

    public virtual DbSet<IncomeAxisBank> IncomeAxisBanks { get; set; }

    public virtual DbSet<SavingsJkbank> SavingsJkbanks { get; set; }

    public virtual DbSet<UserCredential> UserCredentials { get; set; }

 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BorrowPaidMoney>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Borrow_P__3214EC07A5879590");

            entity.ToTable("Borrow_PaidMoney");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.PersonName).HasMaxLength(100);
            entity.Property(e => e.TransactionType).HasMaxLength(10);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__19093A2B05DEB93A");

            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.HasKey(e => e.ExpenseId).HasName("PK__Expenses__1445CFD39EC4915E");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Category)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<IncomeAxisBank>(entity =>
        {
            entity.HasKey(e => e.IncomeId).HasName("PK__IncomeAx__60DFC60CE886124F");

            entity.ToTable("IncomeAxisBank");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.IncomeSource)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SavingsJkbank>(entity =>
        {
            entity.HasKey(e => e.SavingId).HasName("PK__SavingsJ__E3D384D9E8F3E406");

            entity.ToTable("SavingsJKBank");

            entity.Property(e => e.SavingId).HasColumnName("SavingID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IncomeSource)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserCredential>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.ConfirmPassword)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Occupation)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.UserId)
                .ValueGeneratedOnAdd()
                .HasColumnName("UserID");
            entity.Property(e => e.UserName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.UserPassword)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
