using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using MySql.Data.MySqlClient;

namespace Shopdoga
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string kapcsolatString = "server=localhost;user=root;database=shop;password=;";
        public MainWindow()
        {
            InitializeComponent();
            Betoltes();
        }

        public void Betoltes()
        {
            try
            {
                var kapcsolat = new MySqlConnection(kapcsolatString);
                kapcsolat.Open();
                string sql =  "SELECT c.Name AS Vásárló, o.Product AS Projekt, o.Quantity AS Mennyiség, o.OrderDate AS Dátum, o.Delivered AS Kiszállítva FROM orders o JOIN customers c ON o.CustomerId = c.Id ";

                var adapter = new MySqlDataAdapter(sql, kapcsolat);
                var tabla = new System.Data.DataTable();
                adapter.Fill(tabla);
                dataGridProjektek.ItemsSource = tabla.DefaultView;
                kapcsolat.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt\n:" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            var ablak = new UjRendelesAblak(kapcsolatString);
            ablak.Owner = this;
            ablak.ShowDialog();
            Betoltes();
        }
    }
}
