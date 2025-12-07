namespace Tyuiu.BiryukovAY.Sprint7.Project.V14
{
    partial class EditForm_BAY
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
            this.LabelTransportType_BAY = new Label();
            this.TextBoxTransportType_BAY = new TextBox();
            this.LabelRouteNumber_BAY = new Label();
            this.TextBoxRouteNumber_BAY = new TextBox();
            this.LabelStartDate_BAY = new Label();
            this.DateTimePickerStartDate_BAY = new DateTimePicker();
            this.LabelStartStop_BAY = new Label();
            this.TextBoxStartStop_BAY = new TextBox();
            this.LabelEndStop_BAY = new Label();
            this.TextBoxEndStop_BAY = new TextBox();
            this.LabelTravelTime_BAY = new Label();
            this.TextBoxTravelTime_BAY = new TextBox();
            this.LabelNotes_BAY = new Label();
            this.TextBoxNotes_BAY = new TextBox();
            this.ButtonSave_BAY = new Button();
            this.ButtonCancel_BAY = new Button();

            this.LabelTransportType_BAY.Location = new System.Drawing.Point(20, 20);
            this.LabelTransportType_BAY.Size = new System.Drawing.Size(100, 20);
            this.LabelTransportType_BAY.Text = "Вид транспорта:";

            this.TextBoxTransportType_BAY.Location = new System.Drawing.Point(130, 20);
            this.TextBoxTransportType_BAY.Size = new System.Drawing.Size(150, 20);

            this.LabelRouteNumber_BAY.Location = new System.Drawing.Point(20, 50);
            this.LabelRouteNumber_BAY.Size = new System.Drawing.Size(100, 20);
            this.LabelRouteNumber_BAY.Text = "Номер маршрута:";

            this.TextBoxRouteNumber_BAY.Location = new System.Drawing.Point(130, 50);
            this.TextBoxRouteNumber_BAY.Size = new System.Drawing.Size(150, 20);

            this.LabelStartDate_BAY.Location = new System.Drawing.Point(20, 80);
            this.LabelStartDate_BAY.Size = new System.Drawing.Size(100, 20);
            this.LabelStartDate_BAY.Text = "Дата введения:";

            this.DateTimePickerStartDate_BAY.Location = new System.Drawing.Point(130, 80);
            this.DateTimePickerStartDate_BAY.Size = new System.Drawing.Size(150, 20);

            this.LabelStartStop_BAY.Location = new System.Drawing.Point(20, 110);
            this.LabelStartStop_BAY.Size = new System.Drawing.Size(100, 20);
            this.LabelStartStop_BAY.Text = "Начальная остановка:";

            this.TextBoxStartStop_BAY.Location = new System.Drawing.Point(130, 110);
            this.TextBoxStartStop_BAY.Size = new System.Drawing.Size(150, 20);

            this.LabelEndStop_BAY.Location = new System.Drawing.Point(20, 140);
            this.LabelEndStop_BAY.Size = new System.Drawing.Size(100, 20);
            this.LabelEndStop_BAY.Text = "Конечная остановка:";

            this.TextBoxEndStop_BAY.Location = new System.Drawing.Point(130, 140);
            this.TextBoxEndStop_BAY.Size = new System.Drawing.Size(150, 20);

            this.LabelTravelTime_BAY.Location = new System.Drawing.Point(20, 170);
            this.LabelTravelTime_BAY.Size = new System.Drawing.Size(100, 20);
            this.LabelTravelTime_BAY.Text = "Время в пути (мин):";

            this.TextBoxTravelTime_BAY.Location = new System.Drawing.Point(130, 170);
            this.TextBoxTravelTime_BAY.Size = new System.Drawing.Size(150, 20);

            this.LabelNotes_BAY.Location = new System.Drawing.Point(20, 200);
            this.LabelNotes_BAY.Size = new System.Drawing.Size(100, 20);
            this.LabelNotes_BAY.Text = "Примечание:";

            this.TextBoxNotes_BAY.Location = new System.Drawing.Point(130, 200);
            this.TextBoxNotes_BAY.Size = new System.Drawing.Size(150, 20);

            this.ButtonSave_BAY.Location = new System.Drawing.Point(60, 240);
            this.ButtonSave_BAY.Size = new System.Drawing.Size(80, 30);
            this.ButtonSave_BAY.Text = "Сохранить";
            this.ButtonSave_BAY.Click += new System.EventHandler(this.ButtonSave_BAY_Click);

            this.ButtonCancel_BAY.Location = new System.Drawing.Point(160, 240);
            this.ButtonCancel_BAY.Size = new System.Drawing.Size(80, 30);
            this.ButtonCancel_BAY.Text = "Отмена";
            this.ButtonCancel_BAY.Click += new System.EventHandler(this.ButtonCancel_BAY_Click);

            this.ClientSize = new System.Drawing.Size(300, 290);
            this.Controls.Add(this.LabelTransportType_BAY);
            this.Controls.Add(this.TextBoxTransportType_BAY);
            this.Controls.Add(this.LabelRouteNumber_BAY);
            this.Controls.Add(this.TextBoxRouteNumber_BAY);
            this.Controls.Add(this.LabelStartDate_BAY);
            this.Controls.Add(this.DateTimePickerStartDate_BAY);
            this.Controls.Add(this.LabelStartStop_BAY);
            this.Controls.Add(this.TextBoxStartStop_BAY);
            this.Controls.Add(this.LabelEndStop_BAY);
            this.Controls.Add(this.TextBoxEndStop_BAY);
            this.Controls.Add(this.LabelTravelTime_BAY);
            this.Controls.Add(this.TextBoxTravelTime_BAY);
            this.Controls.Add(this.LabelNotes_BAY);
            this.Controls.Add(this.TextBoxNotes_BAY);
            this.Controls.Add(this.ButtonSave_BAY);
            this.Controls.Add(this.ButtonCancel_BAY);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Добавление/редактирование маршрута";
        }

        private Label LabelTransportType_BAY;
        private TextBox TextBoxTransportType_BAY;
        private Label LabelRouteNumber_BAY;
        private TextBox TextBoxRouteNumber_BAY;
        private Label LabelStartDate_BAY;
        private DateTimePicker DateTimePickerStartDate_BAY;
        private Label LabelStartStop_BAY;
        private TextBox TextBoxStartStop_BAY;
        private Label LabelEndStop_BAY;
        private TextBox TextBoxEndStop_BAY;
        private Label LabelTravelTime_BAY;
        private TextBox TextBoxTravelTime_BAY;
        private Label LabelNotes_BAY;
        private TextBox TextBoxNotes_BAY;
        private Button ButtonSave_BAY;
        private Button ButtonCancel_BAY;
    }
}