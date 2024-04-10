namespace DataLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class BiometricsGoal
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public int idGoal { get; set; }

        public int idUser { get; set; }

        public int idBiometrics { get; set; }

        public bool isActive { get; set; }
        public int endAmount { get; set; } //Modified

        [Column(TypeName = "date")]
        public DateTime completionDate { get; set; }
        [Column(TypeName = "date")]
        public DateTime startingnDate { get; set; } //Modified

        public virtual Biometric Biometric { get; set; }

        public virtual GoalExpectation GoalExpectation { get; set; }

        public virtual User User { get; set; }
    }
}
