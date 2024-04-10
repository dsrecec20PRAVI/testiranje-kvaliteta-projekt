namespace DataLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class BiometricsLog
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        [Column(TypeName = "date")]
        public DateTime date { get; set; }

        public decimal value { get; set; }

        public int idUser { get; set; }

        public int idBiometrics { get; set; }

        public virtual Biometric Biometric { get; set; }

        public virtual User User { get; set; }
    }
}
