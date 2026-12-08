// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IntervalBarItem.cs" company="OxyPlot">
//   Copyright (c) 2014 OxyPlot contributors
// </copyright>
// <summary>
//   Represents an item in an IntervalBarSeries.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace OxyPlot.Series
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents an item in an IntervalBarSeries.
    /// </summary>
    public class IntervalBarItem : BarItemBase, ICodeGenerating
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IntervalBarItem" /> class.
        /// </summary>
        public IntervalBarItem()
        {
            this.Color = OxyColors.Automatic;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntervalBarItem" /> class.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <param name="title">The title.</param>
        public IntervalBarItem(double start, double end, string title = null)
            : this()
        {
            this.Start = start;
            this.End = end;
            this.Title = title;
        }

        /// <summary>
        /// Gets or sets the color.
        /// </summary>
        public OxyColor Color { get; set; }

        /// <summary>
        /// Gets or sets the end value.
        /// </summary>
        public double End { get; set; }

        /// <summary>
        /// Gets or sets the start value.
        /// </summary>
        public double Start { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Returns c# code that generates this instance.
        /// </summary>
        /// <returns>C# code.</returns>
        public string ToCode()
        {
            var initializers = new List<KeyValuePair<string, object>>();
            if (!this.Color.IsAutomatic())
            {
                initializers.Add(new KeyValuePair<string, object>(nameof(this.Color), this.Color));
            }

            if (this.CategoryIndex != -1)
            {
                initializers.Add(new KeyValuePair<string, object>(nameof(this.CategoryIndex), this.CategoryIndex));
            }

            if (this.Title != null)
            {
                return CodeGenerator.FormatConstructor(this.GetType(), "{0},{1},{2}", new object[] { this.Start, this.End, this.Title }, initializers);
            }

            return CodeGenerator.FormatConstructor(this.GetType(), "{0},{1}", new object[] { this.Start, this.End }, initializers);
        }
    }
}