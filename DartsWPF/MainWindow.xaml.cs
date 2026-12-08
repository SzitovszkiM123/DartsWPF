using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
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

namespace DartsWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public class Darts
    {
        public int id { get; set; }
        public string name { get; set; }
        public string birth_date { get; set; }
        public int world_ch_won { get; set; }
        public string profile_url { get; set; }
        public string image_url { get; set; }
        public Darts(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url)
        {
            this.id = id;
            this.name = name;
            this.birth_date = birth_date;
            this.world_ch_won = world_ch_won;
            this.profile_url = profile_url;
            this.image_url = image_url;
        }
    }
    public partial class MainWindow : Window
    {
        HttpClient client = new HttpClient();
        List<Darts> darts = new List<Darts>();

        private readonly string url = "http://darts.sulla.hu/darts";
        public MainWindow()
        {
            InitializeComponent();   
        }
        private async void load()
        {
            try
            {
                darts = await client.GetFromJsonAsync<List<Darts>>(url);
                dgrid.ItemsSource = darts;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void betoltes(object sender, RoutedEventArgs e)
        {
            try {
                load();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void valtoz(object sender, SelectionChangedEventArgs e)
        {
            Darts d = (Darts)dgrid.SelectedItem;
            if (d == null) return;

            kep.Source = new BitmapImage(new Uri(d.image_url));
            nev.Content = d.name;
            vbgyoz.Text = d.world_ch_won.ToString();
        }

        private void hozzaadas_sajatmagam(object sender, RoutedEventArgs e)
        {
            Darts player = new Darts(-1, "Szitovszki Máté", "2007-08-10", 9999999, "https://hu.wikipedia.org/wiki/Wikip%C3%A9dia", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT8YSPME75vhwy9PoTawrKhHOCS8b21Hv3MX3Es4SBxQw&s=10");
            client.PostAsJsonAsync(url, player);
            load();
        }
        private async void torles(object sender, RoutedEventArgs e)
        {
            if (dgrid.SelectedItem is not Darts selected)
            {
                MessageBox.Show("Válassz ki egy játékost a törléshez!");
                return;
            }

            var valasz = MessageBox.Show(
                $"Biztosan törölni szeretnéd:?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                HttpResponseMessage response = await client.DeleteAsync($"{url}/{selected.id}");
                response.EnsureSuccessStatusCode();
                kep.Source = null;
                load();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private async void mentes(object sender, RoutedEventArgs e)
        {
            Darts d = (Darts)dgrid.SelectedItem;
            d.world_ch_won = int.Parse(vbgyoz.Text);
            await client.PutAsJsonAsync($"{url}/{d.id}", d);
            load();
        }
    }
}