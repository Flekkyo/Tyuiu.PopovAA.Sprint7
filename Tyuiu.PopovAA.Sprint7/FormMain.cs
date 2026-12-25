using Tyuiu.PopovAA.Sprint7.Lib;
using System.IO;
using System.Text;
namespace Tyuiu.PopovAA.Sprint7
{
    public partial class FormMain_PAA : Form
    {
        DataService ds = new DataService();
        public FormMain_PAA()
        {
            InitializeComponent();

            dataGridViewEmployees_PAA.ColumnCount = 12;

            string[] columnNames =
            {
                "ID",
                "Фамилия",
                "Имя",
                "Отчество",
                "Адрес",
                "Телефон",
                "Дата рождения",
                "Должность",
                "Подразделение",
                "Дата зачисления",
                "Образование",
                "Оклад"
            };

            for (int i = 0; i < columnNames.Length; i++)
            {
                dataGridViewEmployees_PAA.Columns[i].HeaderText = columnNames[i];
            }

            string[] employee =
            {
                "1", "Иванов", "Иван", "Иванович",
                "г. Тюмень", "+79000000000",
                "15.05.2000", "Программист", "IT",
                "01.09.2023", "Высшее", "50000"
            };

            ds.AddEmployee(employee);

            string[,] employees = ds.GetEmployees();

            int rows = employees.GetLength(0);
            int columns = employees.GetLength(1);

            dataGridViewEmployees_PAA.RowCount = rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewEmployees_PAA.Rows[i].Cells[j].Value = employees[i, j];
                }
            }
        }

        private void buttonAddEmployee_PAA_Click(object sender, EventArgs e)
        {
            FormEmployee_PAA form = new FormEmployee_PAA();

            if (form.ShowDialog() == DialogResult.OK)
            {
                string[] employee = form.Employee;

                employee[0] = (ds.GetCount() + 1).ToString();

                ds.AddEmployee(employee);

                string[,] employees = ds.GetEmployees();

                dataGridViewEmployees_PAA.Rows.Clear();

                for (int i = 0; i < employees.GetLength(0); i++)
                {
                    object[] row = new object[employees.GetLength(1)];

                    for (int j = 0; j < employees.GetLength(1); j++)
                    {
                        row[j] = employees[i, j];
                    }

                    dataGridViewEmployees_PAA.Rows.Add(row);
                }
            }
        }

        private void buttonDeleteEmployee_PAA_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees_PAA.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            int rowIndex = dataGridViewEmployees_PAA.SelectedRows[0].Index;

            DialogResult result = MessageBox.Show(
                "Удалить выбранного сотрудника?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ds.DeleteEmployee(rowIndex);

                string[,] employees = ds.GetEmployees();

                dataGridViewEmployees_PAA.Rows.Clear();

                for (int i = 0; i < employees.GetLength(0); i++)
                {
                    object[] row = new object[employees.GetLength(1)];

                    for (int j = 0; j < employees.GetLength(1); j++)
                    {
                        row[j] = employees[i, j];
                    }

                    dataGridViewEmployees_PAA.Rows.Add(row);
                }
            }
        }

        private void buttonEditEmployee_PAA_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees_PAA.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            int rowIndex = dataGridViewEmployees_PAA.SelectedRows[0].Index;

            string[,] employees = ds.GetEmployees();

            string[] employee = new string[employees.GetLength(1)];

            for (int j = 0; j < employees.GetLength(1); j++)
            {
                employee[j] = employees[rowIndex, j];
            }

            FormEmployee_PAA form = new FormEmployee_PAA(employee);

            if (form.ShowDialog() == DialogResult.OK)
            {
                ds.EditEmployee(rowIndex, form.Employee);

                employees = ds.GetEmployees();

                dataGridViewEmployees_PAA.Rows.Clear();

                for (int i = 0; i < employees.GetLength(0); i++)
                {
                    object[] row = new object[employees.GetLength(1)];

                    for (int j = 0; j < employees.GetLength(1); j++)
                    {
                        row[j] = employees[i, j];
                    }

                    dataGridViewEmployees_PAA.Rows.Add(row);
                }
            }
        }

        private void buttonSaveFile_PAA_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                dialog.DefaultExt = "csv";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string[,] employees = ds.GetEmployees();

                    using (StreamWriter writer = new StreamWriter(
                        dialog.FileName, false, Encoding.UTF8))
                    {
                        for (int i = 0; i < employees.GetLength(0); i++)
                        {
                            string[] row = new string[employees.GetLength(1)];

                            for (int j = 0; j < employees.GetLength(1); j++)
                            {
                                row[j] = employees[i, j];
                            }

                            writer.WriteLine(string.Join(";", row));
                        }
                    }

                    MessageBox.Show("Данные успешно сохранены.");
                }
            }
        }

        private void buttonOpenFile_PAA_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string[] lines = File.ReadAllLines(dialog.FileName, Encoding.UTF8);

                    while (ds.GetCount() > 0)
                    {
                        ds.DeleteEmployee(0);
                    }

                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        string[] employee = line.Split(';');

                        if (employee.Length == 12)
                        {
                            ds.AddEmployee(employee);
                        }
                    }

                    string[,] employees = ds.GetEmployees();

                    dataGridViewEmployees_PAA.Rows.Clear();

                    for (int i = 0; i < employees.GetLength(0); i++)
                    {
                        object[] row = new object[employees.GetLength(1)];

                        for (int j = 0; j < employees.GetLength(1); j++)
                        {
                            row[j] = employees[i, j];
                        }

                        dataGridViewEmployees_PAA.Rows.Add(row);
                    }

                    MessageBox.Show("Данные успешно загружены.");
                }
            }
        }

        private void сортироватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ds.SortEmployees();

            string[,] employees = ds.GetEmployees();

            dataGridViewEmployees_PAA.Rows.Clear();

            for (int i = 0; i < employees.GetLength(0); i++)
            {
                object[] row = new object[employees.GetLength(1)];

                for (int j = 0; j < employees.GetLength(1); j++)
                {
                    row[j] = employees[i, j];
                }

                dataGridViewEmployees_PAA.Rows.Add(row);
            }
        }

        private void НайтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string lastName = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите фамилию сотрудника:",
                "Поиск сотрудника");

            if (string.IsNullOrWhiteSpace(lastName))
                return;

            int rowIndex = ds.SearchEmployee(lastName);

            if (rowIndex == -1)
            {
                MessageBox.Show("Сотрудник не найден.");
                return;
            }

            dataGridViewEmployees_PAA.ClearSelection();

            dataGridViewEmployees_PAA.Rows[rowIndex].Selected = true;

            dataGridViewEmployees_PAA.CurrentCell =
                dataGridViewEmployees_PAA.Rows[rowIndex].Cells[1];
        }

        private void фильтрПоПодразделениюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string department = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите название подразделения:",
                "Фильтрация");

            if (string.IsNullOrWhiteSpace(department))
                return;

            string[,] employees = ds.GetEmployees();

            dataGridViewEmployees_PAA.ClearSelection();
            dataGridViewEmployees_PAA.CurrentCell = null;

            int count = 0;

            for (int i = 0; i < employees.GetLength(0); i++)
            {
                bool match = employees[i, 8].Trim().Equals(
                    department.Trim(),
                    StringComparison.OrdinalIgnoreCase);

                dataGridViewEmployees_PAA.Rows[i].Visible = match;

                if (match)
                    count++;
            }

            if (count == 0)
                MessageBox.Show("Сотрудники данного подразделения не найдены.");
        }

        private void показатьВсехToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridViewEmployees_PAA.Rows)
            {
                row.Visible = true;
            }
        }

        private void справкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\n\n" +
            "1. Открыть — загрузить сотрудников из CSV-файла.\n" +
            "2. Сохранить — сохранить данные в CSV-файл.\n" +
            "3. Добавить — создать карточку нового сотрудника.\n" +
            "4. Изменить — отредактировать выбранную запись.\n" +
            "5. Удалить — удалить выбранного сотрудника.\n" +
            "6. Поиск — найти сотрудника по фамилии.\n" +
            "7. Фильтр — отобразить сотрудников выбранного подразделения.\n" +
            "8. Статистика — посмотреть показатели зарплат.",
            "Руководство пользователя",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        }

        private void статистикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int count = ds.GetCount();
            double sum = ds.GetSumSalary();
            double average = ds.GetAverageSalary();
            double min = ds.GetMinSalary(); 
            double max = ds.GetMaxSalary();

            MessageBox.Show(
                $"Количество сотрудников: {count}\n" +
                $"Общий фонд зарплат: {sum:N2} руб.\n" +
                $"Средняя зарплата: {average:N2} руб.\n" +
                $"Минимальная зарплата: {min:N2} руб.\n" +
                $"Максимальная зарплата: {max:N2} руб.",
                "Статистика",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void диаграммаЗарплатToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ds.GetCount() == 0)
            {
                MessageBox.Show("Нет данных для построения диаграммы.");
                return;
            }

            FormStatistics_PAA form = new FormStatistics_PAA(ds.GetEmployees());

            form.ShowDialog();
        }
    }
}
