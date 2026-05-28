using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Geo
{
    /// <summary>
    /// Логика взаимодействия для EditMeasurementWindow.xaml
    /// </summary>
    public partial class EditMeasurementWindow : Window
    {
        string connection;
        int measurementId;

        public EditMeasurementWindow(string conn, int id, string type, double value, string unit)
        {
            InitializeComponent();

            connection = conn;
            measurementId = id;

            // 🔥 Заполняем поля
            txtType.Text = type;
            txtValue.Text = value.ToString();
            txtUnit.Text = unit;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    var cmd = new SqlCommand(@"
UPDATE Measurements
SET measurement_type=@t,
    value=@v,
    unit=@u
WHERE id_measurement=@id", conn);

                    cmd.Parameters.AddWithValue("@t", txtType.Text);
                    cmd.Parameters.AddWithValue("@v", Convert.ToDouble(txtValue.Text));
                    cmd.Parameters.AddWithValue("@u", txtUnit.Text);
                    cmd.Parameters.AddWithValue("@id", measurementId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Изменено");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
