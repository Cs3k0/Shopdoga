using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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

namespace Shopdoga
{
    /// <summary>
    /// Interaction logic for UjRendelesAblak.xaml
    /// </summary>
    public partial class UjRendelesAblak : Window
    {
        private string connection = "";
        public UjRendelesAblak(string kapcsolatString)
        {
            InitializeComponent();
            connection = kapcsolatString;
            Betoltes();
        }
        private void Betoltes()
        {
            var kapcsolat = new MySqlConnection(connection);
            kapcsolat.Open();

            try
            {
                string nevLekerdezes = "SELECT * FROM customers WHERE IsActive = 1";
                var nevAdapter = new MySqlDataAdapter(nevLekerdezes, connection);
                var nevTabla = new DataTable();
                nevAdapter.Fill(nevTabla);
                comboCustomer.ItemsSource = nevTabla.DefaultView;

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt:\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int quantity;
            bool success = Int32.TryParse(quantityBox.Text, out quantity);
            if (comboCustomer.SelectedValue == null || string.IsNullOrEmpty(productBox.Text) || string.IsNullOrEmpty(quantityBox.Text) || success == false || string.IsNullOrEmpty(datePick.Text))
            {
                MessageBox.Show("Minden mezőt ki kell tölteni!!!!!!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            int curtomerID = Convert.ToInt32(comboCustomer.SelectedValue);
            var product = productBox.Text.ToString();
            var date = Convert.ToDateTime(datePick.Text);
            bool delivered;
            if (kiszallitva.IsChecked == true)
            {
                delivered = true;
            }
            else
            {
                delivered = false;
            }



            try
            {
                var kapcsolat = new MySqlConnection(connection);
                kapcsolat.Open();

                string parancs = "INSERT INTO orders(CustomerId, Product, Quantity, OrderDate, Delivered) " +
                 "VALUES(@customerId, @product, @quantity, @orderDate, @delivered)";
                var cmd = new MySqlCommand(parancs, kapcsolat);
                cmd.Parameters.AddWithValue("@customerId", curtomerID);
                cmd.Parameters.AddWithValue("@product", product);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.Parameters.AddWithValue("@orderDate", date);
                cmd.Parameters.AddWithValue("@delivered", delivered);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Sikeres mentés", "Mentés", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt\n:" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }




    }
}
