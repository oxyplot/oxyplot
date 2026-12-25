// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MathRenderingExtensionsTests.cs" company="OxyPlot">
//   Copyright (c) 2026 OxyPlot contributors
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace OxyPlot.Tests.Rendering
{
    using System;
    using System.Collections.Generic;
    using NUnit.Framework;
    using OxyPlot.Annotations;
    using OxyPlot.Axes;

    /// <summary>Tests script sizes during measurement and rendering.</summary>
    public class MathRenderingExtensionsTests
    {
        /// <summary>Both passes use the same factors, without changing subsequent calls.</summary>
        [Test]
        public void ScriptSizesAreLocalToEachCall()
        {
            const string Text = "x_{i}^{n}";
            var rc = new RecordingContext();
            var options = new MathRenderingOptions(0.8, 0.7);

            var size = rc.MeasureMathText(Text, "Arial", 20, 400, options);
            Assert.That(rc.Measured["i"], Is.EqualTo(16));
            Assert.That(rc.Measured["n"], Is.EqualTo(14));

            var drawn = rc.DrawMathText(new ScreenPoint(0, 0), Text, OxyColors.Black, "Arial", 20, 400, 0,
                HorizontalAlignment.Left, VerticalAlignment.Top, null, true, options);

            Assert.That(drawn, Is.EqualTo(size));
            Assert.That(rc.Drawn["x"], Is.EqualTo(20));
            Assert.That(rc.Drawn["i"], Is.EqualTo(16));
            Assert.That(rc.Drawn["n"], Is.EqualTo(14));

            rc.DrawMathText(new ScreenPoint(0, 0), Text, OxyColors.Black, "Arial", 20, 400, 0,
                HorizontalAlignment.Left, VerticalAlignment.Top);
            Assert.That(rc.Drawn["i"], Is.EqualTo(12.4).Within(1e-10));
            Assert.That(rc.Drawn["n"], Is.EqualTo(12.4).Within(1e-10));
        }

        /// <summary>Text annotations forward their own script sizes.</summary>
        [Test]
        public void TextAnnotationUsesConfiguredSizes()
        {
            var rc = new RecordingContext();
            var model = new PlotModel();
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Minimum = 0, Maximum = 1 });
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Minimum = 0, Maximum = 1 });
            model.Annotations.Add(new TextAnnotation
            {
                Text = "x_{sub}^{sup}",
                TextPosition = new DataPoint(0.5, 0.5),
                FontSize = 20,
                MathRenderingOptions = new MathRenderingOptions(0.75, 0.5)
            });

            ((IPlotModel)model).Update(true);
            ((IPlotModel)model).Render(rc, new OxyRect(0, 0, 400, 300));

            Assert.That(model.GetLastPlotException(), Is.Null);
            Assert.That(rc.Drawn["sub"], Is.EqualTo(15));
            Assert.That(rc.Drawn["sup"], Is.EqualTo(10));
            Assert.That(rc.Measured.ContainsKey("x_{sub}^{sup}"), Is.False);
        }

        /// <summary>Reject invalid sizes before they reach a renderer.</summary>
        /// <param name="factor">The invalid scale factor.</param>
        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void RejectsInvalidFactors(double factor)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new MathRenderingOptions(factor, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MathRenderingOptions(1, factor));
        }

        /// <summary>Records font sizes without requiring a platform font backend.</summary>
        private sealed class RecordingContext : NullRenderContext
        {
            /// <summary>Gets the measured font sizes.</summary>
            public Dictionary<string, double> Measured { get; } = new Dictionary<string, double>();

            /// <summary>Gets the drawn font sizes.</summary>
            public Dictionary<string, double> Drawn { get; } = new Dictionary<string, double>();

            /// <inheritdoc/>
            public override OxySize MeasureText(string text, string fontFamily, double fontSize, double fontWeight)
            {
                if (string.IsNullOrEmpty(text))
                {
                    return OxySize.Empty;
                }

                this.Measured[text] = fontSize;
                return new OxySize(text.Length * fontSize, fontSize);
            }

            /// <inheritdoc/>
            public override void DrawText(ScreenPoint p, string text, OxyColor fill, string fontFamily, double fontSize,
                double fontWeight, double rotate, HorizontalAlignment halign, VerticalAlignment valign, OxySize? maxSize)
            {
                this.Drawn[text] = fontSize;
            }
        }
    }
}
