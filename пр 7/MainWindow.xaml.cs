using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using пр_7.Classes;

namespace пр_7
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnDraw_Click(object sender, RoutedEventArgs e)
        {
            DrawFigures();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            mainCanvas.Children.Clear();
        }

        private void DrawFigures()
        {
            // Очищаем canvas перед рисованием
            mainCanvas.Children.Clear();

            // Создаем объекты фигур используя конструкторы с координатами
            // Окружности с явными координатами X, Y и радиусом
            Circle circle1 = new Circle(150, 300, 60, Brushes.LightCoral);
            Circle circle2 = new Circle(400, 100, 50, Brushes.Yellow);

            // Треугольники с явными координатами вершин
            Triangle triangle1 = new Triangle(100, 100, 50, 200, 150, 200, Brushes.LightBlue);
            Triangle triangle2 = new Triangle(350, 150, 300, 250, 400, 250, Brushes.Green);

            // Рисуем фигуры на Canvas
            triangle1.Draw(mainCanvas);
            triangle2.Draw(mainCanvas);
            circle1.Draw(mainCanvas);
            circle2.Draw(mainCanvas);

            // Добавляем подписи и информацию
            AddLabelsAndInfo(triangle1, triangle2, circle1, circle2);
        }

        private void AddLabelsAndInfo(Triangle triangle1, Triangle triangle2, Circle circle1, Circle circle2)
        {
            // Метка для треугольника
            TextBlock triangleLabel = new TextBlock
            {
                Text = "Треугольники",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkBlue
            };
            Canvas.SetLeft(triangleLabel, 50);
            Canvas.SetTop(triangleLabel, 20);
            mainCanvas.Children.Add(triangleLabel);

            // Информация о первом треугольнике
            TextBlock triangle1Info = new TextBlock
            {
                Text = triangle1.GetInfo(),
                FontSize = 10,
                Foreground = Brushes.DarkBlue
            };
            Canvas.SetLeft(triangle1Info, 50);
            Canvas.SetTop(triangle1Info, 45);
            mainCanvas.Children.Add(triangle1Info);

            // Информация о втором треугольнике
            TextBlock triangle2Info = new TextBlock
            {
                Text = triangle2.GetInfo(),
                FontSize = 10,
                Foreground = Brushes.DarkBlue
            };
            Canvas.SetLeft(triangle2Info, 50);
            Canvas.SetTop(triangle2Info, 65);
            mainCanvas.Children.Add(triangle2Info);

            // Метка для окружности
            TextBlock circleLabel = new TextBlock
            {
                Text = "Окружности",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkRed
            };
            Canvas.SetLeft(circleLabel, 350);
            Canvas.SetTop(circleLabel, 20);
            mainCanvas.Children.Add(circleLabel);

            // Информация о первой окружности
            TextBlock circle1Info = new TextBlock
            {
                Text = circle1.GetInfo(),
                FontSize = 10,
                Foreground = Brushes.DarkRed
            };
            Canvas.SetLeft(circle1Info, 350);
            Canvas.SetTop(circle1Info, 45);
            mainCanvas.Children.Add(circle1Info);

            // Информация о второй окружности
            TextBlock circle2Info = new TextBlock
            {
                Text = circle2.GetInfo(),
                FontSize = 10,
                Foreground = Brushes.DarkRed
            };
            Canvas.SetLeft(circle2Info, 350);
            Canvas.SetTop(circle2Info, 65);
            mainCanvas.Children.Add(circle2Info);
        }
    }
}