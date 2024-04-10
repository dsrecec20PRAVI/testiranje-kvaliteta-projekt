namespace DataLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class Biometric
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Biometric()
        {
            BiometricsGoals = new HashSet<BiometricsGoal>();
            BiometricsLogs = new HashSet<BiometricsLog>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        [Required]
        [StringLength(50)]
        public string name { get; set; }

        [StringLength(10)]
        public string color { get; set; } //Modified

        [Column(TypeName = "text")]
        public string description { get; set; }

        public int idMeasuringUnit { get; set; }

        public virtual MeasuringUnit MeasuringUnit { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BiometricsGoal> BiometricsGoals { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BiometricsLog> BiometricsLogs { get; set; }
    }
}
