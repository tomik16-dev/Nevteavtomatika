using System;
using System.Windows;

namespace NefteAvtomatika
{
    public partial class EmployeeDialog : Window
    {
        public Employee Employee { get; private set; }
        private bool isEdit;

        // Конструктор для ДОБАВЛЕНИЯ
        public EmployeeDialog()
        {
            InitializeComponent();
            isEdit = false;
            Title = "Добавить сотрудника";
            dpHireDate.SelectedDate = DateTime.Today;
            LoadDepartments();
        }

        // Конструктор для РЕДАКТИРОВАНИЯ
        public EmployeeDialog(Employee emp)
        {
            InitializeComponent();
            isEdit = true;
            Title = "Изменить сотрудника";
            LoadDepartments();

            // Заполнить поля
            tbLastName.Text    = emp.LastName;
            tbFirstName.Text   = emp.FirstName;
            tbMiddleName.Text  = emp.MiddleName;
            tbPosition.Text    = emp.Position;
            tbPhone.Text       = emp.Phone;
            dpHireDate.SelectedDate = emp.HireDate;
            cbDepartment.SelectedValue = emp.DepartmentId;

            Employee = emp; // сохраняем для обновления Id
        }

        private void LoadDepartments()
        {
            cbDepartment.ItemsSource = DatabaseHelper.GetDepartments();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Простая валидация
            if (string.IsNullOrWhiteSpace(tbLastName.Text) ||
                string.IsNullOrWhiteSpace(tbFirstName.Text) ||
                string.IsNullOrWhiteSpace(tbPosition.Text) ||
                dpHireDate.SelectedDate == null ||
                cbDepartment.SelectedValue == null)
            {
                MessageBox.Show("Заполните все обязательные поля (*).", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int empId = isEdit ? Employee.EmployeeId : 0;

            Employee = new Employee
            {
                EmployeeId   = empId,
                LastName     = tbLastName.Text.Trim(),
                FirstName    = tbFirstName.Text.Trim(),
                MiddleName   = tbMiddleName.Text.Trim(),
                Position     = tbPosition.Text.Trim(),
                Phone        = tbPhone.Text.Trim(),
                HireDate     = dpHireDate.SelectedDate.Value,
                DepartmentId = (int)cbDepartment.SelectedValue
            };

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
