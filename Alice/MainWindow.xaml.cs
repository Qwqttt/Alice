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
        private static bool Mode = false;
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
            if (Mode)
            {
                byte[] ShiftJis_Bytes = ShiftJis.GetBytes(text);
                display.Text = Utf8.GetString(ShiftJis_Bytes);
            }
            else
            {
                byte[] Utf8_Bytes = Utf8.GetBytes(text);
                display.Text = ShiftJis.GetString(Utf8_Bytes);
            }
        }

        private void Mode_Change(object sender, RoutedEventArgs e)
        {
            Mode = !Mode;
            if (Mode)
            {
                Mode_Label.Content = "奈亚语 -> 人类可读语言";
            } else
            {
                Mode_Label.Content = "人类可读语言 -> 奈亚语";
            }
        }
    }
}
