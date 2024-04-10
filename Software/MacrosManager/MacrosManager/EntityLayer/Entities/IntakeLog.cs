namespace DataLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    public partial class IntakeLog
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public DateTime intakeTime { get; set; }

        public decimal amount { get; set; }

        public int? idTrackedItem { get; set; }

        public int? idFood { get; set; }

        public int idUser { get; set; }

        public int idIntakeType { get; set; }

        public virtual Food Food { get; set; }

        public virtual IntakeType IntakeType { get; set; }

        public virtual TrackedItem TrackedItem { get; set; }

        public virtual User User { get; set; }
    }
}
