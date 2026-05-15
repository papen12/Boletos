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
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Proyecto_Boletos
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
            Timer();
            MainContent.Content = new Proyecto_Boletos.vistas.InicioView();
        }

        private void btnVolver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow principal = new MainWindow();
            principal.Show();
            this.Close();
        }

        private void btnCambio_Click(object sender, RoutedEventArgs e)
        {
            Tema.CambiarTema();
        }

        private void Timer()
        {
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) =>
            {
                tbFechaHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };
            timer.Start();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new Proyecto_Boletos.vistas.InicioView();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new Proyecto_Boletos.vistas.CatalogoView();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new Proyecto_Boletos.vistas.EventosView();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new Proyecto_Boletos.vistas.MisTicketsView();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new Proyecto_Boletos.vistas.HistorialView();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
        }
    }
}