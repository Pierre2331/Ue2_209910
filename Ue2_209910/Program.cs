// <copyright file="Program.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ue2_209910
{
    /// <summary>
    /// Represents the main program class.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Entry point of the program.
        /// </summary>
        private static void Main()
        {
            List<Shape> shapes = new List<Shape>
            {
                new Rectangle(5, 5, 4, 10, '#'),
                new TriangleUpperLeft(20, 5, 5, '*'),
                new TriangleUpperRight(35, 5, 5, '+'),
                new TriangleLowerRight(50, 5, 5, '@'),
                new TriangleLowerLeft(65, 5, 5, '%'),
            };

            foreach (var shape in shapes)
            {
                shape.DrawShape();
            }

            Console.SetCursorPosition(0, 60);
        }
    }
}
