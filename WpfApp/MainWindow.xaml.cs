using System;
using System.Windows;

namespace NefteAvtomatika
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CheckConnection();
        }

        // =============================================
        // Проверка соединения при запуске
        // =============================================
        private void CheckConnection()
        {
            if (DatabaseHelper.TestConnection())
            {
                LoadEmployees();
                LoadDepartments();
                SetStatus("Подключено к базе данных.");
            }
            else
            {
                SetStatus("⚠ Нет подключения к БД. Настройте строку подключения.");
                MessageBox.Show(
                    "Не удалось подключиться к базе данных.\n\n" +
                    "Нажмите кнопку «⚙ Подключение» и введите корректную строку подключения.",
                    "Нет соединения", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // =============================================
        // Загрузка данных
        // =============================================
        private void LoadEmployees()
        {
            try
            {
                dgEmployees.ItemsSource = DatabaseHelper.GetEmployees();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка загрузки сотрудников", ex);
            }
        }

        private void LoadDepartments()
        {
            try
            {
                dgDepartments.ItemsSource = DatabaseHelper.GetDepartments();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка загрузки отделов", ex);
            }
        }

        // =============================================
        // КНОПКИ — СОТРУДНИКИ
        // =============================================

        private void BtnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new EmployeeDialog();
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    DatabaseHelper.AddEmployee(dlg.Employee);
                    LoadEmployees();
                    SetStatus($"Сотрудник «{dlg.Employee.FullName}» добавлен.");
                }
                catch (Exception ex) { ShowError("Ошибка добавления", ex); }
            }
        }

        private void BtnEditEmployee_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgEmployees.SelectedItem as Employee;
            if (selected == null) { MessageBox.Show("Выберите сотрудника.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information); return; }

            var dlg = new EmployeeDialog(selected);
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    DatabaseHelper.UpdateEmployee(dlg.Employee);
                    LoadEmployees();
                    SetStatus($"Данные сотрудника «{dlg.Employee.FullName}» обновлены.");
                }
                catch (Exception ex) { ShowError("Ошибка сохранения", ex); }
            }
        }

        private void BtnDeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgEmployees.SelectedItem as Employee;
            if (selected == null) { MessageBox.Show("Выберите сотрудника.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information); return; }

            var res = MessageBox.Show(
                $"Удалить сотрудника «{selected.FullName}»?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteEmployee(selected.EmployeeId);
                    LoadEmployees();
                    SetStatus($"Сотрудник «{selected.FullName}» удалён.");
                }
                catch (Exception ex) { ShowError("Ошибка удаления", ex); }
            }
        }

        private void BtnRefreshEmployees_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployees();
            SetStatus("Список сотрудников обновлён.");
        }

        // =============================================
        // КНОПКИ — ОТДЕЛЫ
        // =============================================

        private void BtnAddDepartment_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new DepartmentDialog();
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    DatabaseHelper.AddDepartment(dlg.Department);
                    LoadDepartments();
                    SetStatus($"Отдел «{dlg.Department.Name}» добавлен.");
                }
                catch (Exception ex) { ShowError("Ошибка добавления", ex); }
            }
        }

        private void BtnEditDepartment_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgDepartments.SelectedItem as Department;
            if (selected == null) { MessageBox.Show("Выберите отдел.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information); return; }

            var dlg = new DepartmentDialog(selected);
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    DatabaseHelper.UpdateDepartment(dlg.Department);
                    LoadDepartments();
                    SetStatus($"Отдел «{dlg.Department.Name}» обновлён.");
                }
                catch (Exception ex) { ShowError("Ошибка сохранения", ex); }
            }
        }

        private void BtnDeleteDepartment_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgDepartments.SelectedItem as Department;
            if (selected == null) { MessageBox.Show("Выберите отдел.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information); return; }

            var res = MessageBox.Show(
                $"Удалить отдел «{selected.Name}»?\n(Невозможно, если в отделе есть сотрудники)",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (res == MessageBoxResult.Yes)
            {
                try
                {
                    bool ok = DatabaseHelper.DeleteDepartment(selected.DepartmentId);
                    if (!ok)
                    {
                        MessageBox.Show("Нельзя удалить отдел: в нём есть сотрудники.\nСначала переведите или удалите сотрудников.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    LoadDepartments();
                    SetStatus($"Отдел «{selected.Name}» удалён.");
                }
                catch (Exception ex) { ShowError("Ошибка удаления", ex); }
            }
        }

        private void BtnRefreshDepartments_Click(object sender, RoutedEventArgs e)
        {
            LoadDepartments();
            SetStatus("Список отделов обновлён.");
        }

        // =============================================
        // Настройки подключения
        // =============================================
        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new ConnectionDialog();
            if (dlg.ShowDialog() == true)
            {
                CheckConnection();
            }
        }

        // =============================================
        // Вспомогательные методы
        // =============================================
        private void SetStatus(string msg)
        {
            tbStatus.Text = $"{DateTime.Now:HH:mm:ss}  |  {msg}";
        }

        private void ShowError(string title, Exception ex)
        {
            MessageBox.Show($"{ex.Message}", title, MessageBoxButton.OK, MessageBoxImage.Error);
            SetStatus($"⚠ Ошибка: {ex.Message}");
        }
    }
}
