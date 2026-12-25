using System;
using System.Windows.Forms;

namespace Tyuiu.PopovAA.Sprint7
{
    public partial class FormEmployee_PAA : Form
    {
        public string[] Employee { get; private set; }

        private string employeeId = "";

        public FormEmployee_PAA()
        {
            InitializeComponent();

            buttonSave_PAA.Click += buttonSave_PAA_Click;
            buttonCancel_PAA.Click += buttonCancel_PAA_Click;
        }

        // Конструктор для редактирования
        public FormEmployee_PAA(string[] employee) : this()
        {
            employeeId = employee[0];

            textBoxLastName_PAA.Text = employee[1];
            textBoxFirstName_PAA.Text = employee[2];
            textBoxMiddleName_PAA.Text = employee[3];
            textBoxAddress_PAA.Text = employee[4]; 
            textBoxPhone_PAA.Text = employee[5];

            DateTime birthDate;
            if (DateTime.TryParse(employee[6], out birthDate))
                dateTimePickerBirth_PAA.Value = birthDate;

            textBoxPosition_PAA.Text = employee[7];
            comboBoxDepartment_PAA.Text = employee[8];

            DateTime hireDate;
            if (DateTime.TryParse(employee[9], out hireDate))
                dateTimePickerHire_PAA.Value = hireDate;

            comboBoxEducation_PAA.Text = employee[10];
            textBoxSalary_PAA.Text = employee[11];
        }

        private void buttonSave_PAA_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLastName_PAA.Text) ||
                string.IsNullOrWhiteSpace(textBoxFirstName_PAA.Text) ||
                string.IsNullOrWhiteSpace(textBoxSalary_PAA.Text))
            {
                MessageBox.Show("Заполните фамилию, имя и оклад.");
                return;
            }

            double salary;

            if (!double.TryParse(textBoxSalary_PAA.Text, out salary) || salary < 0)
            {
                MessageBox.Show("Введите корректный оклад.");
                return;
            }

            Employee = new string[]
            {
                employeeId,
                textBoxLastName_PAA.Text,
                textBoxFirstName_PAA.Text,
                textBoxMiddleName_PAA.Text,
                textBoxAddress_PAA.Text,
                textBoxPhone_PAA.Text,
                dateTimePickerBirth_PAA.Value.ToString("dd.MM.yyyy"),
                textBoxPosition_PAA.Text,
                comboBoxDepartment_PAA.Text,
                dateTimePickerHire_PAA.Value.ToString("dd.MM.yyyy"),
                comboBoxEducation_PAA.Text,
                textBoxSalary_PAA.Text
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_PAA_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
