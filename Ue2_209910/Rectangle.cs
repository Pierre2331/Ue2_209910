// <copyright file="Rectangle.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ue2_209910
{
    /// <summary>
    /// Represents the Rectangle class.
    /// </summary>
    public class Rectangle : Shape
    {
        private int width;

        /// <summary>
        /// Initializes a new instance of the <see cref="Rectangle"/> class.
        /// </summary>
        /// <param name="left">Represents the position left.</param>
        /// <param name="top">Represents the position top.</param>
        /// <param name="height">Represents the height.</param>
        /// <param name="width">Represents the width.</param>
        /// <param name="symbol">Represents the filliny symbol.</param>
        public Rectangle(int left, int top, int height, int width, char symbol)
            : base(left, top, height, symbol)
        {
            this.Width = width;
        }

        /// <summary>
        /// Gets and sets the width of the rectangle.
        /// </summary>
        public int Width
        {
            get
            {
                return this.width;
            }

            private set
            {
                if (value <= 0)
                {
                    throw new System.ArgumentException("Width must be positive.");
                }

                if (!value.GetType().Equals(typeof(int)))
                {
                    throw new System.ArgumentException("Width must be of type int.");
                }

                this.width = value;
            }
        }

        /// <summary>
        /// Represents the method which draws the Rectangle shape.
        /// </summary>
        public override void DrawShape()
        {
            for (int row = 0; row < this.Height; row++)
            {
                Console.SetCursorPosition(this.Left, this.Top + row);
                for (int col = 0; col < this.Width; col++)
                {
                    Console.Write(this.Symbol);
                }
            }
        }
    }
}