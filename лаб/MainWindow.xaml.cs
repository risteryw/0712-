using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace лаб
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void MyCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point p = e.GetPosition(MyCanvas);
            Button btn = new Button();

            btn.Width = 100;
            btn.Height = 40;

            btn.Content = p.X + ", " + p.Y;

            Canvas.SetLeft(btn, p.X);
            Canvas.SetTop(btn, p.Y);
            MyCanvas.Children.Add(btn);
        }
    }
}