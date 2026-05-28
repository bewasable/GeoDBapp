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
using System.Windows.Shapes;

namespace Geo
{
    /// <summary>
    /// Логика взаимодействия для AddMeasurementWindow.xaml
    /// </summary>
    public partial class AddMeasurementWindow : Window
    {
        string connection;
        int intervalId;

        public AddMeasurementWindow(string conn, int interval)
        {
            InitializeComponent();
            connection = conn;
            intervalId = interval;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    var cmd = new SqlCommand(@"
INSERT INTO Measurements
(measurement_type, value, unit, measurement_date, id_interval)
VALUES (@t, @v, @u, GETDATE(), @i)", conn);

                    cmd.Parameters.AddWithValue("@t", txtType.Text);
                    cmd.Parameters.AddWithValue("@v", Convert.ToDouble(txtValue.Text));
                    cmd.Parameters.AddWithValue("@u", txtUnit.Text);
                    cmd.Parameters.AddWithValue("@i", intervalId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Добавлено");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
