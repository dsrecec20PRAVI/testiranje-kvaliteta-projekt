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
        private readonly Plot plot;
        private readonly List<GoalGraphItem> data;
        private DateTime[] dataX;
        private double[] dataY;
        private List<Tick> ticks;

        public GraphDrawer(Plot plot, List<GoalGraphItem> data)
        {
            if (plot == null)
                throw new ArgumentNullException(nameof(plot));
            this.plot = plot;

            if (data == null)
                throw new ArgumentNullException(nameof(data));
            this.data = data;

            InitializeData();
        }

        private void InitializeData()
        {
            GetXandYData();
            ticks = GetTicksFromDataX(dataX);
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

            plot.Add.Scatter(dataX, dataY);

            ConfigurePlotAxes();
        }

        private void ConfigurePlotAxes()
        {
            plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks.ToArray());
            plot.Axes.Margins(bottom: 0);

            double range = CalculateRange(dataY);
            double offset = CalculateOffset(range, 0.1);

            plot.Axes.SetLimitsY(dataY.Min() - offset, dataY.Max() + offset);
        }

        private double CalculateRange(double[] values)
        {
            return Math.Abs(values.Max() - values.Min());
        }

        private double CalculateOffset(double range, double percentage)
        {
            return range * percentage;
        }

        private void GetXandYData()
        {
            dataX = data.Select(item => item.dateTime).ToArray();
            dataY = data.Select(item => (double)item.amount).ToArray();
        }

        private List<Tick> GetTicksFromDataX(DateTime[] dataX)
        {
            ticks = new List<Tick>();
            
            for (int i = 0; i < dataX.Length; i++)
            {
                ticks.Add(new Tick(i, dataX[i].ToString()));
            }

            return ticks;
        }
    }
}
