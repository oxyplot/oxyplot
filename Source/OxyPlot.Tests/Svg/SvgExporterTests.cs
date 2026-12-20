// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SvgExporterTests.cs" company="OxyPlot">
//   Copyright (c) 2014 OxyPlot contributors
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace OxyPlot.Tests
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.IO;
    using System.Linq;
    using ExampleLibrary;
    using NUnit.Framework;

    using OxyPlot.Legends;
    using OxyPlot.Series;

    // ReSharper disable InconsistentNaming
    [SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:ElementsMustBeDocumented", Justification = "Reviewed. Suppression is OK here.")]
    [TestFixture]
    public class SvgExporterTests
    {
        const string DestinationDirectory = "SvgExporterTests_ExampleLibrary";

        [OneTimeSetUp]
        public void Init()
        {
            Directory.CreateDirectory(DestinationDirectory);
        }

        [TestCase(false, 72)]
        [TestCase(true, 54)]
        public void ExportToString_LegendWidth_UsesTheSelectedTextMeasurer(bool custom, double expectedWidth)
        {
            // With no padding or symbol, only the ten Courier characters contribute to
            // the legend width. Each takes 0.6 em at size 12 in SVG or 9 in PDF.
            var legend = new Legend
            {
                LegendOrientation = LegendOrientation.Horizontal,
                LegendPosition = LegendPosition.TopCenter,
                LegendFont = "Courier",
                LegendFontSize = 12,
                LegendPadding = 0,
                LegendSymbolLength = 0,
                LegendSymbolMargin = 0
            };
            var model = new PlotModel();
            model.Legends.Add(legend);
            model.Series.Add(new LineSeries { Title = "Series Two" });
            var measurer = custom ? new PdfRenderContext(800, 500, OxyColors.White) : null;

            SvgExporter.ExportToString(model, 800, 500, false, measurer);

            Assert.That(legend.LegendArea.Width, Is.EqualTo(expectedWidth).Within(0.001));
        }

        [Test]
        public void ExportToString_TestPlot_ValidSvgDocument()
        {
            var plotModel = new PlotModel { Title = "Test plot" };
            plotModel.Series.Add(new FunctionSeries(Math.Sin, 0, Math.PI * 8, 200, "Math.Sin"));
            var svg = SvgExporter.ExportToString(plotModel, 800, 500, true);
            SvgAssert.IsValidDocument(svg);
        }

        [Test]
        public void ExportToString_TestPlot_ValidSvgString()
        {
            var plotModel = new PlotModel { Title = "Test plot" };
            plotModel.Series.Add(new FunctionSeries(Math.Sin, 0, Math.PI * 8, 200, "Math.Sin"));
            var svg = SvgExporter.ExportToString(plotModel, 800, 500, false);
            SvgAssert.IsValidElement(svg);
        }

        [Test]
        public void Export_TestPlot_ValidSvgString()
        {
            var plotModel = new PlotModel { Title = "Test plot" };
            const string FileName = "SvgExporterTests_Plot1.svg";
            plotModel.Series.Add(new FunctionSeries(Math.Sin, 0, Math.PI * 8, 200, "Math.Sin"));
            using (var s = File.Create(FileName))
            {
                SvgExporter.Export(plotModel, s, 800, 500, true);
            }

            SvgAssert.IsValidFile(FileName);
        }


        [Test]
        [TestCaseSource(typeof(ExampleLibrary.Examples), nameof(ExampleLibrary.Examples.GetListForAutomatedTest))]
        public void Export_AllExamplesInExampleLibrary_CheckThatAllFilesExist(ExampleLibrary.ExampleInfo example)
        {
            void ExportModelAndCheckFileExists(PlotModel model, string fileName)
            {
                if (model == null)
                {
                    return;
                }

                var path = Path.Combine(DestinationDirectory, FileNameUtilities.CreateValidFileName(fileName, ".svg"));
                using (var s = File.Create(path))
                {
                    SvgExporter.Export(model, s, 800, 500, true);
                }

                Assert.IsTrue(File.Exists(path));
            }

            ExportModelAndCheckFileExists(example.PlotModel, $"{example.Category} - {example.Title}");

            if (example.IsTransposable)
            {
                ExportModelAndCheckFileExists(example.GetModel(ExampleFlags.Transpose), $"{example.Category} - {example.Title} - Transposed");
            }

            if (example.IsReversible)
            {
                ExportModelAndCheckFileExists(example.GetModel(ExampleFlags.Reverse), $"{example.Category} - {example.Title} - Reversed");
            }
        }
    }
}
