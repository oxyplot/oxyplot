// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HeatMapSeriesTests.cs" company="OxyPlot">
//   Copyright (c) 2014 OxyPlot contributors
// </copyright>
// <summary>
//   Tests the <see cref="HeatMapSeries" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace OxyPlot.Tests
{
    using NUnit.Framework;
    using OxyPlot.Axes;
    using OxyPlot.Series;

    /// <summary>
    /// Contains the unit tests for the <see cref="HeatMapSeries"/> class.
    /// </summary>
    [TestFixture]
    public class HeatMapSeriesTests
    {
        /// <summary>
        /// Renders a heat map with the specified data, coordinates and render method.
        /// </summary>
        private static PlotModel RenderHeatMap(double[,] data, double x0, double x1, double y0, double y1, HeatMapRenderMethod renderMethod, HeatMapCoordinateDefinition coordinateDefinition)
        {
            var model = new PlotModel();
            model.Axes.Add(new LinearColorAxis { Position = AxisPosition.Right });
            model.Series.Add(new HeatMapSeries
            {
                X0 = x0,
                X1 = x1,
                Y0 = y0,
                Y1 = y1,
                Data = data,
                RenderMethod = renderMethod,
                CoordinateDefinition = coordinateDefinition,
            });

            ((IPlotModel)model).UpdateAndRenderToNull(400, 300);
            return model;
        }

        /// <summary>
        /// Tests that a heat map with a single row or column can be rendered, for every combination of render method and coordinate definition.
        /// </summary>
        /// <param name="m">The number of elements along the x-axis.</param>
        /// <param name="n">The number of elements along the y-axis.</param>
        /// <param name="renderMethod">The render method.</param>
        /// <param name="coordinateDefinition">The coordinate definition.</param>
        [Test]
        public void Render_SingleRowOrColumn_DoesNotThrow(
            [Values(1, 4)] int m,
            [Values(1, 4)] int n,
            [Values] HeatMapRenderMethod renderMethod,
            [Values] HeatMapCoordinateDefinition coordinateDefinition)
        {
            if (m > 1 && n > 1)
            {
                Assert.Ignore("Not a single row or column.");
            }

            var data = new double[m, n];
            for (var i = 0; i < m; i++)
            {
                for (var j = 0; j < n; j++)
                {
                    data[i, j] = i + j;
                }
            }

            Assert.DoesNotThrow(() => RenderHeatMap(data, 0, m - 1, 0, n - 1, renderMethod, coordinateDefinition));
        }

        /// <summary>
        /// Tests that the labels of a heat map with a single row or column are drawn at finite positions.
        /// </summary>
        [Test]
        public void Render_SingleColumnWithLabels_DrawsLabelsAtFinitePositions()
        {
            var model = new PlotModel();
            model.Axes.Add(new LinearColorAxis { Position = AxisPosition.Right });
            model.Series.Add(new HeatMapSeries { X0 = 0, X1 = 0, Y0 = 0, Y1 = 2, Data = new double[1, 3], LabelFontSize = 0.2 });

            var rc = new TextRecordingRenderContext();
            var plot = (IPlotModel)model;
            plot.Update(true);
            plot.Render(rc, new OxyRect(0, 0, 400, 300));

            Assert.That(rc.TextPositions.Count, Is.GreaterThanOrEqualTo(3));
            foreach (var position in rc.TextPositions)
            {
                Assert.That(double.IsNaN(position.X) || double.IsInfinity(position.X) || double.IsNaN(position.Y) || double.IsInfinity(position.Y), Is.False);
            }
        }

        /// <summary>
        /// Tests that the tracker of a heat map with a single column finds the only column.
        /// </summary>
        [Test]
        public void GetNearestPoint_SingleColumn_ReturnsFirstColumn()
        {
            var model = RenderHeatMap(new double[1, 3], 0, 0, 0, 2, HeatMapRenderMethod.Bitmap, HeatMapCoordinateDefinition.Edge);
            var series = (HeatMapSeries)model.Series[0];

            var hit = series.GetNearestPoint(series.Transform(0, 1), false);

            Assert.That(hit, Is.Not.Null);
            Assert.That(hit.DataPoint.X, Is.EqualTo(0));
            Assert.That(hit.DataPoint.Y, Is.EqualTo(1));
        }

        /// <summary>
        /// Records the positions of the drawn text.
        /// </summary>
        private class TextRecordingRenderContext : NullRenderContext
        {
            public System.Collections.Generic.List<ScreenPoint> TextPositions { get; } = new System.Collections.Generic.List<ScreenPoint>();

            public override void DrawText(ScreenPoint p, string text, OxyColor fill, string fontFamily, double fontSize, double fontWeight, double rotate, HorizontalAlignment halign, VerticalAlignment valign, OxySize? maxSize)
            {
                this.TextPositions.Add(p);
            }
        }

        /// <summary>
        /// Tests that the axis range of a single column heat map is finite.
        /// </summary>
        [Test]
        public void SingleColumn_CenterCoordinates_HasFiniteAxisRange()
        {
            var model = RenderHeatMap(new double[1, 3], 5, 5, 0, 2, HeatMapRenderMethod.Rectangles, HeatMapCoordinateDefinition.Center);
            var series = (HeatMapSeries)model.Series[0];

            Assert.That(double.IsNaN(series.MinX) || double.IsInfinity(series.MinX), Is.False);
            Assert.That(double.IsNaN(series.MaxX) || double.IsInfinity(series.MaxX), Is.False);
        }
    }
}
