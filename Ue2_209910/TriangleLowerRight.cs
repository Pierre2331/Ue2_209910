// <copyright file="TriangleLowerRight.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ue2_209910
{
    /// <summary>
    /// Represents the TriangleLowerRight shape class.
    /// </summary>
    public class TriangleLowerRight : Shape
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TriangleLowerRight"/> class.
        /// </summary>
        /// <param name="left">Represents the position left.</param>
        /// <param name="top">Represents the position top.</param>
        /// <param name="height">Represents the height.</param>
        /// <param name="symbol">Represents the filliny symbol.</param>
        public TriangleLowerRight(int left, int top, int height, char symbol)
            : base(left, top, height, symbol)
        {
        }

        /// <summary>
        /// Method wich draws the TriangleLowerRight shape.
        /// </summary>
        public override void DrawShape()
        {
            for (int row = 0; row < this.Height; row++)
            {
                Console.SetCursorPosition(this.Left + row, this.Top + row);
                for (int col = 0; col < this.Height - row; col++)
                {
                    Console.Write(this.Symbol);
                }
            }
        }
    }
}