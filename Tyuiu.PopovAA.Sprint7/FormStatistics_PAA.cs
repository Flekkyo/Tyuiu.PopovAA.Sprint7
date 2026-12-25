using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.PopovAA.Sprint7
{
    public partial class FormStatistics_PAA : Form
    {
        public FormStatistics_PAA(string[,] employees)
        {
            InitializeComponent();

            this.Text = "Диаграмма зарплат";

            chartSalary_PAA.Series.Clear(); 
            chartSalary_PAA.Titles.Clear();

            chartSalary_PAA.Titles.Add("Зарплаты сотрудников");

            Series series = new Series("Оклад");

            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.IsXValueIndexed = true;

            for (int i = 0; i < employees.GetLength(0); i++)
            {
                double salary;

                if (double.TryParse(employees[i, 11], out salary))
                {
                    string name = employees[i, 1] + " " + employees[i, 2];

                    int pointIndex = series.Points.AddY(salary);

                    series.Points[pointIndex].AxisLabel = name;
                    series.Points[pointIndex].Label = salary.ToString("N0");
                }
            }

            chartSalary_PAA.Series.Add(series);

            chartSalary_PAA.ChartAreas[0].AxisX.Title = "Сотрудники";
            chartSalary_PAA.ChartAreas[0].AxisY.Title = "Оклад, руб.";

            chartSalary_PAA.ChartAreas[0].AxisX.Interval = 1;
            chartSalary_PAA.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
        }
    }
}