// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DateTimeAxisTests.cs" company="OxyPlot">
//   Copyright (c) 2014 OxyPlot contributors
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace OxyPlot.Tests
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;

    using NUnit.Framework;

    using OxyPlot.Axes;

    // ReSharper disable InconsistentNaming
    [SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:ElementsMustBeDocumented", Justification = "Reviewed. Suppression is OK here.")]
    [TestFixture]
    public class DateTimeAxisTests
    {
        [TestCase(1900, 2100, new[] { 1905, 1910, 1915, 1925 }, new[] { 1931, 1962, 1993 })]
        [TestCase(1990, 2030, new[] { 1991, 1992, 1993, 1994, 1996 }, new int[0])]
        public void GetTickValues_YearsInterval_MinorTicksFollowMajorStep(int firstYear, int lastYear, int[] expectedMinorYears, int[] unexpectedMinorYears)
        {
            var model = new PlotModel();
            var axis = new DateTimeAxis
            {
                Position = AxisPosition.Bottom,
                Minimum = DateTimeAxis.ToDouble(new DateTime(firstYear, 1, 1)),
                Maximum = DateTimeAxis.ToDouble(new DateTime(lastYear, 1, 1)),
            };
            model.Axes.Add(axis);
            model.Axes.Add(new LinearAxis { Position = AxisPosition.Left });
            ((IPlotModel)model).UpdateAndRenderToNull(800, 400);

            axis.GetTickValues(out _, out _, out var minorTickValues);
            var minorYears = minorTickValues.Select(v => DateTimeAxis.ToDateTime(v, DateTimeAxis.DefaultPrecision).Year).ToList();

            Assert.That(minorYears, Is.SupersetOf(expectedMinorYears));
            Assert.That(minorYears.Intersect(unexpectedMinorYears), Is.Empty);
        }

        [Test]
        public void ToDouble_ValidDate()
        {
            var date = new DateTime(2011, 3, 15);
            Assert.AreEqual(date.ToOADate(), DateTimeAxis.ToDouble(date));
        }

        [Test]
        public void ToDouble_NoDate()
        {
            Assert.AreEqual(-693593, DateTimeAxis.ToDouble(new DateTime()));
        }

        [Test]
        public void ToDateTime_ValidDate()
        {
            var date = new DateTime(2011, 3, 15);
            Assert.AreEqual(date, DateTimeAxis.ToDateTime(date.ToOADate(), DateTimeAxis.DefaultPrecision));
        }

        [Test]
        public void ToDateTime_NoDate()
        {
            Assert.AreEqual(new DateTime(), DateTimeAxis.ToDateTime(-693593, DateTimeAxis.DefaultPrecision));
        }

        [Test]
        public void ToDateTime_NaN()
        {
            Assert.AreEqual(new DateTime(), DateTimeAxis.ToDateTime(double.NaN, DateTimeAxis.DefaultPrecision));
        }

        [Test]
        public void ToDateTime_VeryBigValue()
        {
            Assert.AreEqual(new DateTime(), DateTimeAxis.ToDateTime(double.MaxValue, DateTimeAxis.DefaultPrecision));
        }

        [Test]
        public void ToDateTime_VerySmallValue()
        {
            Assert.AreEqual(new DateTime(), DateTimeAxis.ToDateTime(double.MinValue, DateTimeAxis.DefaultPrecision));
        }
    }
}
