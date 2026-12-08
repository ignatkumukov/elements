using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DynamicControls
{
    public partial class MainWindow : Window
    {
        int count = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void MainCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource != MainCanvas)
                return;

            Point position = e.GetPosition(MainCanvas);

            count++;

            if (count % 2 == 0)
            {
                Button button = new Button();

                button.Width = 120;
                button.Height = 40;
                button.Content = "Кнопка " + count;

                Canvas.SetLeft(button, position.X);
                Canvas.SetTop(button, position.Y);

                MainCanvas.Children.Add(button);
            }
            else
            {
                TextBox textBox = new TextBox();

                textBox.Width = 150;
                textBox.Height = 30;

                textBox.Text = "Поле " + count;

                Canvas.SetLeft(textBox, position.X - textBox.Width);
                Canvas.SetTop(textBox, position.Y - textBox.Height);

                MainCanvas.Children.Add(textBox);
            }
        }
    }
}