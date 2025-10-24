using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace WEB_SHOW_LED.Models.Entities
{
    public partial class DataledContext : DbContext
    {
        public DataledContext()
        {
        }

        public DataledContext(DbContextOptions<DataledContext> options)
            : base(options)
        {
        }

        public virtual DbSet<DataNow> DataNows { get; set; } = null!;
        public virtual DbSet<Dmalarm> Dmalarms { get; set; } = null!;
        public virtual DbSet<ListLed> ListLeds { get; set; } = null!;
        public virtual DbSet<ListRoom> ListRooms { get; set; } = null!;
        public virtual DbSet<Option> Options { get; set; } = null!;
        public virtual DbSet<StatusPlc> StatusPlcs { get; set; } = null!;
        public virtual DbSet<ToalDataBk> ToalDataBks { get; set; } = null!;
        public virtual DbSet<ToalDatum> ToalData { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Data Source=.\\BAA;Initial Catalog=Dataled;Persist Security Info=True;User ID=sa;Password=Baoanjsc.com.vn@96");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DataNow>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Data_Now");

                entity.Property(e => e.Alarm).HasColumnName("alarm");

                entity.Property(e => e.IdLed).HasColumnName("id_led");

                entity.Property(e => e.Time0).HasColumnType("datetime");
            });

            modelBuilder.Entity<Dmalarm>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("dmalarm");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Ten)
                    .HasMaxLength(512)
                    .HasColumnName("ten");
            });

            modelBuilder.Entity<ListLed>(entity =>
            {
                entity.HasKey(e => e.IdLed);

                entity.ToTable("List_Led");

                entity.Property(e => e.IdLed)
                    .ValueGeneratedNever()
                    .HasColumnName("id_led");

                entity.Property(e => e.Change).HasColumnName("change");

                entity.Property(e => e.DeltaH).HasColumnName("deltaH");

                entity.Property(e => e.DeltaT).HasColumnName("deltaT");

                entity.Property(e => e.Enstatus).HasColumnName("enstatus");

                entity.Property(e => e.IdRoom).HasColumnName("id_room");

                entity.Property(e => e.MaxHumi).HasColumnName("max_humi");

                entity.Property(e => e.MaxTemp).HasColumnName("max_temp");

                entity.Property(e => e.MinHumi).HasColumnName("min_humi");

                entity.Property(e => e.MinTemp).HasColumnName("min_temp");

                entity.Property(e => e.NameLed)
                    .HasMaxLength(100)
                    .HasColumnName("name_led");

                entity.Property(e => e.Note)
                    .HasColumnType("text")
                    .HasColumnName("note");

                entity.Property(e => e.OffsetHumi).HasColumnName("offset_humi");

                entity.Property(e => e.OffsetTemp).HasColumnName("offset_temp");

                entity.Property(e => e.Timeoff).HasColumnName("timeoff");
            });

            modelBuilder.Entity<ListRoom>(entity =>
            {
                entity.HasKey(e => e.IdRoom);

                entity.ToTable("List_Room");

                entity.Property(e => e.IdRoom)
                    .ValueGeneratedNever()
                    .HasColumnName("id_room");

                entity.Property(e => e.Floor).HasColumnName("floor");

                entity.Property(e => e.ListUser)
                    .HasMaxLength(512)
                    .HasColumnName("list_user");

                entity.Property(e => e.NameRoom)
                    .HasMaxLength(512)
                    .HasColumnName("name_room");

                entity.Property(e => e.Note)
                    .HasColumnType("text")
                    .HasColumnName("note");
            });

            modelBuilder.Entity<Option>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("options");

                entity.Property(e => e.Cname)
                    .HasMaxLength(50)
                    .HasColumnName("cname");

                entity.Property(e => e.ValueOtp)
                    .HasMaxLength(50)
                    .HasColumnName("value_otp");
            });

            modelBuilder.Entity<StatusPlc>(entity =>
            {
                entity.HasKey(e => e.IdPlc);

                entity.ToTable("Status_plc");

                entity.Property(e => e.IdPlc)
                    .ValueGeneratedNever()
                    .HasColumnName("id_plc");

                entity.Property(e => e.Alarm).HasColumnName("alarm");

                entity.Property(e => e.ComBaud).HasMaxLength(50);

                entity.Property(e => e.NameCom).HasMaxLength(50);

                entity.Property(e => e.NamePlc)
                    .HasMaxLength(50)
                    .HasColumnName("name_plc");

                entity.Property(e => e.StatusNow).HasColumnName("status_now");
            });

            modelBuilder.Entity<ToalDataBk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ToalData_Bk");

                entity.Property(e => e.Alarm)
                    .HasMaxLength(10)
                    .HasColumnName("alarm");

                entity.Property(e => e.IdLed).HasColumnName("id_led");

                entity.Property(e => e.IdLog)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id_log");

                entity.Property(e => e.MaxHumi).HasColumnName("max_humi");

                entity.Property(e => e.MaxTemp).HasColumnName("max_temp");

                entity.Property(e => e.MinHumi).HasColumnName("min_humi");

                entity.Property(e => e.MinTemp).HasColumnName("min_temp");

                entity.Property(e => e.Note).HasColumnName("note");

                entity.Property(e => e.OldHumi).HasColumnName("old_humi");

                entity.Property(e => e.OldTemp).HasColumnName("old_Temp");

                entity.Property(e => e.Time0).HasColumnType("datetime");
            });

            modelBuilder.Entity<ToalDatum>(entity =>
            {
                entity.HasKey(e => e.IdLog)
                    .HasName("PK_DATASLEDDB");

                entity.Property(e => e.IdLog).HasColumnName("id_log");

                entity.Property(e => e.Alarm)
                    .HasMaxLength(10)
                    .HasColumnName("alarm");

                entity.Property(e => e.IdLed).HasColumnName("id_led");

                entity.Property(e => e.MaxHumi).HasColumnName("max_humi");

                entity.Property(e => e.MaxTemp).HasColumnName("max_temp");

                entity.Property(e => e.MinHumi).HasColumnName("min_humi");

                entity.Property(e => e.MinTemp).HasColumnName("min_temp");

                entity.Property(e => e.Note).HasColumnName("note");

                entity.Property(e => e.OldHumi).HasColumnName("old_humi");

                entity.Property(e => e.OldTemp).HasColumnName("old_Temp");

                entity.Property(e => e.Time0).HasColumnType("datetime");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
