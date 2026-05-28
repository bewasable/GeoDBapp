using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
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

namespace Geo
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string connectionBase = @"Data Source=LAPTOP-CANEL8F1;Integrated Security=True";
        string dbName = "geo";

        string DbConnection => connectionBase + $";Initial Catalog={dbName}";
        string MasterConnection => connectionBase + $";Initial Catalog=master";
        public MainWindow()
        {
            InitializeComponent();
        }

        // 🔹 Получение строки подключения
        private string GetMasterConnection()
        {
            return connectionBase + ";Initial Catalog=master";
        }

        private string GetDbConnection()
        {
            return connectionBase + $";Initial Catalog={dbName}";
        }

        // 🔥 ПОДКЛЮЧЕНИЕ (кнопка)
        private void Connect(object sender, RoutedEventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection))
                {
                    conn.Open();
                }

                txtStatus.Text = "Подключено";
                txtStatus.Background = System.Windows.Media.Brushes.LightGreen;

                LoadProjects();
            }
            catch
            {
                txtStatus.Text = "Не подключено";
                txtStatus.Background = System.Windows.Media.Brushes.IndianRed;
            }
        }

        private bool TablesExist()
        {
            using (SqlConnection conn = new SqlConnection(GetDbConnection()))
            {
                conn.Open();

                var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='Projects'", conn);

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }

        private bool DatabaseExists()
        {
            using (SqlConnection conn = new SqlConnection(MasterConnection))
            {
                conn.Open();

                var cmd = new SqlCommand(
                    $"SELECT db_id('{dbName}')", conn);

                return cmd.ExecuteScalar() != DBNull.Value;
            }
        }

        // 🔥 ГЕНЕРАЦИЯ ДАННЫХ
        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool dbExists = DatabaseExists();

                if (!dbExists)
                {
                    // 🔴 1. БД нет
                    CreateDatabase();
                    CreateTables();
                    FillData();

                    MessageBox.Show("БД создана и заполнена");
                }
                else
                {
                    bool tablesExist = false;

                    try
                    {
                        tablesExist = TablesExist();
                    }
                    catch
                    {
                        tablesExist = false;
                    }

                    if (!tablesExist)
                    {
                        // 🔴 2. БД есть, таблиц нет
                        CreateTables();
                        FillData();

                        MessageBox.Show("Таблицы созданы и заполнены");
                    }
                    else
                    {
                        // 🔴 3. Всё есть → просто добавляем
                        FillData();

                        MessageBox.Show("Добавлены новые данные");
                    }
                }

                txtStatus.Text = "Подключено";
                txtStatus.Background = Brushes.LightGreen;

                LoadProjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 🔹 СОЗДАНИЕ БД
        private void CreateDatabase()
        {
            using (SqlConnection conn = new SqlConnection(GetMasterConnection()))
            {
                conn.Open();

                string sql = $"IF DB_ID('{dbName}') IS NULL CREATE DATABASE [{dbName}]";
                new SqlCommand(sql, conn).ExecuteNonQuery();
            }
        }

        // 🔹 СОЗДАНИЕ ТАБЛИЦ
        private void CreateTables()
        {
            using (SqlConnection conn = new SqlConnection(GetDbConnection()))
            {
                conn.Open();

                string sql = @"IF OBJECT_ID('Projects') IS NULL
CREATE TABLE Projects (
id_project INT IDENTITY(1,1) PRIMARY KEY,
name NVARCHAR(100)
);

IF OBJECT_ID('Areas') IS NULL
CREATE TABLE Areas (
id_area INT IDENTITY(1,1) PRIMARY KEY,
name NVARCHAR(100),
id_project INT FOREIGN KEY REFERENCES Projects(id_project) ON DELETE CASCADE
);

IF OBJECT_ID('Wells') IS NULL
CREATE TABLE Wells (
id_well INT IDENTITY(1,1) PRIMARY KEY,
well_number NVARCHAR(50),
id_area INT FOREIGN KEY REFERENCES Areas(id_area) ON DELETE CASCADE
);

IF OBJECT_ID('Intervals') IS NULL
CREATE TABLE Intervals (
id_interval INT IDENTITY(1,1) PRIMARY KEY,
depth_from FLOAT,
depth_to FLOAT,
id_well INT FOREIGN KEY REFERENCES Wells(id_well) ON DELETE CASCADE
);

IF OBJECT_ID('Measurements') IS NULL
CREATE TABLE Measurements (
id_measurement INT IDENTITY(1,1) PRIMARY KEY,
measurement_type NVARCHAR(100),
value FLOAT,
unit NVARCHAR(50),
measurement_date DATE,
id_interval INT FOREIGN KEY REFERENCES Intervals(id_interval) ON DELETE CASCADE
);
";

new SqlCommand(sql, conn).ExecuteNonQuery();
}
}
        // 🔹 ЗАПОЛНЕНИЕ ДАННЫМИ
        private void FillData()
        {
            using (SqlConnection conn = new SqlConnection(GetDbConnection()))
            {
                conn.Open();
                Random rnd = new Random();

                for (int p = 1; p <= 2; p++)
                {
                    var cmdP = new SqlCommand(
                        "INSERT INTO Projects(name) OUTPUT INSERTED.id_project VALUES(@name)", conn);
                    cmdP.Parameters.AddWithValue("@name", $"Проект тест{p}");
                    int projectId = (int)cmdP.ExecuteScalar();

                    for (int a = 1; a <= 2; a++)
                    {
                        var cmdA = new SqlCommand(
                            "INSERT INTO Areas(name,id_project) OUTPUT INSERTED.id_area VALUES(@name,@p)", conn);
                        cmdA.Parameters.AddWithValue("@name", $"Площадь {p}-{a}");
                        cmdA.Parameters.AddWithValue("@p", projectId);
                        int areaId = (int)cmdA.ExecuteScalar();

                        for (int w = 1; w <= 2; w++)
                        {
                            var cmdW = new SqlCommand(
                                "INSERT INTO Wells(well_number,id_area) OUTPUT INSERTED.id_well VALUES(@num,@a)", conn);
                            cmdW.Parameters.AddWithValue("@num", $"Скв-{w}");
                            cmdW.Parameters.AddWithValue("@a", areaId);
                            int wellId = (int)cmdW.ExecuteScalar();

                            var cmdI = new SqlCommand(
                                "INSERT INTO Intervals(depth_from,depth_to,id_well) OUTPUT INSERTED.id_interval VALUES(0,100,@w)", conn);
                            cmdI.Parameters.AddWithValue("@w", wellId);
                            int intervalId = (int)cmdI.ExecuteScalar();

                            for (int m = 0; m < 5; m++)
                            {
                                var cmdM = new SqlCommand(
                                    "INSERT INTO Measurements(measurement_type,value,unit,measurement_date,id_interval) VALUES('Гамма',@v,'ед.',GETDATE(),@i)", conn);

                                cmdM.Parameters.AddWithValue("@v", rnd.Next(1, 100));
                                cmdM.Parameters.AddWithValue("@i", intervalId);

                                cmdM.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
        }

        // 🔹 ЗАГРУЗКА ПРОЕКТОВ
        private void LoadProjects()
        {
            using (SqlConnection conn = new SqlConnection(GetDbConnection()))
            {
                DataTable dt = new DataTable();
                new SqlDataAdapter("SELECT * FROM Projects", conn).Fill(dt);

                comboProjects.ItemsSource = dt.DefaultView;
                comboProjects.DisplayMemberPath = "name";
                comboProjects.SelectedValuePath = "id_project";
            }
        }

        // 🔹 ПЛОЩАДИ
        private void comboProjects_SelectionChanged(object sender, EventArgs e)
        {
            if (comboProjects.SelectedValue == null) return;

            using (SqlConnection conn = new SqlConnection(GetDbConnection()))
            {
                DataTable dt = new DataTable();

                new SqlDataAdapter(
                    $"SELECT * FROM Areas WHERE id_project={comboProjects.SelectedValue}", conn)
                    .Fill(dt);

                listAreas.ItemsSource = dt.DefaultView;
                listAreas.DisplayMemberPath = "name";
                listAreas.SelectedValuePath = "id_area";
            }
        }

        // 🔹 СКВАЖИНЫ
        private void listAreas_SelectionChanged(object sender, EventArgs e)
        {
            if (listAreas.SelectedValue == null) return;

            using (SqlConnection conn = new SqlConnection(GetDbConnection()))
            {
                DataTable dt = new DataTable();

                new SqlDataAdapter(
                    $"SELECT * FROM Wells WHERE id_area={listAreas.SelectedValue}", conn)
                    .Fill(dt);

                listWells.ItemsSource = dt.DefaultView;
                listWells.DisplayMemberPath = "well_number";
                listWells.SelectedValuePath = "id_well";
            }
            DrawAreaScheme(Convert.ToInt32(listAreas.SelectedValue));
        }

        // 🔹 ИНТЕРВАЛЫ
        private void listWells_SelectionChanged(object sender, EventArgs e)
        {
            if (listWells.SelectedValue == null) return;

            using (SqlConnection conn = new SqlConnection(GetDbConnection()))
            {
                DataTable dt = new DataTable();

                new SqlDataAdapter(
                    $"SELECT id_interval, CONCAT(depth_from, ' - ', depth_to) AS name FROM Intervals WHERE id_well={listWells.SelectedValue}", conn)
                    .Fill(dt);

                listIntervals.ItemsSource = dt.DefaultView;
                listIntervals.DisplayMemberPath = "name";
                listIntervals.SelectedValuePath = "id_interval";
            }
        }

        // 🔹 ИЗМЕРЕНИЯ
        private void listIntervals_SelectionChanged(object sender, EventArgs e)
        {
            if (listIntervals.SelectedValue == null) return;

            using (SqlConnection conn = new SqlConnection(GetDbConnection()))
            {
                DataTable dt = new DataTable();

                new SqlDataAdapter(
                    $"SELECT * FROM Measurements WHERE id_interval={listIntervals.SelectedValue}", conn)
                    .Fill(dt);

                dataGridMeasurements.ItemsSource = dt.DefaultView;
            }
            DrawGraph(Convert.ToInt32(listIntervals.SelectedValue));
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (listIntervals.SelectedValue == null)
            {
                MessageBox.Show("Выберите интервал");
                return;
            }

            AddMeasurementWindow window = new AddMeasurementWindow(
                GetDbConnection(),
                Convert.ToInt32(listIntervals.SelectedValue)
            );

            window.ShowDialog();

            // обновляем таблицу после добавления
            listIntervals_SelectionChanged(null, null);
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridMeasurements.SelectedItem == null)
            {
                MessageBox.Show("Выберите измерение");
                return;
            }

            DataRowView row = (DataRowView)dataGridMeasurements.SelectedItem;

            int id = Convert.ToInt32(row["id_measurement"]);
            string type = row["measurement_type"].ToString();
            double value = Convert.ToDouble(row["value"]);
            string unit = row["unit"].ToString();

            EditMeasurementWindow window = new EditMeasurementWindow(
                GetDbConnection(),
                id,
                type,
                value,
                unit
            );

            window.ShowDialog();

            // 🔄 обновление таблицы
            listIntervals_SelectionChanged(null, null);
        }

        private void DrawAreaScheme(int areaId)
        {
            try
            {
                areaCanvas.Children.Clear();

                Random rnd = new Random(areaId);

                Polygon polygon = new Polygon();

                polygon.Stroke = Brushes.DarkBlue;
                polygon.Fill = Brushes.LightBlue;
                polygon.StrokeThickness = 2;

                PointCollection points = new PointCollection();

                int type = areaId % 3;

                // 🔹 разные схемы
                if (type == 0)
                {
                    points.Add(new Point(20, 20));
                    points.Add(new Point(180, 20));
                    points.Add(new Point(160, 80));
                    points.Add(new Point(40, 100));
                }
                else if (type == 1)
                {
                    points.Add(new Point(50, 10));
                    points.Add(new Point(190, 60));
                    points.Add(new Point(140, 110));
                    points.Add(new Point(20, 90));
                }
                else
                {
                    points.Add(new Point(30, 30));
                    points.Add(new Point(170, 20));
                    points.Add(new Point(190, 90));
                    points.Add(new Point(100, 110));
                    points.Add(new Point(20, 80));
                }

                polygon.Points = points;

                areaCanvas.Children.Add(polygon);

                // 🔹 точки
                foreach (Point p in points)
                {
                    Ellipse point = new Ellipse();

                    point.Width = 6;
                    point.Height = 6;
                    point.Fill = Brushes.Red;

                    Canvas.SetLeft(point, p.X - 3);
                    Canvas.SetTop(point, p.Y - 3);

                    areaCanvas.Children.Add(point);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка построения схемы:\n" + ex.Message);
            }
        }

        private void DrawGraph(int intervalId)
        {
            try
            {
                graphCanvas.Children.Clear();

                using (SqlConnection conn = new SqlConnection(GetDbConnection()))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT value FROM Measurements WHERE id_interval=@id",
                        conn);

                    cmd.Parameters.AddWithValue("@id", intervalId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    List<double> values = new List<double>();

                    while (reader.Read())
                    {
                        values.Add(Convert.ToDouble(reader["value"]));
                    }

                    if (values.Count < 2)
                        return;

                    double max = values.Max();

                    Polyline line = new Polyline();

                    line.Stroke = Brushes.DarkBlue;
                    line.StrokeThickness = 2;

                    for (int i = 0; i < values.Count; i++)
                    {
                        double x = 20 + i * 40;

                        double y = 100 - (values[i] / max * 80);

                        line.Points.Add(new Point(x, y));

                        Ellipse point = new Ellipse();

                        point.Width = 6;
                        point.Height = 6;
                        point.Fill = Brushes.Red;

                        Canvas.SetLeft(point, x - 3);
                        Canvas.SetTop(point, y - 3);

                        graphCanvas.Children.Add(point);
                    }

                    graphCanvas.Children.Add(line);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка построения графика:\n" + ex.Message);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить выбранный элемент?",
                "Подтверждение",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            using (SqlConnection conn = new SqlConnection(GetDbConnection()))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.Transaction = tran;

                    // 🔴 ИЗМЕРЕНИЕ
                    if (dataGridMeasurements.SelectedItem != null)
                    {
                        DataRowView row = (DataRowView)dataGridMeasurements.SelectedItem;
                        int id = Convert.ToInt32(row["id_measurement"]);

                        cmd.CommandText = "DELETE FROM Measurements WHERE id_measurement=@id";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    // 🔴 ИНТЕРВАЛ
                    else if (listIntervals.SelectedValue != null)
                    {
                        int id = Convert.ToInt32(listIntervals.SelectedValue);

                        cmd.CommandText = "DELETE FROM Measurements WHERE id_interval=@id";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "DELETE FROM Intervals WHERE id_interval=@id";
                        cmd.ExecuteNonQuery();
                    }

                    // 🔴 СКВАЖИНА
                    else if (listWells.SelectedValue != null)
                    {
                        int id = Convert.ToInt32(listWells.SelectedValue);

                        cmd.CommandText = @"
DELETE FROM Measurements WHERE id_interval IN 
(SELECT id_interval FROM Intervals WHERE id_well=@id);
DELETE FROM Intervals WHERE id_well=@id;
DELETE FROM Wells WHERE id_well=@id;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    // 🔴 ПЛОЩАДЬ
                    else if (listAreas.SelectedValue != null)
                    {
                        int id = Convert.ToInt32(listAreas.SelectedValue);

                        cmd.CommandText = @"
DELETE FROM Measurements WHERE id_interval IN (
    SELECT id_interval FROM Intervals WHERE id_well IN (
        SELECT id_well FROM Wells WHERE id_area=@id
    )
);
DELETE FROM Intervals WHERE id_well IN (
    SELECT id_well FROM Wells WHERE id_area=@id
);
DELETE FROM Wells WHERE id_area=@id;
DELETE FROM Areas WHERE id_area=@id;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    // 🔴 ПРОЕКТ
                    else if (comboProjects.SelectedValue != null)
                    {
                        int id = Convert.ToInt32(comboProjects.SelectedValue);

                        cmd.CommandText = @"
DELETE FROM Measurements WHERE id_interval IN (
    SELECT id_interval FROM Intervals WHERE id_well IN (
        SELECT id_well FROM Wells WHERE id_area IN (
            SELECT id_area FROM Areas WHERE id_project=@id
        )
    )
);
DELETE FROM Intervals WHERE id_well IN (
    SELECT id_well FROM Wells WHERE id_area IN (
        SELECT id_area FROM Areas WHERE id_project=@id
    )
);
DELETE FROM Wells WHERE id_area IN (
    SELECT id_area FROM Areas WHERE id_project=@id
);
DELETE FROM Areas WHERE id_project=@id;
DELETE FROM Projects WHERE id_project=@id;";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        MessageBox.Show("Ничего не выбрано");
                        return;
                    }

                    // ✅ фиксируем
                    tran.Commit();

                    LoadProjects();
                    dataGridMeasurements.ItemsSource = null;

                    MessageBox.Show("Удалено");
                }
                catch (Exception ex)
                {
                    // ❌ откат если ошибка
                    tran.Rollback();
                    MessageBox.Show("Ошибка:\n" + ex.Message);
                }
            }
        }
    }
}
