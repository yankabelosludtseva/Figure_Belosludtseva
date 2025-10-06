using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace пр_7.Classes
{
    public class Circle : Figure
    {
        // Поля как требуется в задании
        public double X { get; set; }
        public double Y { get; set; }
        public double Radius { get; set; }

        public Brush FillColor { get; set; }

        public Circle(double x, double y, double radius, Brush fillColor = null)
            : base(new Point(x, y))
        {
            X = x;
            Y = y;
            Radius = radius;
            FillColor = fillColor ?? Brushes.Red;
        }

        // Альтернативный конструктор для совместимости
        public Circle(Point center, double radius, Brush fillColor = null)
            : this(center.X, center.Y, radius, fillColor)
        {
        }

        public override void Draw(Canvas canvas)
        {
            Ellipse circle = new Ellipse
            {
                Width = Radius * 2,
                Height = Radius * 2,
                Fill = FillColor,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };

            // Устанавливаем позицию используя поля X и Y
            Canvas.SetLeft(circle, X - Radius);
            Canvas.SetTop(circle, Y - Radius);

            canvas.Children.Add(circle);
        }

        // Метод для получения информации о окружности
        public string GetInfo()
        {
            return $"Окружность: Центр({X}, {Y}), Радиус={Radius}";
        }
    }
}