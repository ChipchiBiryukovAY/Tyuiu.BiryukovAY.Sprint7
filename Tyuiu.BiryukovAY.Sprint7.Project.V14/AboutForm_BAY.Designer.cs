namespace Tyuiu.BiryukovAY.Sprint7.Project.V14
{
    partial class AboutForm_BAY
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
            this.LabelDeveloper_BAY = new Label();
            this.LabelGroup_BAY = new Label();
            this.LabelDescription_BAY = new Label();
            this.ButtonOK_BAY = new Button();

            this.LabelTitle_BAY.Location = new System.Drawing.Point(20, 20);
            this.LabelTitle_BAY.Size = new System.Drawing.Size(260, 25);
            this.LabelTitle_BAY.Text = "О программе";
            this.LabelTitle_BAY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.LabelTitle_BAY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.LabelDeveloper_BAY.Location = new System.Drawing.Point(20, 60);
            this.LabelDeveloper_BAY.Size = new System.Drawing.Size(260, 20);
            this.LabelDeveloper_BAY.Text = "Разработчик: Бирюков А.Ю.";
            this.LabelDeveloper_BAY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.LabelGroup_BAY.Location = new System.Drawing.Point(20, 90);
            this.LabelGroup_BAY.Size = new System.Drawing.Size(260, 20);
            this.LabelGroup_BAY.Text = "Группа: ПКТб-25-1";
            this.LabelGroup_BAY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.LabelDescription_BAY.Location = new System.Drawing.Point(20, 130);
            this.LabelDescription_BAY.Size = new System.Drawing.Size(260, 40);
            this.LabelDescription_BAY.Text = "Программа для управления городским транспортом";
            this.LabelDescription_BAY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.ButtonOK_BAY.Location = new System.Drawing.Point(110, 190);
            this.ButtonOK_BAY.Size = new System.Drawing.Size(80, 30);
            this.ButtonOK_BAY.Text = "OK";
            this.ButtonOK_BAY.Click += new System.EventHandler(this.ButtonOK_BAY_Click);

            this.ClientSize = new System.Drawing.Size(300, 240);
            this.Controls.Add(this.LabelTitle_BAY);
            this.Controls.Add(this.LabelDeveloper_BAY);
            this.Controls.Add(this.LabelGroup_BAY);
            this.Controls.Add(this.LabelDescription_BAY);
            this.Controls.Add(this.ButtonOK_BAY);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "О программе";
        }

        private Label LabelTitle_BAY;
        private Label LabelDeveloper_BAY;
        private Label LabelGroup_BAY;
        private Label LabelDescription_BAY;
        private Button ButtonOK_BAY;
    }
}