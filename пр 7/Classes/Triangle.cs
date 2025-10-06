using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace пр_7.Classes
{
    public class Triangle : Figure
    {
        // Поля координат вершин как требуется в задании
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public double X3 { get; set; }
        public double Y3 { get; set; }

        public Brush FillColor { get; set; }

        // Конструктор принимающий координаты трех вершин
        public Triangle(double x1, double y1, double x2, double y2, double x3, double y3, Brush fillColor = null)
            : base(CalculateCenter(x1, y1, x2, y2, x3, y3))
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
            X3 = x3;
            Y3 = y3;
            FillColor = fillColor ?? Brushes.Blue;
        }

        // Конструктор для равностороннего треугольника (для обратной совместимости)
        public Triangle(Point center, double sideLength, Brush fillColor = null)
            : this(
                center.X,
                center.Y - sideLength * Math.Sqrt(3) / 3,
                center.X - sideLength / 2,
                center.Y + sideLength * Math.Sqrt(3) / 6,
                center.X + sideLength / 2,
                center.Y + sideLength * Math.Sqrt(3) / 6,
                fillColor
            )
        {
        }

        // Метод для вычисления центра треугольника
        private static Point CalculateCenter(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            double centerX = (x1 + x2 + x3) / 3;
            double centerY = (y1 + y2 + y3) / 3;
            return new Point(centerX, centerY);
        }

        public override void Draw(Canvas canvas)
        {
            // Создаем полигон для треугольника используя поля координат вершин
            Polygon triangle = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(X1, Y1),
                    new Point(X2, Y2),
                    new Point(X3, Y3)
                },
                Fill = FillColor,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };

            canvas.Children.Add(triangle);
        }

        // Метод для получения информации о треугольнике
        public string GetInfo()
        {
            return $"Треугольник: Вершины({X1}, {Y1}), ({X2}, {Y2}), ({X3}, {Y3})";
        }
    }
}