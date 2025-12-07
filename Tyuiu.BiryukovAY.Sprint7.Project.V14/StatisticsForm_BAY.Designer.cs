namespace Tyuiu.BiryukovAY.Sprint7.Project.V14
{
    partial class StatisticsForm_BAY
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

        private void InitializeComponent()
        {
            this.LabelTitle_BAY = new Label();
            this.LabelTotalRoutes_BAY = new Label();
            this.LabelAverageTime_BAY = new Label();
            this.LabelMinTime_BAY = new Label();
            this.LabelMaxTime_BAY = new Label();
            this.LabelTotalTime_BAY = new Label();
            this.LabelTypeStats_BAY = new Label();
            this.DataGridViewStats_BAY = new DataGridView();
            this.ButtonClose_BAY = new Button();

            this.LabelTitle_BAY.Location = new System.Drawing.Point(20, 20);
            this.LabelTitle_BAY.Size = new System.Drawing.Size(260, 25);
            this.LabelTitle_BAY.Text = "Статистика транспорта";
            this.LabelTitle_BAY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.LabelTitle_BAY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.LabelTotalRoutes_BAY.Location = new System.Drawing.Point(20, 60);
            this.LabelTotalRoutes_BAY.Size = new System.Drawing.Size(260, 20);
            this.LabelTotalRoutes_BAY.Text = "Всего маршрутов: 0";

            this.LabelAverageTime_BAY.Location = new System.Drawing.Point(20, 90);
            this.LabelAverageTime_BAY.Size = new System.Drawing.Size(260, 20);
            this.LabelAverageTime_BAY.Text = "Среднее время пути: 0 мин";

            this.LabelMinTime_BAY.Location = new System.Drawing.Point(20, 120);
            this.LabelMinTime_BAY.Size = new System.Drawing.Size(260, 20);
            this.LabelMinTime_BAY.Text = "Минимальное время: 0 мин";

            this.LabelMaxTime_BAY.Location = new System.Drawing.Point(20, 150);
            this.LabelMaxTime_BAY.Size = new System.Drawing.Size(260, 20);
            this.LabelMaxTime_BAY.Text = "Максимальное время: 0 мин";

            this.LabelTotalTime_BAY.Location = new System.Drawing.Point(20, 180);
            this.LabelTotalTime_BAY.Size = new System.Drawing.Size(260, 20);
            this.LabelTotalTime_BAY.Text = "Общее время: 0 мин";

            this.LabelTypeStats_BAY.Location = new System.Drawing.Point(20, 210);
            this.LabelTypeStats_BAY.Size = new System.Drawing.Size(260, 20);
            this.LabelTypeStats_BAY.Text = "Распределение по типам транспорта:";

            this.DataGridViewStats_BAY.Location = new System.Drawing.Point(20, 240);
            this.DataGridViewStats_BAY.Size = new System.Drawing.Size(260, 120);
            this.DataGridViewStats_BAY.Columns.Add("TransportType", "Тип транспорта");
            this.DataGridViewStats_BAY.Columns.Add("Count", "Количество");
            this.DataGridViewStats_BAY.ReadOnly = true;

            this.ButtonClose_BAY.Location = new System.Drawing.Point(110, 380);
            this.ButtonClose_BAY.Size = new System.Drawing.Size(80, 30);
            this.ButtonClose_BAY.Text = "Закрыть";
            this.ButtonClose_BAY.Click += new System.EventHandler(this.ButtonClose_BAY_Click);

            this.ClientSize = new System.Drawing.Size(300, 430);
            this.Controls.Add(this.LabelTitle_BAY);
            this.Controls.Add(this.LabelTotalRoutes_BAY);
            this.Controls.Add(this.LabelAverageTime_BAY);
            this.Controls.Add(this.LabelMinTime_BAY);
            this.Controls.Add(this.LabelMaxTime_BAY);
            this.Controls.Add(this.LabelTotalTime_BAY);
            this.Controls.Add(this.LabelTypeStats_BAY);
            this.Controls.Add(this.DataGridViewStats_BAY);
            this.Controls.Add(this.ButtonClose_BAY);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Статистика";
        }

        private Label LabelTitle_BAY;
        private Label LabelTotalRoutes_BAY;
        private Label LabelAverageTime_BAY;
        private Label LabelMinTime_BAY;
        private Label LabelMaxTime_BAY;
        private Label LabelTotalTime_BAY;
        private Label LabelTypeStats_BAY;
        private DataGridView DataGridViewStats_BAY;
        private Button ButtonClose_BAY;
    }
}