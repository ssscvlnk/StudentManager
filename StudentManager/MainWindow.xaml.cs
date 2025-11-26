
using System.Windows;
using System.Data;
using Microsoft.Data.Sqlite;

namespace StudentManager
{
    public partial class MainWindow : Window
    {
        private const string ConnectionString = @"Data Source=C:\Users\User2780\Desktop\Students.db";
        public MainWindow()
        {
            InitializeComponent();
            try
            {
                LoadData();
            } catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var name = InputName.Text?.Trim();
            if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Введите имя перед добавлением.",
                        "Внимание",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }
            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();
                using var command = new SqliteCommand($"INSERT INTO Students (Name) VALUES ($name);", connection);
                command.Parameters.AddWithValue("$name", name);
                command.ExecuteNonQuery();
                LoadData();
                InputName.Clear();
            } catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridPeople.SelectedItem is not DataRowView row)
            {
                MessageBox.Show("Введите запись для удаления.",
                       "Внимание",
                       MessageBoxButton.OK,
                       MessageBoxImage.Information);
                return;
            }
            long idLong;
            try
            {
                idLong = Convert.ToInt64(row["ID"]);
            }
            catch
            {
                MessageBox.Show($"Не удалось прочитать ID выбранной записи.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var answer = MessageBox.Show($"Удалить запись с ID = {idLong}?",
                "Подтвердите удаление",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes) return;
            try
            {
                //var row = (DataRowView)DataGridPeople.SelectedItem;
                //long id = Convert.ToInt64(row["ID"]);
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();
                using var command = new SqliteCommand($"DELETE FROM Students WHERE ID = $ID;", connection);
                command.Parameters.AddWithValue("$ID", idLong);
                var affected = command.ExecuteNonQuery();
                if (affected == 0)
                {
                    MessageBox.Show("Ничего не удалено (запись не найдена).",
                       "Информация",
                       MessageBoxButton.OK,
                       MessageBoxImage.Information);
                }
                LoadData();
            } catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                   "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }   
        }
        private void LoadData()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            using var command = new SqliteCommand("SELECT Id, Name FROM Students ORDER BY ID;", connection);
            using var reader = command.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);
            DataGridPeople.ItemsSource = dt.DefaultView;
        }
    }
}