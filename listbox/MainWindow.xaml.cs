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

namespace listbox
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Poblaciones poblaciones = new Poblaciones();
        public MainWindow()
        {
            InitializeComponent();

            List<Poblaciones> listaPob = new List<Poblaciones>();

            listaPob.Add(new Poblaciones() { Poblacion1 = "Madrid", Poblacion2 = "Barcelona", Temperatura1 = 15, Temperatura2 = 20, DiferenciaTemp = 5  });
            listaPob.Add(new Poblaciones() { Poblacion1 = "Valenccia", Poblacion2 = "Alicante", Temperatura1 = 18, Temperatura2 = 20, DiferenciaTemp = 2 });
            listaPob.Add(new Poblaciones() { Poblacion1 = "Málaga", Poblacion2 = "Bilbao", Temperatura1 = 20, Temperatura2 = 20, DiferenciaTemp = 0 });
            listaPob.Add(new Poblaciones() { Poblacion1 = "Sevilla", Poblacion2 = "Coruña", Temperatura1 = 16, Temperatura2 = 20, DiferenciaTemp = 4 });

            listaPoblaciones.ItemsSource = listaPob;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            if(listaPoblaciones.SelectedItem != null)
            {
               MessageBox.Show((listaPoblaciones.SelectedItem as Poblaciones).Poblacion1 + " " +
               (listaPoblaciones.SelectedItem as Poblaciones).Temperatura1 + " °C " +
               (listaPoblaciones.SelectedItem as Poblaciones).Poblacion2 + " " +
               (listaPoblaciones.SelectedItem as Poblaciones).Temperatura2 + " °C ");
            }
            else
            {
                MessageBox.Show("Selecciona primero un elemento");
            }
           
        }

        private void TextBlock_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (listaPoblaciones.SelectedItem != null)
            {
                MessageBox.Show((listaPoblaciones.SelectedItem as Poblaciones).Poblacion1 + " " +
               (listaPoblaciones.SelectedItem as Poblaciones).Temperatura1 + " °C " +
               (listaPoblaciones.SelectedItem as Poblaciones).Poblacion2 + " " +
               (listaPoblaciones.SelectedItem as Poblaciones).Temperatura2 + " °C ");
            }
            else
            {
                MessageBox.Show("Selecciona primero un elemento");
            }
        }
    }


}
