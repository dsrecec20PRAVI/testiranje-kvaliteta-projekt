using BusinessLayer.GoalAnalysisHelpers;
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayerWPF.GraphingHelpers
{
    /// <summary>
    /// Provides static methods to draw various types of plots using ScottPlot library. (vdraganic21)
    /// </summary>
    public static class GraphDrawer
    {
        /// <summary>
        /// Draws a scatter plot on the specified ScottPlot.Plot with the given data.
        /// </summary>
        /// <param name="plot">The ScottPlot.Plot instance to draw the scatter plot on.</param>
        /// <param name="data">The list of GoalGraphItem containing data points for the scatter plot.</param>
        public static void DrawScatterPlot(Plot plot, List<GoalGraphItem> data)
        {
            if (plot == null)
                throw new ArgumentNullException(nameof(plot));

            if (data == null)
                return;

            if (data.Count == 0)
                return;

            DateTime[] dataX = data.Select(item => item.dateTime).ToArray();
            double[] dataY = data.Select(item => (double)item.amount).ToArray();

            plot.Add.Scatter(dataX, dataY);

            List<Tick> ticks = GetTicksFromDataX(dataX);

            plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks.ToArray());
            plot.Axes.Margins(bottom: 0);
            plot.Axes.SetLimitsY(dataY.Min() - dataY.Min(), dataY.Max() + 15);
        }

        private static List<Tick> GetTicksFromDataX(DateTime[] dataX)
        {
            List<Tick> ticks = new List<Tick>();
            
            for (int i = 0; i < dataX.Length; i++)
            {
                ticks.Add(new Tick(i, dataX[i].ToString()));
            }

            return ticks;
        }
    }
}
