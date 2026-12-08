// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TornadoBarItem.cs" company="OxyPlot">
//   Copyright (c) 2014 OxyPlot contributors
// </copyright>
// <summary>
//   Represents an item for the TornadoBarSeries.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace OxyPlot.Series
{
    using System.Collections.Generic;

    /// <summary>
    /// Represents an item for the TornadoBarSeries.
    /// </summary>
    public class TornadoBarItem : BarItemBase, ICodeGenerating
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TornadoBarItem" /> class.
        /// </summary>
        public TornadoBarItem()
        {
            this.Minimum = double.NaN;
            this.Maximum = double.NaN;
            this.BaseValue = double.NaN;
            this.MinimumColor = OxyColors.Automatic;
            this.MaximumColor = OxyColors.Automatic;
        }

        /// <summary>
        /// Gets or sets the base value.
        /// </summary>
        public double BaseValue { get; set; }

        /// <summary>
        /// Gets or sets the maximum value.
        /// </summary>
        public double Maximum { get; set; }

        /// <summary>
        /// Gets or sets the color for the maximum bar.
        /// </summary>
        public OxyColor MaximumColor { get; set; }

        /// <summary>
        /// Gets or sets the minimum value.
        /// </summary>
        public double Minimum { get; set; }

        /// <summary>
        /// Gets or sets the color for the minimum bar.
        /// </summary>
        public OxyColor MinimumColor { get; set; }

        /// <summary>
        /// Returns c# code that generates this instance.
        /// </summary>
        /// <returns>C# code.</returns>
        public string ToCode()
        {
            // TornadoBarItem only has a parameterless constructor, so all values are set in an object initializer
            var initializers = new List<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>(nameof(this.Minimum), this.Minimum),
                new KeyValuePair<string, object>(nameof(this.Maximum), this.Maximum),
            };

            if (!double.IsNaN(this.BaseValue))
            {
                initializers.Add(new KeyValuePair<string, object>(nameof(this.BaseValue), this.BaseValue));
            }

            if (!this.MinimumColor.IsAutomatic())
            {
                initializers.Add(new KeyValuePair<string, object>(nameof(this.MinimumColor), this.MinimumColor));
            }

            if (!this.MaximumColor.IsAutomatic())
            {
                initializers.Add(new KeyValuePair<string, object>(nameof(this.MaximumColor), this.MaximumColor));
            }

            if (this.CategoryIndex != -1)
            {
                initializers.Add(new KeyValuePair<string, object>(nameof(this.CategoryIndex), this.CategoryIndex));
            }

            return CodeGenerator.FormatConstructor(this.GetType(), string.Empty, new object[0], initializers);
        }
    }
}