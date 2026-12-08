// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BarItem.cs" company="OxyPlot">
//   Copyright (c) 2014 OxyPlot contributors
// </copyright>
// <summary>
//   Represents an item used in the BarSeries.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace OxyPlot.Series
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents an item used in the BarSeries.
    /// </summary>
    public class BarItem : BarItemBase, ICodeGenerating
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BarItem" /> class.
        /// </summary>
        public BarItem()
        {
            this.Value = double.NaN;
            this.Color = OxyColors.Automatic;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BarItem" /> class.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="categoryIndex">Index of the category.</param>
        public BarItem(double value, int categoryIndex = -1)
        {
            this.Color = OxyColors.Automatic;
            this.Value = value;
            this.CategoryIndex = categoryIndex;
        }

        /// <summary>
        /// Gets or sets the color of the item.
        /// </summary>
        /// <remarks>If the color is not specified (default), the color of the series will be used.</remarks>
        public OxyColor Color { get; set; }

        /// <summary>
        /// Gets or sets the value of the item.
        /// </summary>
        public double Value { get; set; }

        /// <summary>
        /// Returns c# code that generates this instance.
        /// </summary>
        /// <returns>C# code.</returns>
        public virtual string ToCode()
        {
            var initializers = new List<KeyValuePair<string, object>>();
            if (!this.Color.IsAutomatic())
            {
                initializers.Add(new KeyValuePair<string, object>(nameof(this.Color), this.Color));
            }

            if (this.CategoryIndex != -1)
            {
                return CodeGenerator.FormatConstructor(this.GetType(), "{0},{1}", new object[] { this.Value, this.CategoryIndex }, initializers);
            }

            return CodeGenerator.FormatConstructor(this.GetType(), "{0}", new object[] { this.Value }, initializers);
        }
    }
}
