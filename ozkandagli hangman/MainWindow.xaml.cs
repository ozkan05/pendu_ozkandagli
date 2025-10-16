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

namespace ozkandagli_hangman
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            startGame();
        }
        string guessword;
        int vie=5;

        public void startGame()
        {
            List<string> ListWord = new List<string> { "ARBRE", "BRESIL", "CRABE", "DROLE", "ECART", "FILET", "GORGE", "HERBE", "ZEBRE", "YACHT" };
            Random random = new Random();
            int num = random.Next(ListWord.Count);
            guessword = ListWord[num].ToUpper();

            vie = 5;

                TB_Display.Text = new string('*', guessword.Length);
        }

        private void BTN_Click(object sender, RoutedEventArgs e)
        {
            
            Button btn = sender as Button;
            string btnCont = btn.Content.ToString();
        }
    }
}
