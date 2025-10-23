using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RestaurantChain.Infrastructure.EFCore.Models;

namespace RestaurantChain.Infrastructure.EFCore;

public partial class SvcDbContext : DbContext
{
    public SvcDbContext()
    {
    }

    public SvcDbContext(DbContextOptions<SvcDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ApplicationsForDistribution> ApplicationsForDistributions { get; set; }

    public virtual DbSet<AvailibilityInRestaurant> AvailibilityInRestaurants { get; set; }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<Dish> Dishes { get; set; }

    public virtual DbSet<GroupsOfDish> GroupsOfDishes { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Nomenclature> Nomenclatures { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Restaurant> Restaurants { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RoleRight> RoleRights { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<Street> Streets { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Supply> Supplies { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("server=localhost;database=restaurant_chain;userid=postgres;password=228420;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<ApplicationsForDistribution>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("applications_for_distribution_pkey");

            entity.ToTable("applications_for_distribution");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('applicationfordistribution_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.ApplicationDate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("application_date");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RestaurantId).HasColumnName("restaurant_id");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");

            entity.HasOne(d => d.Product).WithMany(p => p.ApplicationsForDistributions)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("applications_for_distribution_product_id_fkey");

            entity.HasOne(d => d.Restaurant).WithMany(p => p.ApplicationsForDistributions)
                .HasForeignKey(d => d.RestaurantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("applications_for_distribution_restaurant_id_fkey");

            entity.HasOne(d => d.Unit).WithMany(p => p.ApplicationsForDistributions)
                .HasForeignKey(d => d.UnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("applications_for_distribution_unit_id_fkey");
        });

        modelBuilder.Entity<AvailibilityInRestaurant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("availibility_in_restaurant_pkey");

            entity.ToTable("availibility_in_restaurant");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('availibilityinrestaurant_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Price)
                .HasPrecision(7, 2)
                .HasColumnName("price");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RestaurantId).HasColumnName("restaurant_id");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");

            entity.HasOne(d => d.Product).WithMany(p => p.AvailibilityInRestaurants)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("availibility_in_restaurant_product_id_fkey");

            entity.HasOne(d => d.Restaurant).WithMany(p => p.AvailibilityInRestaurants)
                .HasForeignKey(d => d.RestaurantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("availibility_in_restaurant_restaurant_id_fkey");

            entity.HasOne(d => d.Unit).WithMany(p => p.AvailibilityInRestaurants)
                .HasForeignKey(d => d.UnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("availibility_in_restaurant_unit_id_fkey");
        });

        modelBuilder.Entity<Bank>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("banks_pkey");

            entity.ToTable("banks");

            entity.HasIndex(e => e.BankName, "banks_bank_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BankName)
                .HasMaxLength(20)
                .HasColumnName("bank_name");
        });

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("dishes_pkey");

            entity.ToTable("dishes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DishName)
                .HasMaxLength(32)
                .HasColumnName("dish_name");
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");

            entity.HasOne(d => d.Group).WithMany(p => p.Dishes)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("dishes_group_id_fkey");
        });

        modelBuilder.Entity<GroupsOfDish>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("groups_of_dishes_pkey");

            entity.ToTable("groups_of_dishes");

            entity.HasIndex(e => e.GroupName, "groups_of_dishes_group_name_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('groupsofdishes_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.GroupName)
                .HasMaxLength(32)
                .HasColumnName("group_name");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("menu_pkey");

            entity.ToTable("menu");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.DllName)
                .HasMaxLength(32)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("dll_name");
            entity.Property(e => e.IsMain)
                .HasDefaultValue(false)
                .HasColumnName("is_main");
            entity.Property(e => e.ItemName)
                .HasMaxLength(32)
                .HasColumnName("item_name");
            entity.Property(e => e.MethodName)
                .HasMaxLength(32)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("method_name");
            entity.Property(e => e.OrderNum)
                .HasDefaultValue(0)
                .HasColumnName("order_num");
            entity.Property(e => e.ParentId)
                .HasDefaultValue(0)
                .HasColumnName("parent_id");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("menu_parent_id_fkey");
        });

        modelBuilder.Entity<Nomenclature>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("nomenclature_pkey");

            entity.ToTable("nomenclature");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DishId).HasColumnName("dish_id");
            entity.Property(e => e.RestaurantId).HasColumnName("restaurant_id");

            entity.HasOne(d => d.Dish).WithMany(p => p.Nomenclatures)
                .HasForeignKey(d => d.DishId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("nomenclature_dish_id_fkey");

            entity.HasOne(d => d.Restaurant).WithMany(p => p.Nomenclatures)
                .HasForeignKey(d => d.RestaurantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("nomenclature_restaurant_id_fkey");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("products_pkey");

            entity.ToTable("products");

            entity.HasIndex(e => e.ProductName, "products_product_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.ProductName)
                .HasMaxLength(32)
                .HasColumnName("product_name");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");

            entity.HasOne(d => d.Unit).WithMany(p => p.Products)
                .HasForeignKey(d => d.UnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_unit_id_fkey");
        });

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("restaurant_pkey");

            entity.ToTable("restaurants");

            entity.HasIndex(e => e.PhoneNumber, "restaurant_phone_number_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('restaurant_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.DirectorLastName)
                .HasMaxLength(32)
                .HasColumnName("director_last_name");
            entity.Property(e => e.DirectorName)
                .HasMaxLength(32)
                .HasColumnName("director_name");
            entity.Property(e => e.DirectorSurname)
                .HasMaxLength(32)
                .HasColumnName("director_surname");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(11)
                .IsFixedLength()
                .HasColumnName("phone_number");
            entity.Property(e => e.RestaurantName)
                .HasMaxLength(32)
                .HasColumnName("restaurant_name");
            entity.Property(e => e.StreetId).HasColumnName("street_id");

            entity.HasOne(d => d.Street).WithMany(p => p.Restaurants)
                .HasForeignKey(d => d.StreetId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("restaurant_street_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(32)
                .HasColumnName("name");
        });

        modelBuilder.Entity<RoleRight>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("role_rights_pkey");

            entity.ToTable("role_rights");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.D)
                .HasDefaultValue(false)
                .HasColumnName("d");
            entity.Property(e => e.E)
                .HasDefaultValue(false)
                .HasColumnName("e");
            entity.Property(e => e.MenuId).HasColumnName("menu_id");
            entity.Property(e => e.R)
                .HasDefaultValue(false)
                .HasColumnName("r");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.W)
                .HasDefaultValue(false)
                .HasColumnName("w");

            entity.HasOne(d => d.Menu).WithMany(p => p.RoleRights)
                .HasForeignKey(d => d.MenuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_role_rights_menu");

            entity.HasOne(d => d.Role).WithMany(p => p.RoleRights)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_role_rights_role");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sales_pkey");

            entity.ToTable("sales");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DishId).HasColumnName("dish_id");
            entity.Property(e => e.Price)
                .HasPrecision(7, 2)
                .HasColumnName("price");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RestaurantId).HasColumnName("restaurant_id");
            entity.Property(e => e.SaleDate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("sale_date");

            entity.HasOne(d => d.Dish).WithMany(p => p.Sales)
                .HasForeignKey(d => d.DishId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_dish_id_fkey");

            entity.HasOne(d => d.Restaurant).WithMany(p => p.Sales)
                .HasForeignKey(d => d.RestaurantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_restaurant_id_fkey");
        });

        modelBuilder.Entity<Street>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("streets_pkey");

            entity.ToTable("streets");

            entity.HasIndex(e => e.StreetName, "streets_street_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StreetName)
                .HasMaxLength(64)
                .HasColumnName("street_name");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("suppliers_pkey");

            entity.ToTable("suppliers");

            entity.HasIndex(e => e.CurrentAccount, "suppliers_current_account_key").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "suppliers_phone_number_key").IsUnique();

            entity.HasIndex(e => e.SupplierName, "suppliers_supplier_name_key").IsUnique();

            entity.HasIndex(e => e.Tin, "suppliers_tin_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.CurrentAccount)
                .HasMaxLength(20)
                .IsFixedLength()
                .HasColumnName("current_account");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(11)
                .IsFixedLength()
                .HasColumnName("phone_number");
            entity.Property(e => e.StreetId).HasColumnName("street_id");
            entity.Property(e => e.SupervisorLastName)
                .HasMaxLength(32)
                .HasColumnName("supervisor_last_name");
            entity.Property(e => e.SupervisorName)
                .HasMaxLength(32)
                .HasColumnName("supervisor_name");
            entity.Property(e => e.SupervisorSurname)
                .HasMaxLength(32)
                .HasColumnName("supervisor_surname");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(32)
                .HasColumnName("supplier_name");
            entity.Property(e => e.Tin)
                .HasMaxLength(12)
                .IsFixedLength()
                .HasColumnName("tin");

            entity.HasOne(d => d.Bank).WithMany(p => p.Suppliers)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("suppliers_bank_id_fkey");

            entity.HasOne(d => d.Street).WithMany(p => p.Suppliers)
                .HasForeignKey(d => d.StreetId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("suppliers_street_id_fkey");
        });

        modelBuilder.Entity<Supply>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("supplies_pkey");

            entity.ToTable("supplies");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Price)
                .HasPrecision(7, 2)
                .HasColumnName("price");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.SupplyDate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("supply_date");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");

            entity.HasOne(d => d.Product).WithMany(p => p.Supplies)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplies_product_id_fkey");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Supplies)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplies_supplier_id_fkey");

            entity.HasOne(d => d.Unit).WithMany(p => p.Supplies)
                .HasForeignKey(d => d.UnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplies_unit_id_fkey");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("unit_pkey");

            entity.ToTable("units");

            entity.HasIndex(e => e.UnitName, "unit_unit_name_key").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('unit_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.UnitName)
                .HasMaxLength(16)
                .HasColumnName("unit_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Login, "users_login_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.JobTitle)
                .HasMaxLength(50)
                .HasColumnName("job_title");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.Login)
                .HasMaxLength(32)
                .HasColumnName("login");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(50)
                .HasColumnName("middle_name");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_users_roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
