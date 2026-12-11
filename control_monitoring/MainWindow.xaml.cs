using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace control_monitoring
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Machine machine = new Machine();
        public MainWindow()
        {
            InitializeComponent();
            machine.TempChanged += OnTempChanged;
        }

        private void OnTempChanged(Object? sender, TempChangedEventArgs e)
        {
            varTemp.Text = e.NewTemp.ToString();
        }

        async void OnStart(object sender, RoutedEventArgs e)
        {
            if(btnStart.Content.ToString() == "Start")
            {
                btnStart.Content = "Stop";
                await machine.StartMachine();
                
            }
            else
            {
                btnStart.Content = "Start";
                machine.StopMachine();
            }

        }




    }
}