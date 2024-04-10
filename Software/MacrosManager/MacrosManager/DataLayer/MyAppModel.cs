using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace DataLayer {
    public partial class MyAppModel : DbContext {
        public MyAppModel()
            : base("name=MyAppModel") {
        }

        public virtual DbSet<Biometric> Biometrics { get; set; }
        public virtual DbSet<BiometricsGoal> BiometricsGoals { get; set; }
        public virtual DbSet<BiometricsLog> BiometricsLogs { get; set; }
        public virtual DbSet<Food> Foods { get; set; }
        public virtual DbSet<GoalExpectation> GoalExpectations { get; set; }
        public virtual DbSet<IntakeGoal> IntakeGoals { get; set; }
        public virtual DbSet<IntakeLog> IntakeLogs { get; set; }
        public virtual DbSet<IntakeType> IntakeTypes { get; set; }
        public virtual DbSet<MeasuringUnit> MeasuringUnits { get; set; }
        public virtual DbSet<NutrientFoodAssociation> NutrientFoodAssociations { get; set; }
        public virtual DbSet<TrackedItem> TrackedItems { get; set; }
        public virtual DbSet<UserFavorite> UserFavorites { get; set; }
        public virtual DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder) {
            modelBuilder.Entity<Biometric>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<Biometric>()
                .Property(e => e.description)
                .IsUnicode(false);

            modelBuilder.Entity<Biometric>()
                .HasMany(e => e.BiometricsGoals)
                .WithRequired(e => e.Biometric)
                .HasForeignKey(e => e.idBiometrics);

            modelBuilder.Entity<Biometric>()
                .HasMany(e => e.BiometricsLogs)
                .WithRequired(e => e.Biometric)
                .HasForeignKey(e => e.idBiometrics);

            modelBuilder.Entity<BiometricsLog>()
                .Property(e => e.value)
                .HasPrecision(18, 4);

            modelBuilder.Entity<Food>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<Food>()
                .Property(e => e.description)
                .IsUnicode(false);

            modelBuilder.Entity<Food>()
                .HasMany(e => e.IntakeLogs)
                .WithOptional(e => e.Food)
                .HasForeignKey(e => e.idFood)
                .WillCascadeOnDelete();

            modelBuilder.Entity<Food>()
                .HasMany(e => e.NutrientFoodAssociations)
                .WithRequired(e => e.Food)
                .HasForeignKey(e => e.idFood);

            modelBuilder.Entity<GoalExpectation>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<GoalExpectation>()
                .Property(e => e.description)
                .IsUnicode(false);

            modelBuilder.Entity<GoalExpectation>()
                .HasMany(e => e.BiometricsGoals)
                .WithRequired(e => e.GoalExpectation)
                .HasForeignKey(e => e.idGoal);

            modelBuilder.Entity<GoalExpectation>()
                .HasMany(e => e.IntakeGoals)
                .WithRequired(e => e.GoalExpectation)
                .HasForeignKey(e => e.idGoalExpectation);

            modelBuilder.Entity<IntakeGoal>()
                .Property(e => e.amount)
                .HasPrecision(10, 3);

            modelBuilder.Entity<IntakeLog>()
                .Property(e => e.amount)
                .HasPrecision(18, 3);

            modelBuilder.Entity<IntakeType>()
                .Property(e => e.type)
                .IsUnicode(false);

            modelBuilder.Entity<IntakeType>()
                .HasMany(e => e.IntakeLogs)
                .WithRequired(e => e.IntakeType)
                .HasForeignKey(e => e.idIntakeType);

            modelBuilder.Entity<MeasuringUnit>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<MeasuringUnit>()
                .Property(e => e.abbreviation)
                .IsUnicode(false);

            modelBuilder.Entity<MeasuringUnit>()
                .HasMany(e => e.Biometrics)
                .WithRequired(e => e.MeasuringUnit)
                .HasForeignKey(e => e.idMeasuringUnit);

            modelBuilder.Entity<MeasuringUnit>()
                .HasMany(e => e.TrackedItems)
                .WithRequired(e => e.MeasuringUnit)
                .HasForeignKey(e => e.idMeasuringUnit);

            modelBuilder.Entity<NutrientFoodAssociation>()
                .Property(e => e.amount)
                .HasPrecision(18, 3);

            modelBuilder.Entity<TrackedItem>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<TrackedItem>()
                .HasMany(e => e.IntakeGoals)
                .WithRequired(e => e.TrackedItem)
                .HasForeignKey(e => e.idTrackedItem);

            modelBuilder.Entity<TrackedItem>()
                .HasMany(e => e.IntakeLogs)
                .WithOptional(e => e.TrackedItem)
                .HasForeignKey(e => e.idTrackedItem)
                .WillCascadeOnDelete();

            modelBuilder.Entity<TrackedItem>()
                .HasMany(e => e.NutrientFoodAssociations)
                .WithRequired(e => e.TrackedItem)
                .HasForeignKey(e => e.idTrackedItem);

            modelBuilder.Entity<User>()
                .Property(e => e.username)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.email)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.password)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.lastname)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .HasMany(e => e.BiometricsGoals)
                .WithRequired(e => e.User)
                .HasForeignKey(e => e.idUser);

            modelBuilder.Entity<User>()
                .HasMany(e => e.BiometricsLogs)
                .WithRequired(e => e.User)
                .HasForeignKey(e => e.idUser);

            modelBuilder.Entity<User>()
                .HasMany(e => e.IntakeGoals)
                .WithRequired(e => e.User)
                .HasForeignKey(e => e.idUser);

            modelBuilder.Entity<User>()
                .HasMany(e => e.IntakeLogs)
                .WithRequired(e => e.User)
                .HasForeignKey(e => e.idUser);
        }
    }
}
