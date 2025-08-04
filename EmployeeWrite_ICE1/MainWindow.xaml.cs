using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Windows;
//using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace EmployeeWrite_ICE1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void ValidateAndWrite_Click(object sender, RoutedEventArgs e)
        {
            var employee = new Employee
            {
                ID = txtID.Text,
                FirstName = txtFirstName.Text,
                Surname = txtSurname.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                Salary = decimal.TryParse(txtSalary.Text, out var salary) ? salary : 0
            };

            var results = new List<ValidationResult>();
            var context = new ValidationContext(employee);
            bool isValid = Validator.TryValidateObject(employee, context, results, true);

            if (!isValid)
            {
                string errorMessages = string.Join("\n", results.Select(r => r.ErrorMessage));
                MessageBox.Show(errorMessages, "Validation Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string filePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees.txt");
            string line = $"{employee.ID},{employee.FirstName},{employee.Surname},{employee.Email},{employee.Phone},{employee.Salary}";

            try
            {
                await File.AppendAllTextAsync(filePath, line + Environment.NewLine);
                MessageBox.Show("Employee data saved!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error writing to file: {ex.Message}", "File Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}