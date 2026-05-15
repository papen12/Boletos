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

namespace Proyecto_Boletos
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string modo = "claro";
        public UserController uc;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            /*string user = tbUser.Text;
            string pass = pbPassword.Password;

            if (uc.VerificarUsuario(user, pass))
            {*/
            Window1 window1 = new Window1();
            window1.Show();
            this.Close();
            /*}
            else
            {
                MessageBox.Show("Credenciales Incorrectas");
            }*/
        }

        /*private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            /*string user = tbnewUser.Text;
            string pass = pbnewPassword.Password;

            if (uc.CrearUsuario(user, pass))
            {
                MessageBox.Show("Usuario creado correctamente");
            }
            else
            {
                MessageBox.Show("No se pudo crear el usuario");
            }
        }*/

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnCambio_Click(object sender, RoutedEventArgs e)
        {
            Tema.CambiarTema();

            if (modo == "claro")
            {
                modo = "oscuro";

                imgFondoEstadio.Source = new BitmapImage(new Uri("pack://application:,,,/estadio_noche.jpeg"));
                titulo.Foreground = Brushes.White;
            }
            else
            {
                modo = "claro";
                imgFondoEstadio.Source = new BitmapImage(new Uri("pack://application:,,,/estadio_dia.jpeg"));
                titulo.Foreground = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint = new Point(1, 0),
                    GradientStops = {
                        new GradientStop(Colors.White, 0),
                        new GradientStop((Color)ColorConverter.ConvertFromString("#97BBA9"), 0.5),
                        new GradientStop((Color)ColorConverter.ConvertFromString("#096C4B"), 1)
                    }
                };
            }
        }
    }
}
