using Avalonia.Controls;

namespace Srez1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            App.contentControl = mainControl;
            App.contentControl.Content = new ProductPage();
        }
    }
}