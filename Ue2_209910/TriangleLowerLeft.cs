// <copyright file="TriangleLowerLeft.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ue2_209910
{
    /// <summary>
    /// Represents the TriangleLowerLeft shape class.
    /// </summary>
    public class TriangleLowerLeft : Shape
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TriangleLowerLeft"/> class.
        /// </summary>
        /// <param name="left">Represents the position left.</param>
        /// <param name="top">Represents the position top.</param>
        /// <param name="height">Represents the height.</param>
        /// <param name="symbol">Represents the filliny symbol.</param>
        public TriangleLowerLeft(int left, int top, int height, char symbol)
            : base(left, top, height, symbol)
        {
        }

        /// <summary>
        /// Represents the method which draws the TriangleLowerLeft shape.
        /// </summary>
        public override void DrawShape()
        {
            for (int row = 0; row < this.Height; row++)
            {
                Console.SetCursorPosition(this.Left, this.Top + row);
                for (int col = 0; col < this.Height - row; col++)
                {
                    Console.Write(this.Symbol);
                }
            }
        }
    }
}