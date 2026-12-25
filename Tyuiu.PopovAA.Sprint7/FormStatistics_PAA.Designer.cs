namespace Tyuiu.PopovAA.Sprint7
{
    partial class FormStatistics_PAA
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            chartSalary_PAA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)chartSalary_PAA).BeginInit();
            SuspendLayout();
            // 
            // chartSalary_PAA
            // 
            chartArea1.Name = "ChartArea1";
            chartSalary_PAA.ChartAreas.Add(chartArea1);
            chartSalary_PAA.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartSalary_PAA.Legends.Add(legend1);
            chartSalary_PAA.Location = new Point(0, 0);
            chartSalary_PAA.Name = "chartSalary_PAA";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartSalary_PAA.Series.Add(series1);
            chartSalary_PAA.Size = new Size(800, 450);
            chartSalary_PAA.TabIndex = 0;
            chartSalary_PAA.Text = "chart1";
            // 
            // FormStatistics_PAA
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chartSalary_PAA);
            Name = "FormStatistics_PAA";
            Text = "Диаграмма зарплат";
            ((System.ComponentModel.ISupportInitialize)chartSalary_PAA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartSalary_PAA;
    }
}