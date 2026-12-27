using DomainModel.EF;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public partial class AirDB : DbContext
    {
        public AirDB() : base("name=AirDB") { }
        public AirDB(string connectionString) : base(connectionString) { }

        public virtual DbSet<aircraft_types> aircraft_types { get; set; }
        public virtual DbSet<aircrafts> aircrafts { get; set; }
        public virtual DbSet<airports> airports { get; set; }
        public virtual DbSet<flights> flights { get; set; }
        public virtual DbSet<passengers> passengers { get; set; }
        public virtual DbSet<seats> seats { get; set; }
        public virtual DbSet<tickets> tickets { get; set; }
        public virtual DbSet<users> users { get; set; }
        public virtual DbSet<seat_locks> seat_locks { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<aircraft_types>()
                .HasMany(e => e.aircrafts)
                .WithRequired(e => e.aircraft_types)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<aircraft_types>()
                .HasMany(e => e.seats)
                .WithRequired(e => e.aircraft_types)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<aircrafts>()
                .HasMany(e => e.flights)
                .WithRequired(e => e.aircrafts)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<airports>()
                .HasMany(e => e.flights)
                .WithRequired(e => e.airports)
                .HasForeignKey(e => e.id_arrival_airport)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<airports>()
                .HasMany(e => e.flights1)
                .WithRequired(e => e.airports1)
                .HasForeignKey(e => e.id_departure_airport)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<flights>()
                .Property(e => e.base_price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<flights>()
                .HasMany(e => e.tickets)
                .WithRequired(e => e.flights)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<passengers>()
                .HasMany(e => e.tickets)
                .WithRequired(e => e.passengers)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<seats>()
                .Property(e => e.extra_fee)
                .HasPrecision(10, 2);

            modelBuilder.Entity<seats>()
                .HasMany(e => e.tickets)
                .WithRequired(e => e.seats)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tickets>()
                .Property(e => e.final_price)
                .HasPrecision(10, 2);
        }
    }
}
