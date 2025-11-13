using System;
using System.Collections.Generic;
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

namespace Pracownik
{
    /// <summary>
    /// Logika interakcji dla klasy MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Random random = new Random();
        Model model = new Model();
        string generatedPassword = null;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = model;
        }

        string GeneratePassword()
        {
            string password = "";

            char[] charSet = Enumerable.Range('A', 26).Select(x => (char)x).ToArray();
            char[] numberSet = Enumerable.Range(0, 9).Select(x => x.ToString()[0]).ToArray();
            char[] specialCharsSet = {'!', '@', '#', '$', '%', '^', '&','*', '(', ')', '_', '+', '-', '='};

            for (int i = 0; i < model.PassCharCount; i++)
            {
                if (model.IsAlpha && i == 0)
                    password += RandomItemFromArray(charSet);
                else if (model.IsNumber && i == 1)
                    password += RandomItemFromArray(numberSet);
                else if (model.IsSpecialChar && i == 2)
                    password += RandomItemFromArray(specialCharsSet);
                else
                    password += RandomItemFromArray(charSet).ToString().ToLower();
            }

            return password;
        }

        char RandomItemFromArray(char[] array)
        {
            return array[random.Next(array.Length)];
        }

        private void Password_Click(object sender, RoutedEventArgs e)
        {
            generatedPassword = GeneratePassword();
            MessageBox.Show(generatedPassword);
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if(generatedPassword != null)
                MessageBox.Show($"Imię {model.Name}, Nazwisko {model.Surname}, Stanowisko {model.Position}, Hasło {generatedPassword}");
        }
    }

    public class Model
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Position { get; set; }
        public int PassCharCount { get; set; }
        public bool IsAlpha { get; set; }
        public bool IsNumber { get; set; }
        public bool IsSpecialChar { get; set; }
    }
}
