using Avalonia;
using Avalonia.Controls;
using YourNamespace;

namespace ClientStudentApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
#if DEBUG
            this.AttachDevTools();
#endif
            this.Content = new HomeView();
            //this.Content = new ListTestView();
        }
    }
}