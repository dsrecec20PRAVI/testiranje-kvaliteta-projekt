namespace DataLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class IntakeGoal
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public int idTrackedItem { get; set; }

        public int idUser { get; set; }

        public decimal amount { get; set; }

        [Column(TypeName = "date")]
        public DateTime? intakeDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? endDate { get; set; } //Modified

        public int idGoalExpectation { get; set; }

        public virtual GoalExpectation GoalExpectation { get; set; }

        public virtual TrackedItem TrackedItem { get; set; }

        public virtual User User { get; set; }
    }
}
