// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CodeGeneratorTests.cs" company="OxyPlot">
//   Copyright (c) 2014 OxyPlot contributors
// </copyright>
// <summary>
//   Provides unit tests for the CodeGenerator.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace OxyPlot.Tests
{
    using NUnit.Framework;
    using NUnit.Framework.Legacy;

    /// <summary>
    /// Provides unit tests for the <see cref="CodeGenerator" />.
    /// </summary>
    [TestFixture]
    public class CodeGeneratorTests
    {
        /// <summary>
        /// Test that code can be generated for all examples in the example library.
        /// </summary>
        [Test]
        [TestCaseSource(typeof(ExampleLibrary.Examples), nameof(ExampleLibrary.Examples.GetListForAutomatedTest))]
        public void GenerateCodeForAllExamplesInExampleLibrary(ExampleLibrary.ExampleInfo ei)
        {
            void CheckCode(PlotModel model)
            {
                if (model == null)
                {
                    return;
                }

                var code = model.ToCode();
                Assert.That(code, Is.Not.Null, ei.Title);
            }

            CheckCode(ei.PlotModel);
        }

        /// <summary>
        /// Test that code generation properly handles escapes sequences in strings
        /// </summary>
        [Test]
        public void TestCodeGeneratorStringExtensions()
        {
            var plot = new PlotModel();

            // a custom tracker format string that shows x axis values in seconds as "m:ss.ff"
            var series = new Series.LineSeries()
            {
                TrackerFormatString = "{1}: {2:m\\:ss\\.ff}\n{3}: {4:0.##}",
            };
            plot.Series.Add(series);

            StringAssert.Contains(@"{1}: {2:m\\:ss\\.ff}\n{3}: {4:0.##}", plot.ToCode());
        }

        /// <summary>
        /// Tests that the code generated for bar items only uses constructors that exist,
        /// and sets the remaining properties in an object initializer (#1719).
        /// </summary>
        [Test]
        public void BarItemsGenerateValidConstructorCalls()
        {
            Assert.That(new Series.BarItem(1).ToCode(), Is.EqualTo("new BarItem(1)"));
            Assert.That(new Series.BarItem(1, 2).ToCode(), Is.EqualTo("new BarItem(1,2)"));
            Assert.That(
                new Series.BarItem(1, 2) { Color = OxyColors.Red }.ToCode(),
                Is.EqualTo("new BarItem(1,2) { Color = OxyColors.Red }"));

            Assert.That(new Series.ErrorBarItem(1, 0.5).ToCode(), Is.EqualTo("new ErrorBarItem(1,0.5)"));
            Assert.That(
                new Series.ErrorBarItem(1, 0.5, 2) { Color = OxyColors.Red }.ToCode(),
                Is.EqualTo("new ErrorBarItem(1,0.5,2) { Color = OxyColors.Red }"));

            Assert.That(new Series.IntervalBarItem(1, 2).ToCode(), Is.EqualTo("new IntervalBarItem(1,2)"));
            Assert.That(
                new Series.IntervalBarItem(1, 2, "a") { Color = OxyColors.Red, CategoryIndex = 3 }.ToCode(),
                Is.EqualTo("new IntervalBarItem(1,2,\"a\") { Color = OxyColors.Red, CategoryIndex = 3 }"));

            Assert.That(new Series.RectangleBarItem(1, 2, 3, 4).ToCode(), Is.EqualTo("new RectangleBarItem(1,2,3,4)"));
            Assert.That(
                new Series.RectangleBarItem(1, 2, 3, 4) { Title = "a", Color = OxyColors.Red }.ToCode(),
                Is.EqualTo("new RectangleBarItem(1,2,3,4) { Title = \"a\", Color = OxyColors.Red }"));

            Assert.That(
                new Series.TornadoBarItem { Minimum = 1, Maximum = 2 }.ToCode(),
                Is.EqualTo("new TornadoBarItem() { Minimum = 1, Maximum = 2 }"));
            Assert.That(
                new Series.TornadoBarItem { Minimum = 1, Maximum = 2, BaseValue = 0, MinimumColor = OxyColors.Red, MaximumColor = OxyColors.Blue }.ToCode(),
                Is.EqualTo("new TornadoBarItem() { Minimum = 1, Maximum = 2, BaseValue = 0, MinimumColor = OxyColors.Red, MaximumColor = OxyColors.Blue }"));
        }
    }
}
