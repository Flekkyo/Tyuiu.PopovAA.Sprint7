namespace Tyuiu.PopovAA.Sprint7
{
    partial class FormMain_PAA
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStripMain_PAA = new MenuStrip();
            сотрудникиToolStripMenuItem = new ToolStripMenuItem();
            сортироватьToolStripMenuItem = new ToolStripMenuItem();
            наToolStripMenuItem = new ToolStripMenuItem();
            фильтрПоРазделениюToolStripMenuItem = new ToolStripMenuItem();
            показатьВсехToolStripMenuItem = new ToolStripMenuItem();
            статистикаToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            panelActions_PAA = new Panel();
            buttonDeleteEmployee_PAA = new Button();
            buttonEditEmployee_PAA = new Button();
            buttonAddEmployee_PAA = new Button();
            buttonSaveFile_PAA = new Button();
            buttonOpenFile_PAA = new Button();
            dataGridViewEmployees_PAA = new DataGridView();
            диаграммаЗарплатToolStripMenuItem = new ToolStripMenuItem();
            menuStripMain_PAA.SuspendLayout();
            panelActions_PAA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees_PAA).BeginInit();
            SuspendLayout();
            // 
            // menuStripMain_PAA
            // 
            menuStripMain_PAA.Items.AddRange(new ToolStripItem[] { сотрудникиToolStripMenuItem, статистикаToolStripMenuItem, справкаToolStripMenuItem, диаграммаЗарплатToolStripMenuItem });
            menuStripMain_PAA.Location = new Point(0, 0);
            menuStripMain_PAA.Name = "menuStripMain_PAA";
            menuStripMain_PAA.Size = new Size(944, 24);
            menuStripMain_PAA.TabIndex = 0;
            menuStripMain_PAA.Text = "menuStrip1";
            // 
            // сотрудникиToolStripMenuItem
            // 
            сотрудникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { сортироватьToolStripMenuItem, наToolStripMenuItem, фильтрПоРазделениюToolStripMenuItem, показатьВсехToolStripMenuItem });
            сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            сотрудникиToolStripMenuItem.Size = new Size(85, 20);
            сотрудникиToolStripMenuItem.Text = "Сотрудники";
            // 
            // сортироватьToolStripMenuItem
            // 
            сортироватьToolStripMenuItem.Name = "сортироватьToolStripMenuItem";
            сортироватьToolStripMenuItem.Size = new Size(222, 22);
            сортироватьToolStripMenuItem.Text = "Сортировать";
            сортироватьToolStripMenuItem.Click += сортироватьToolStripMenuItem_Click;
            // 
            // наToolStripMenuItem
            // 
            наToolStripMenuItem.Name = "наToolStripMenuItem";
            наToolStripMenuItem.Size = new Size(222, 22);
            наToolStripMenuItem.Text = "Найти";
            наToolStripMenuItem.Click += НайтиToolStripMenuItem_Click;
            // 
            // фильтрПоРазделениюToolStripMenuItem
            // 
            фильтрПоРазделениюToolStripMenuItem.Name = "фильтрПоРазделениюToolStripMenuItem";
            фильтрПоРазделениюToolStripMenuItem.Size = new Size(222, 22);
            фильтрПоРазделениюToolStripMenuItem.Text = "Фильтр по подразделению";
            фильтрПоРазделениюToolStripMenuItem.Click += фильтрПоПодразделениюToolStripMenuItem_Click;
            // 
            // показатьВсехToolStripMenuItem
            // 
            показатьВсехToolStripMenuItem.Name = "показатьВсехToolStripMenuItem";
            показатьВсехToolStripMenuItem.Size = new Size(222, 22);
            показатьВсехToolStripMenuItem.Text = "Показать всех";
            показатьВсехToolStripMenuItem.Click += показатьВсехToolStripMenuItem_Click;
            // 
            // статистикаToolStripMenuItem
            // 
            статистикаToolStripMenuItem.Name = "статистикаToolStripMenuItem";
            статистикаToolStripMenuItem.Size = new Size(80, 20);
            статистикаToolStripMenuItem.Text = "Статистика";
            статистикаToolStripMenuItem.Click += статистикаToolStripMenuItem_Click;
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            справкаToolStripMenuItem.Click += справкаToolStripMenuItem_Click;
            // 
            // panelActions_PAA
            // 
            panelActions_PAA.Controls.Add(buttonDeleteEmployee_PAA);
            panelActions_PAA.Controls.Add(buttonEditEmployee_PAA);
            panelActions_PAA.Controls.Add(buttonAddEmployee_PAA);
            panelActions_PAA.Controls.Add(buttonSaveFile_PAA);
            panelActions_PAA.Controls.Add(buttonOpenFile_PAA);
            panelActions_PAA.Dock = DockStyle.Top;
            panelActions_PAA.Location = new Point(0, 24);
            panelActions_PAA.Name = "panelActions_PAA";
            panelActions_PAA.Size = new Size(944, 57);
            panelActions_PAA.TabIndex = 1;
            // 
            // buttonDeleteEmployee_PAA
            // 
            buttonDeleteEmployee_PAA.Location = new Point(427, 3);
            buttonDeleteEmployee_PAA.Name = "buttonDeleteEmployee_PAA";
            buttonDeleteEmployee_PAA.Size = new Size(100, 50);
            buttonDeleteEmployee_PAA.TabIndex = 0;
            buttonDeleteEmployee_PAA.Text = "Удалить";
            buttonDeleteEmployee_PAA.UseVisualStyleBackColor = true;
            buttonDeleteEmployee_PAA.Click += buttonDeleteEmployee_PAA_Click;
            // 
            // buttonEditEmployee_PAA
            // 
            buttonEditEmployee_PAA.Location = new Point(321, 3);
            buttonEditEmployee_PAA.Name = "buttonEditEmployee_PAA";
            buttonEditEmployee_PAA.Size = new Size(100, 50);
            buttonEditEmployee_PAA.TabIndex = 0;
            buttonEditEmployee_PAA.Text = "Изменить";
            buttonEditEmployee_PAA.UseVisualStyleBackColor = true;
            buttonEditEmployee_PAA.Click += buttonEditEmployee_PAA_Click;
            // 
            // buttonAddEmployee_PAA
            // 
            buttonAddEmployee_PAA.Location = new Point(215, 3);
            buttonAddEmployee_PAA.Name = "buttonAddEmployee_PAA";
            buttonAddEmployee_PAA.Size = new Size(100, 50);
            buttonAddEmployee_PAA.TabIndex = 0;
            buttonAddEmployee_PAA.Text = "Добавить";
            buttonAddEmployee_PAA.UseVisualStyleBackColor = true;
            buttonAddEmployee_PAA.Click += buttonAddEmployee_PAA_Click;
            // 
            // buttonSaveFile_PAA
            // 
            buttonSaveFile_PAA.Location = new Point(109, 3);
            buttonSaveFile_PAA.Name = "buttonSaveFile_PAA";
            buttonSaveFile_PAA.Size = new Size(100, 50);
            buttonSaveFile_PAA.TabIndex = 0;
            buttonSaveFile_PAA.Text = "Сохранить";
            buttonSaveFile_PAA.UseVisualStyleBackColor = true;
            buttonSaveFile_PAA.Click += buttonSaveFile_PAA_Click;
            // 
            // buttonOpenFile_PAA
            // 
            buttonOpenFile_PAA.Location = new Point(3, 3);
            buttonOpenFile_PAA.Name = "buttonOpenFile_PAA";
            buttonOpenFile_PAA.Size = new Size(100, 50);
            buttonOpenFile_PAA.TabIndex = 0;
            buttonOpenFile_PAA.Text = "Открыть";
            buttonOpenFile_PAA.UseVisualStyleBackColor = true;
            buttonOpenFile_PAA.Click += buttonOpenFile_PAA_Click;
            // 
            // dataGridViewEmployees_PAA
            // 
            dataGridViewEmployees_PAA.AllowUserToAddRows = false;
            dataGridViewEmployees_PAA.AllowUserToDeleteRows = false;
            dataGridViewEmployees_PAA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmployees_PAA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees_PAA.Dock = DockStyle.Fill;
            dataGridViewEmployees_PAA.Location = new Point(0, 81);
            dataGridViewEmployees_PAA.MultiSelect = false;
            dataGridViewEmployees_PAA.Name = "dataGridViewEmployees_PAA";
            dataGridViewEmployees_PAA.ReadOnly = true;
            dataGridViewEmployees_PAA.RowHeadersVisible = false;
            dataGridViewEmployees_PAA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees_PAA.Size = new Size(944, 420);
            dataGridViewEmployees_PAA.TabIndex = 2;
            // 
            // диаграммаЗарплатToolStripMenuItem
            // 
            диаграммаЗарплатToolStripMenuItem.Name = "диаграммаЗарплатToolStripMenuItem";
            диаграммаЗарплатToolStripMenuItem.Size = new Size(128, 20);
            диаграммаЗарплатToolStripMenuItem.Text = "Диаграмма зарплат";
            диаграммаЗарплатToolStripMenuItem.Click += диаграммаЗарплатToolStripMenuItem_Click;
            // 
            // FormMain_PAA
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(944, 501);
            Controls.Add(dataGridViewEmployees_PAA);
            Controls.Add(panelActions_PAA);
            Controls.Add(menuStripMain_PAA);
            MainMenuStrip = menuStripMain_PAA;
            Name = "FormMain_PAA";
            Text = "Отдел кадров";
            menuStripMain_PAA.ResumeLayout(false);
            menuStripMain_PAA.PerformLayout();
            panelActions_PAA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees_PAA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain_PAA;
        private ToolStripMenuItem сотрудникиToolStripMenuItem;
        private ToolStripMenuItem статистикаToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private Panel panelActions_PAA;
        private Button buttonDeleteEmployee_PAA;
        private Button buttonEditEmployee_PAA;
        private Button buttonAddEmployee_PAA;
        private Button buttonSaveFile_PAA;
        private Button buttonOpenFile_PAA;
        private DataGridView dataGridViewEmployees_PAA;
        private ToolStripMenuItem сортироватьToolStripMenuItem;
        private ToolStripMenuItem наToolStripMenuItem;
        private ToolStripMenuItem фильтрПоРазделениюToolStripMenuItem;
        private ToolStripMenuItem показатьВсехToolStripMenuItem;
        private ToolStripMenuItem диаграммаЗарплатToolStripMenuItem;
    }
}
