using System.Net.Http;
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

namespace GTC.NETAudioSystem
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }

        private async void BtnUnificar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string url = "http://localhost:5035/api/Audio/unificar";

                HttpResponseMessage response = await _httpClient.PostAsync(url, null);

                if (response.IsSuccessStatusCode)
                {
                    TxtEstado.Text = "Estado: AUDIO UNIFICADO";
                }
                else
                {
                    TxtEstado.Text = "Error al conectar con el receptor";
                }
            }
            catch
            {
                TxtEstado.Text = "No se pudo conectar con el receptor";
            }
        }

        private async void BtnIndependiente_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string url = "http://localhost:5035/api/Audio/independiente";

                HttpResponseMessage response = await _httpClient.PostAsync(url, null);

                if (response.IsSuccessStatusCode)
                {
                    TxtEstado.Text = "Estado: AUDIO INDEPENDIENTE";
                }
                else
                {
                    TxtEstado.Text = "Error al conectar con el receptor";
                }
            }
            catch
            {
                TxtEstado.Text = "No se pudo conectar con el receptor";
            }
        }
        private readonly HttpClient _httpClient = new HttpClient();
    }
}