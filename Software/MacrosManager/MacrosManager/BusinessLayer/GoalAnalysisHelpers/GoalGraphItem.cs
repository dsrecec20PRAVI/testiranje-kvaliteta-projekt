using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.GoalAnalysisHelpers
{
    /// <summary>
    ///  Used for graphing logs, amount being the y value, and dateTime being the x value. (vdraganic21)
    /// </summary>
    public class GoalGraphItem
    {
        public decimal amount { get; set; }
        public DateTime dateTime { get; set; }

        public GoalGraphItem(decimal amount, DateTime dateTime)
        {
            this.amount = amount;
            this.dateTime = dateTime;
        }
    }
}
