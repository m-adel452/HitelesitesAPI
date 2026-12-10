using HitelesitesClientWPF.DTOs;
using HitelesitesClientWPF.Models;
using HitelesitesClientWPF.Services;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows;

namespace HitelesitesClientWPF
{
    public partial class MainWindow : Window
    {
        private string _accessToken = string.Empty;
        private List<Befizete> befizetesList = new List<Befizete>();

        private HttpClient _apiclient = new HttpClient()
        {
            BaseAddress = new Uri("http://localhost:5245")
        };

        private HttpClient _identityclient = new HttpClient()
        {
            BaseAddress = new Uri("http://localhost:5000")
        };

        public MainWindow()
        {
            InitializeComponent();
            dgrUsers.ItemsSource = befizetesList;
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string loginName = tbxLoginName.Text;
            string password = tbxPassword.Text;

            var authService = new AuthService(_identityclient);

            try
            {
                string token = await authService.GetTokenAsync(loginName, password);
                _accessToken = token;
                MessageBox.Show($"Sikeres bejelentkezés!\nToken: {token}");

                _apiclient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void btnUserList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string url = "api/Befizetes/GetAll";
                var befizetesek = await _apiclient.GetFromJsonAsync<List<Befizete>>(url);
                dgrUsers.ItemsSource = befizetesek;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}