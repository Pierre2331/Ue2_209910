// <copyright file="Shape.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ue2_209910
{
    /// <summary>
    /// Represents the abstract Shape class.
    /// </summary>
    public abstract class Shape
    {
        private int left;

        private int top;

        private int height;

        private char symbol;

        /// <summary>
        /// Initializes a new instance of the <see cref="Shape"/> class.
        /// </summary>
        /// <param name="left">Represents the position left.</param>
        /// <param name="top">Represents the position top.</param>
        /// <param name="height">Represents the height.</param>
        /// <param name="symbol">Represents the filliny symbol.</param>
        public Shape(int left, int top, int height, char symbol)
        {
            this.Left = left;
            this.Top = top;
            this.Height = height;
            this.Symbol = symbol;
        }

        /// <summary>
        /// Gets and sets the left coordinate of the shape.
        /// </summary>
        public int Left
        {
            get
            {
                return this.left;
            }

            private set
            {
                if (value < 0)
                {
                    throw new System.ArgumentException("Left coordinate must be non-negative.");
                }

                if (!value.GetType().Equals(typeof(int)))
                {
                    throw new System.ArgumentException("Left coordinate must be of type int.");
                }

                this.left = value;
            }
        }

        /// <summary>
        /// Gets and Sets the top coordinate of the shape.
        /// </summary>
        public int Top
        {
            get
            {
                return this.top;
            }

            private set
            {
                if (value < 0)
                {
                    throw new System.ArgumentException("Top coordinate must be non-negative.");
                }

                if (!value.GetType().Equals(typeof(int)))
                {
                    throw new System.ArgumentException("Top coordinate must be of type int.");
                }

                this.top = value;
            }
        }

        /// <summary>
        /// Gets and sets the height of the shape.
        /// </summary>
        public int Height
        {
            get
            {
                return this.height;
            }

            private set
            {
                if (value <= 0)
                {
                    throw new System.ArgumentException("Height must be a positive integer.");
                }

                if (!value.GetType().Equals(typeof(int)))
                {
                    throw new System.ArgumentException("Height must be of type int.");
                }

                this.height = value;
            }
        }

        /// <summary>
        /// Gets and sets the symbol of the shape.
        /// </summary>
        public char Symbol
        {
            get
            {
                return this.symbol;
            }

            private set
            {
                if (!value.GetType().Equals(typeof(char)))
                {
                    throw new System.ArgumentException("Symbol must be of type char.");
                }

                if (!value.ToString().Length.Equals(1))
                {
                    throw new System.ArgumentException("Symbol must be a single character.");
                }

                this.symbol = value;
            }
        }

        /// <summary>
        /// Defines the abstract method DrawShape.
        /// </summary>
        public abstract void DrawShape();
    }
}