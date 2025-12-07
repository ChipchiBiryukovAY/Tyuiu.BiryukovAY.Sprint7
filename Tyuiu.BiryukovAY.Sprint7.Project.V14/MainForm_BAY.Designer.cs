namespace Tyuiu.BiryukovAY.Sprint7.Project.V14
{
    partial class MainForm_BAY
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button ButtonCreateTestFile_BAY;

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

        private void InitializeComponent()
        {
            this.MenuStripMain_BAY = new MenuStrip();
            this.ToolStripMenuItemFile_BAY = new ToolStripMenuItem();
            this.ToolStripMenuItemLoad_BAY = new ToolStripMenuItem();
            this.ToolStripMenuItemSave_BAY = new ToolStripMenuItem();
            this.ToolStripMenuItemExit_BAY = new ToolStripMenuItem();
            this.ToolStripMenuItemData_BAY = new ToolStripMenuItem();
            this.ToolStripMenuItemAdd_BAY = new ToolStripMenuItem();
            this.ToolStripMenuItemDelete_BAY = new ToolStripMenuItem();
            this.ToolStripMenuItemHelp_BAY = new ToolStripMenuItem();
            this.ToolStripMenuItemAbout_BAY = new ToolStripMenuItem();

            this.ToolStripMain_BAY = new ToolStrip();
            this.ToolStripButtonLoad_BAY = new ToolStripButton();
            this.ToolStripButtonSave_BAY = new ToolStripButton();
            this.ToolStripButtonAdd_BAY = new ToolStripButton();
            this.ToolStripButtonDelete_BAY = new ToolStripButton();
            this.ToolStripSeparator1 = new ToolStripSeparator();
            this.ToolStripButtonStatistics_BAY = new ToolStripButton();
            this.ToolStripButtonChart_BAY = new ToolStripButton();
            this.ToolStripSeparator2 = new ToolStripSeparator();
            this.ToolStripButtonAbout_BAY = new ToolStripButton();

            this.PanelSearch_BAY = new Panel();
            this.LabelSearch_BAY = new Label();
            this.TextBoxSearch_BAY = new TextBox();
            this.LabelFilter_BAY = new Label();
            this.ComboBoxFilter_BAY = new ComboBox();
            this.ButtonResetFilter_BAY = new Button();

            this.DataGridViewTransport_BAY = new DataGridView();

            this.StatusStripMain_BAY = new StatusStrip();
            this.ToolStripStatusLabel_BAY = new ToolStripStatusLabel();
            this.LabelTotalRoutes_BAY = new ToolStripStatusLabel();

            this.ToolStripMenuItemFile_BAY.Text = "Файл";
            this.ToolStripMenuItemLoad_BAY.Text = "Загрузить";
            this.ToolStripMenuItemSave_BAY.Text = "Сохранить";
            this.ToolStripMenuItemExit_BAY.Text = "Выход";
            this.ToolStripMenuItemData_BAY.Text = "Данные";
            this.ToolStripMenuItemAdd_BAY.Text = "Добавить";
            this.ToolStripMenuItemDelete_BAY.Text = "Удалить";
            this.ToolStripMenuItemHelp_BAY.Text = "Справка";
            this.ToolStripMenuItemAbout_BAY.Text = "О программе";

            this.ToolStripMenuItemFile_BAY.DropDownItems.AddRange(new ToolStripItem[] {
            this.ToolStripMenuItemLoad_BAY, this.ToolStripMenuItemSave_BAY,
            new ToolStripSeparator(), this.ToolStripMenuItemExit_BAY});

            this.ToolStripMenuItemData_BAY.DropDownItems.AddRange(new ToolStripItem[] {
            this.ToolStripMenuItemAdd_BAY, this.ToolStripMenuItemDelete_BAY});

            this.ToolStripMenuItemHelp_BAY.DropDownItems.AddRange(new ToolStripItem[] {
            this.ToolStripMenuItemAbout_BAY});

            this.MenuStripMain_BAY.Items.AddRange(new ToolStripItem[] {
            this.ToolStripMenuItemFile_BAY, this.ToolStripMenuItemData_BAY,
            this.ToolStripMenuItemHelp_BAY});

            this.ToolStripButtonLoad_BAY.Text = "Загрузить";
            this.ToolStripButtonSave_BAY.Text = "Сохранить";
            this.ToolStripButtonAdd_BAY.Text = "Добавить";
            this.ToolStripButtonDelete_BAY.Text = "Удалить";
            this.ToolStripButtonStatistics_BAY.Text = "Статистика";
            this.ToolStripButtonChart_BAY.Text = "График";
            this.ToolStripButtonAbout_BAY.Text = "Справка";

            this.ToolStripMain_BAY.Items.AddRange(new ToolStripItem[] {
            this.ToolStripButtonLoad_BAY, this.ToolStripButtonSave_BAY,
            this.ToolStripButtonAdd_BAY, this.ToolStripButtonDelete_BAY,
            this.ToolStripSeparator1, this.ToolStripButtonStatistics_BAY,
            this.ToolStripButtonChart_BAY, this.ToolStripSeparator2,
            this.ToolStripButtonAbout_BAY});

            this.PanelSearch_BAY.Dock = DockStyle.Top;
            this.PanelSearch_BAY.Height = 40;

            this.LabelSearch_BAY.Text = "Поиск:";
            this.LabelSearch_BAY.Location = new Point(10, 10);
            this.LabelSearch_BAY.Size = new Size(40, 20);

            this.TextBoxSearch_BAY.Location = new Point(60, 8);
            this.TextBoxSearch_BAY.Size = new Size(200, 20);

            this.LabelFilter_BAY.Text = "Фильтр по типу:";
            this.LabelFilter_BAY.Location = new Point(270, 10);
            this.LabelFilter_BAY.Size = new Size(100, 20);

            this.ComboBoxFilter_BAY.Location = new Point(380, 8);
            this.ComboBoxFilter_BAY.Size = new Size(150, 20);
            this.ComboBoxFilter_BAY.Items.AddRange(new string[] { "Автобус", "Троллейбус", "Трамвай", "Маршрутка" });

            this.ButtonResetFilter_BAY.Text = "Сброс";
            this.ButtonResetFilter_BAY.Location = new Point(540, 8);
            this.ButtonResetFilter_BAY.Size = new Size(60, 23);

            this.PanelSearch_BAY.Controls.AddRange(new Control[] {
            this.LabelSearch_BAY, this.TextBoxSearch_BAY, this.LabelFilter_BAY,
            this.ComboBoxFilter_BAY, this.ButtonResetFilter_BAY});

            this.DataGridViewTransport_BAY.Dock = DockStyle.Fill;

            this.ToolStripStatusLabel_BAY.Text = "Готов к работе";
            this.LabelTotalRoutes_BAY.Text = "Маршрутов: 0";

            this.StatusStripMain_BAY.Items.AddRange(new ToolStripItem[] {
            this.ToolStripStatusLabel_BAY, this.LabelTotalRoutes_BAY});

            this.ClientSize = new Size(800, 600);
            this.Text = "Управление городским транспортом";
            this.MainMenuStrip = this.MenuStripMain_BAY;

            this.Controls.AddRange(new Control[] {
            this.DataGridViewTransport_BAY, this.PanelSearch_BAY,
            this.StatusStripMain_BAY, this.ToolStripMain_BAY, this.MenuStripMain_BAY});

            this.ButtonCreateTestFile_BAY = new System.Windows.Forms.Button();
            this.ButtonCreateTestFile_BAY.Location = new System.Drawing.Point(350, 250);
            this.ButtonCreateTestFile_BAY.Size = new System.Drawing.Size(120, 30);
            this.ButtonCreateTestFile_BAY.Text = "Создать тест-файл";
            this.ButtonCreateTestFile_BAY.Click += new System.EventHandler(this.ButtonCreateTestFile_BAY_Click);

            this.ToolStripMenuItemLoad_BAY.Click += new System.EventHandler(this.ButtonLoad_BAY_Click);
            this.ToolStripMenuItemSave_BAY.Click += new System.EventHandler(this.ButtonSave_BAY_Click);
            this.ToolStripMenuItemAdd_BAY.Click += new System.EventHandler(this.ButtonAdd_BAY_Click);
            this.ToolStripMenuItemDelete_BAY.Click += new System.EventHandler(this.ButtonDelete_BAY_Click);
            this.ToolStripMenuItemAbout_BAY.Click += new System.EventHandler(this.ButtonAbout_BAY_Click);

            this.ToolStripButtonLoad_BAY.Click += new System.EventHandler(this.ButtonLoad_BAY_Click);
            this.ToolStripButtonSave_BAY.Click += new System.EventHandler(this.ButtonSave_BAY_Click);
            this.ToolStripButtonAdd_BAY.Click += new System.EventHandler(this.ButtonAdd_BAY_Click);
            this.ToolStripButtonDelete_BAY.Click += new System.EventHandler(this.ButtonDelete_BAY_Click);
            this.ToolStripButtonStatistics_BAY.Click += new System.EventHandler(this.ButtonStatistics_BAY_Click);
            this.ToolStripButtonChart_BAY.Click += new System.EventHandler(this.ButtonChart_BAY_Click);
            this.ToolStripButtonAbout_BAY.Click += new System.EventHandler(this.ButtonAbout_BAY_Click);

            this.TextBoxSearch_BAY.TextChanged += new System.EventHandler(this.TextBoxSearch_BAY_TextChanged);
            this.ComboBoxFilter_BAY.SelectedIndexChanged += new System.EventHandler(this.ComboBoxFilter_BAY_SelectedIndexChanged);
            this.ButtonResetFilter_BAY.Click += new System.EventHandler(this.ButtonResetFilter_BAY_Click);
            this.DataGridViewTransport_BAY.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridViewTransport_BAY_CellDoubleClick);

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.ButtonCreateTestFile_BAY
        });
        }

        private MenuStrip MenuStripMain_BAY;
        private ToolStripMenuItem ToolStripMenuItemFile_BAY;
        private ToolStripMenuItem ToolStripMenuItemLoad_BAY;
        private ToolStripMenuItem ToolStripMenuItemSave_BAY;
        private ToolStripMenuItem ToolStripMenuItemExit_BAY;
        private ToolStripMenuItem ToolStripMenuItemData_BAY;
        private ToolStripMenuItem ToolStripMenuItemAdd_BAY;
        private ToolStripMenuItem ToolStripMenuItemDelete_BAY;
        private ToolStripMenuItem ToolStripMenuItemHelp_BAY;
        private ToolStripMenuItem ToolStripMenuItemAbout_BAY;

        private ToolStrip ToolStripMain_BAY;
        private ToolStripButton ToolStripButtonLoad_BAY;
        private ToolStripButton ToolStripButtonSave_BAY;
        private ToolStripButton ToolStripButtonAdd_BAY;
        private ToolStripButton ToolStripButtonDelete_BAY;
        private ToolStripSeparator ToolStripSeparator1;
        private ToolStripButton ToolStripButtonStatistics_BAY;
        private ToolStripButton ToolStripButtonChart_BAY;
        private ToolStripSeparator ToolStripSeparator2;
        private ToolStripButton ToolStripButtonAbout_BAY;

        private Panel PanelSearch_BAY;
        private Label LabelSearch_BAY;
        private TextBox TextBoxSearch_BAY;
        private Label LabelFilter_BAY;
        private ComboBox ComboBoxFilter_BAY;
        private Button ButtonResetFilter_BAY;

        private DataGridView DataGridViewTransport_BAY;

        private StatusStrip StatusStripMain_BAY;
        private ToolStripStatusLabel ToolStripStatusLabel_BAY;
        private ToolStripStatusLabel LabelTotalRoutes_BAY;
    }
}
