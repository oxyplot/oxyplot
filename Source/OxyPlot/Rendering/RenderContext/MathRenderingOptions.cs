// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MathRenderingOptions.cs" company="OxyPlot">
//   Copyright (c) 2026 OxyPlot contributors
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace OxyPlot
{
    using System;

    /// <summary>Specifies the size of subscripts and superscripts relative to the base font.</summary>
    public sealed class MathRenderingOptions
    {
        /// <summary>Initializes a new instance of the <see cref="MathRenderingOptions"/> class.</summary>
        /// <param name="subscriptSize">The factor applied to the base font size for subscripts.</param>
        /// <param name="superscriptSize">The factor applied to the base font size for superscripts.</param>
        /// <exception cref="ArgumentOutOfRangeException">A factor is not finite or is not positive.</exception>
        public MathRenderingOptions(double subscriptSize = 0.62, double superscriptSize = 0.62)
        {
            if (!(subscriptSize > 0) || double.IsInfinity(subscriptSize))
            {
                throw new ArgumentOutOfRangeException(nameof(subscriptSize));
            }

            if (!(superscriptSize > 0) || double.IsInfinity(superscriptSize))
            {
                throw new ArgumentOutOfRangeException(nameof(superscriptSize));
            }

            this.SubscriptSize = subscriptSize;
            this.SuperscriptSize = superscriptSize;
        }

        /// <summary>Gets the subscript font size as a multiple of the base font size.</summary>
        public double SubscriptSize { get; }

        /// <summary>Gets the superscript font size as a multiple of the base font size.</summary>
        public double SuperscriptSize { get; }
    }
}
