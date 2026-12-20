using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Alice
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly Encoding Utf8 = Encoding.UTF8;
        private static readonly Encoding ShiftJis = Encoding.GetEncoding("shift_jis");
        public MainWindow()
        {
            InitializeComponent();
        }

        private void About(object sender, RoutedEventArgs e)
        {
            About about = new About();
            about.Owner = this;
            about.ShowDialog();
        }

        private void Target(object sender, TextChangedEventArgs e)
        {
            String text = target.Text;
            byte[] Utf8_Bytes = Utf8.GetBytes(text);
            display.Text = ShiftJis.GetString(Utf8_Bytes);
        }
    }
}
