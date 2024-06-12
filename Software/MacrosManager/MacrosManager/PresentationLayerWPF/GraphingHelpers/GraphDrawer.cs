using BusinessLayer.GoalAnalysisHelpers;
using ScottPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace PresentationLayerWPF.GraphingHelpers
{
    /// <summary>
    /// A helper class which helps draw plots using ScottPlot library. (vdraganic21)
    /// </summary>
    public class GraphDrawer
    {
        private Plot plot;
        private List<GoalGraphItem> data;
        private DateTime[] dataX;
        double[] dataY;

        public GraphDrawer(Plot plot, List<GoalGraphItem> data)
        {
            if (plot == null)
                throw new ArgumentNullException(nameof(plot));
            this.plot = plot;

            if (data == null)
                throw new ArgumentNullException(nameof(data));
            this.data = data;
        }

        /// <summary>
        /// Draws a scatter plot on the specified ScottPlot.Plot with the given data.
        /// </summary>
        /// <param name="plot">The ScottPlot.Plot instance to draw the scatter plot on.</param>
        /// <param name="data">The list of GoalGraphItem containing data points for the scatter plot.</param>
        public void DrawScatterPlot()
        {
            if (data.Count == 0)
                return;

            dataX = data.Select(item => item.dateTime).ToArray();
            dataY = data.Select(item => (double)item.amount).ToArray();

            plot.Add.Scatter(dataX, dataY);

            List<Tick> ticks = GetTicksFromDataX(dataX);

            plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks.ToArray());
            plot.Axes.Margins(bottom: 0);
            plot.Axes.SetLimitsY(dataY.Min() * 1.1, dataY.Max() * 1.1);
        }

        private List<Tick> GetTicksFromDataX(DateTime[] dataX)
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
