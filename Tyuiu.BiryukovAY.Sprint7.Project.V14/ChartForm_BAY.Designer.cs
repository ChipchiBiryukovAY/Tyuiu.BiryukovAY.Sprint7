namespace Tyuiu.BiryukovAY.Sprint7.Project.V14
{
    partial class ChartForm_BAY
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
            this.ButtonClose_BAY = new Button();

            this.LabelTitle_BAY.Location = new System.Drawing.Point(20, 20);
            this.LabelTitle_BAY.Size = new System.Drawing.Size(260, 25);
            this.LabelTitle_BAY.Text = "Графики (в разработке)";
            this.LabelTitle_BAY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.LabelTitle_BAY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.ButtonClose_BAY.Location = new System.Drawing.Point(110, 80);
            this.ButtonClose_BAY.Size = new System.Drawing.Size(80, 30);
            this.ButtonClose_BAY.Text = "Закрыть";
            this.ButtonClose_BAY.Click += new System.EventHandler(this.ButtonClose_BAY_Click);

            this.ClientSize = new System.Drawing.Size(300, 150);
            this.Controls.Add(this.LabelTitle_BAY);
            this.Controls.Add(this.ButtonClose_BAY);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Графики";
        }

        private Label LabelTitle_BAY;
        private Button ButtonClose_BAY;
    }
}