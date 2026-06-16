using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace PR7_1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool flag = true;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnPoison_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (flag)
                {
                    Status.Content = "Мёртв";
                    string imagePath = "Images/death.jpg";
                    Image.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
                    flag = false;
                }
            }
            catch (IOException ioe)
            {
                MessageBox.Show($"{ioe.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAntidote_Click(object sender, RoutedEventArgs e)
        {
            try 
            { 
                if (flag)
                {
                    Status.Content = "Сильно болеет";
                    string imagePath = "Images/severe_cold.jpg";
                    Image.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
                    flag = false;
                }
            }
            catch (IOException ioe)
            {
                MessageBox.Show($"{ioe.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnWater_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (flag)
                {
                    Status.Content = "Здоров";
                    string imagePath = "Images/health.jpg";
                    Image.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
                    flag = false;
                }
            }
            catch (IOException ioe)
            {
                MessageBox.Show($"{ioe.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!flag)
                {
                    Status.Content = "Болеет";
                    string imagePath = "Images/cold.png";
                    Image.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
                    flag = true;
                }
            }
            catch (IOException ioe)
            {
                MessageBox.Show($"{ioe.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
}
    }
}
