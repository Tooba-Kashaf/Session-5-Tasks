using Microsoft.EntityFrameworkCore;
using ParkingManagement.Models;

namespace ParkingManagement.Data{
    public class ParkingDbContext: DbContext{
        public ParkingDbContext(DbContextOptions<ParkingDbContext> options): base(options){}

        // The 5 DbSets — one per entity (the base type for the two TPH hierarchies).
        public DbSet<Vehicle> Vehicles {get;set;}
        public DbSet<ParkingSpot> ParkingSpots {get;set;}
        public DbSet<ParkingTicket> ParkingTickets {get;set;}
        public DbSet<ParkingLot> ParkingLots {get;set;}
        public DbSet<Floor> Floors {get;set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder){
            base.OnModelCreating(modelBuilder);

            // ---------- TPH inheritance: Vehicle ----------
            // All three vehicle types live in ONE "Vehicles" table, distinguished
            // by a "VehicleType" discriminator column.
            modelBuilder.Entity<Vehicle>(entity =>
            {
                // Size is computed per subclass (get-only, no backing field), so it
                // must NOT be mapped to a column — the discriminator already tells
                // us the concrete type.
                entity.Ignore(v => v.Size);

                entity.HasDiscriminator<string>("VehicleType")
                      .HasValue<MotorCycle>("MotorCycle")
                      .HasValue<Car>("Car")
                      .HasValue<Truck>("Truck");

                entity.Property(v => v.LicensePlate).HasMaxLength(20);
            });

            // ---------- TPH inheritance: ParkingSpot ----------
            // All three spot types in ONE "ParkingSpots" table, with a "SpotType"
            // discriminator. (IsOccupied has a private setter — EF maps it fine.)
            modelBuilder.Entity<ParkingSpot>(entity =>
            {
                entity.HasDiscriminator<string>("SpotType")
                      .HasValue<Compact>("Compact")
                      .HasValue<Large>("Large")
                      .HasValue<Handicapped>("Handicapped");
            });

            // ---------- Relationships ----------

            // ParkingLot (1) -> Floors (many). Floor has ParkingLotId but no
            // back-navigation, so WithMany points at ParkingLot.Floors.
            modelBuilder.Entity<Floor>()
                .HasOne<ParkingLot>()
                .WithMany(lot => lot.Floors)
                .HasForeignKey(floor => floor.ParkingLotId)
                .OnDelete(DeleteBehavior.Cascade);

            // Floor (1) -> ParkingSpots (many).
            modelBuilder.Entity<ParkingSpot>()
                .HasOne<Floor>()
                .WithMany(floor => floor.ParkingSpots)
                .HasForeignKey(spot => spot.FloorId)
                .OnDelete(DeleteBehavior.Cascade);

            // Vehicle (1) -> Tickets (many). One vehicle parks many times.
            modelBuilder.Entity<ParkingTicket>()
                .HasOne(ticket => ticket.Vehicle)
                .WithMany(vehicle => vehicle.Tickets)
                .HasForeignKey(ticket => ticket.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            // ParkingSpot (1) -> Tickets (many over time). No Tickets nav on the
            // spot, so WithMany() is empty. Restrict avoids multiple cascade paths
            // into the tickets table (MySQL rejects those).
            modelBuilder.Entity<ParkingTicket>()
                .HasOne(ticket => ticket.ParkingSpot)
                .WithMany()
                .HasForeignKey(ticket => ticket.ParkingSpotId)
                .OnDelete(DeleteBehavior.Restrict);

            // Money: give Fee a sensible SQL precision instead of the default.
            modelBuilder.Entity<ParkingTicket>()
                .Property(ticket => ticket.Fee)
                .HasPrecision(10, 2);

            
            modelBuilder.Entity<ParkingLot>().HasData(
                new ParkingLot{Id=1, Name="Lot A", Address="Downtown"}
            );

            modelBuilder.Entity<Floor>().HasData(
                new Floor{Id=1, FloorNumber=1, ParkingLotId=1},
                new Floor{Id=2, FloorNumber=2, ParkingLotId=1}
            );

            modelBuilder.Entity<Compact>().HasData(
                new Compact{Id=1, SpotNumber=1, FloorId=1},
                new Compact{Id=2, SpotNumber=2, FloorId=1},
                new Compact{Id=3, SpotNumber=3, FloorId=1},
                new Compact{Id=4, SpotNumber=4, FloorId=1},
                new Compact{Id=11, SpotNumber=1, FloorId=2},
                new Compact{Id=12, SpotNumber=2, FloorId=2},
                new Compact{Id=13, SpotNumber=3, FloorId=2},
                new Compact{Id=14, SpotNumber=4, FloorId=2}
            );
            modelBuilder.Entity<Handicapped>().HasData(
                new Handicapped{Id=5, SpotNumber=5, FloorId=1},
                new Handicapped{Id=6, SpotNumber=6, FloorId=1},
                new Handicapped{Id=7, SpotNumber=7, FloorId=1},
                new Handicapped{Id=15, SpotNumber=5, FloorId=2},
                new Handicapped{Id=16, SpotNumber=6, FloorId=2},
                new Handicapped{Id=17, SpotNumber=7, FloorId=2}
            
            );  
            modelBuilder.Entity<Large>().HasData(
                new Large{Id=8, SpotNumber=8, FloorId=1},
                new Large{Id=9, SpotNumber=9, FloorId=1},
                new Large{Id=10, SpotNumber=10, FloorId=1},
                new Large{Id=18, SpotNumber=8, FloorId=2},
                new Large{Id=19, SpotNumber=9, FloorId=2},
                new Large{Id=20, SpotNumber=10, FloorId=2}
            );

            modelBuilder.Entity<Car>().HasData(
                new Car{Id=1, LicensePlate="ABC123"},
                new Car{Id=4, LicensePlate="DEF456"},
                new Car{Id=7, LicensePlate="MNO345"}
            );

            modelBuilder.Entity<MotorCycle>().HasData(
                new MotorCycle{Id=2, LicensePlate="XYZ789"},
                new MotorCycle{Id=5, LicensePlate="GHI789"},
                new MotorCycle{Id=8, LicensePlate="PQR678"}
            );

            modelBuilder.Entity<Truck>().HasData(
                new Truck{Id=3, LicensePlate="LMN456"},
                new Truck{Id=6, LicensePlate="JKL012"},
                new Truck{Id=9, LicensePlate="STU901"}
            );

           
        }
    }
}
