using System.Windows;

namespace NefteAvtomatika
{
    public partial class DepartmentDialog : Window
    {
        public Department Department { get; private set; }
        private bool isEdit;

        public DepartmentDialog()
        {
            InitializeComponent();
            isEdit = false;
            Title = "Добавить отдел";
        }

        public DepartmentDialog(Department dep)
        {
            InitializeComponent();
            isEdit = true;
            Title = "Изменить отдел";
            tbName.Text        = dep.Name;
            tbDescription.Text = dep.Description;
            Department = dep;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите название отдела.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int id = isEdit ? Department.DepartmentId : 0;

            Department = new Department
            {
                DepartmentId = id,
                Name         = tbName.Text.Trim(),
                Description  = tbDescription.Text.Trim()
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
