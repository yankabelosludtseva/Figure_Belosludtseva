using System.Windows;
using System.Windows.Controls;

namespace пр_7.Classes
{
    public abstract class Figure
    {
        public Point Center { get; set; }

        public Figure(Point center)
        {
            Center = center;
        }

        public abstract void Draw(Canvas canvas);
    }
}