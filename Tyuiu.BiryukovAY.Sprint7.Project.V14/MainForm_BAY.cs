using System;
using Tyuiu.BiryukovAY.Sprint7.Project.V14.Lib;
namespace Tyuiu.BiryukovAY.Sprint7.Project.V14
{
    public partial class MainForm_BAY : Form
    {
        private DataService dataService;
        private List<DataService.Transport> originalData;
        private List<DataService.Transport> currentData;

        public MainForm_BAY()
        {
            InitializeComponent();

            dataService = new DataService();
            originalData = new List<DataService.Transport>();
            currentData = new List<DataService.Transport>();

            SetupDataGridView_BAY();
        }

        private void SetupDataGridView_BAY()
        {
            DataGridViewTransport_BAY.AutoGenerateColumns = false;
            DataGridViewTransport_BAY.Columns.Clear();

            DataGridViewTransport_BAY.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TransportType",
                HeaderText = "Вид транспорта",
                DataPropertyName = "TransportType"
            });

            DataGridViewTransport_BAY.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "RouteNumber",
                HeaderText = "Номер маршрута",
                DataPropertyName = "RouteNumber"
            });

            DataGridViewTransport_BAY.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "StartDate",
                HeaderText = "Дата введения",
                DataPropertyName = "StartDate"
            });

            DataGridViewTransport_BAY.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "StartStop",
                HeaderText = "Начальная остановка",
                DataPropertyName = "StartStop"
            });

            DataGridViewTransport_BAY.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "EndStop",
                HeaderText = "Конечная остановка",
                DataPropertyName = "EndStop"
            });

            DataGridViewTransport_BAY.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TravelTime",
                HeaderText = "Время в пути (мин)",
                DataPropertyName = "TravelTime"
            });

            DataGridViewTransport_BAY.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Notes",
                HeaderText = "Примечание",
                DataPropertyName = "Notes"
            });

            DataGridViewTransport_BAY.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ButtonLoad_BAY_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV files|*.csv|All files|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        originalData = dataService.LoadFromFile(dialog.FileName);
                        currentData = new List<DataService.Transport>(originalData);
                        DisplayData(currentData);
                        UpdateStatistics_BAY();
                        ToolStripStatusLabel_BAY.Text = "Данные загружены";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ButtonSave_BAY_Click(object sender, EventArgs e)
        {
            if (currentData == null || currentData.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files|*.csv|All files|*.*";
                dialog.FileName = "TransportData.csv";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        dataService.SaveToFile(currentData, dialog.FileName);
                        ToolStripStatusLabel_BAY.Text = "Данные сохранены";
                        MessageBox.Show("Файл успешно сохранен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ButtonAdd_BAY_Click(object sender, EventArgs e)
        {
            using (EditForm_BAY editForm = new EditForm_BAY())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    originalData.Add(editForm.TransportData);
                    currentData = new List<DataService.Transport>(originalData);
                    DisplayData(currentData);
                    UpdateStatistics_BAY();
                    ToolStripStatusLabel_BAY.Text = "Запись добавлена";
                }
            }
        }

        private void ButtonDelete_BAY_Click(object sender, EventArgs e)
        {
            if (DataGridViewTransport_BAY.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите записи для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить выбранные записи?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in DataGridViewTransport_BAY.SelectedRows)
                {
                    var transport = row.DataBoundItem as DataService.Transport;
                    if (transport != null)
                    {
                        originalData.Remove(transport);
                    }
                }
                currentData = new List<DataService.Transport>(originalData);
                DisplayData(currentData);
                UpdateStatistics_BAY();
                ToolStripStatusLabel_BAY.Text = "Записи удалены";
            }
        }

        private void ButtonDebug_BAY_Click(object sender, EventArgs e)
        {
            if (currentData != null)
            {
                string debugInfo = $"Загружено записей: {currentData.Count}\n";

                if (currentData.Count > 0)
                {
                    debugInfo += "Первая запись:\n";
                    debugInfo += $"Тип: {currentData[0].TransportType}\n";
                    debugInfo += $"Маршрут: {currentData[0].RouteNumber}\n";
                    debugInfo += $"От: {currentData[0].StartStop}\n";
                    debugInfo += $"До: {currentData[0].EndStop}\n";
                }

                MessageBox.Show(debugInfo, "Отладка данных");
            }
            else
            {
                MessageBox.Show("Данные не загружены", "Отладка данных");
            }
        }
        private void TextBoxSearch_BAY_TextChanged(object sender, EventArgs e)
        {
            if (originalData == null) return;

            string searchText = TextBoxSearch_BAY.Text ?? "";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                currentData = dataService.SearchData(originalData, searchText);
            }
            else
            {
                currentData = new List<DataService.Transport>(originalData);
            }

            DisplayData(currentData);
        }

        private void ComboBoxFilter_BAY_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (originalData == null) return;

            string selectedType = ComboBoxFilter_BAY.SelectedItem?.ToString() ?? "";

            if (!string.IsNullOrEmpty(selectedType))
            {
                currentData = dataService.FilterByTransportType(originalData, selectedType);
            }
            else
            {
                currentData = new List<DataService.Transport>(originalData);
            }

            DisplayData(currentData);
        }

        private void ButtonResetFilter_BAY_Click(object sender, EventArgs e)
        {
            ComboBoxFilter_BAY.SelectedIndex = -1;
            TextBoxSearch_BAY.Clear();

            if (originalData != null)
            {
                currentData = new List<DataService.Transport>(originalData);
                DisplayData(currentData);
            }
        }

        private void ButtonStatistics_BAY_Click(object sender, EventArgs e)
        {
            if (currentData == null || currentData.Count == 0)
            {
                MessageBox.Show("Нет данных для отображения статистики!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (StatisticsForm_BAY statsForm = new StatisticsForm_BAY(currentData, dataService))
            {
                statsForm.ShowDialog();
            }
        }

        private void ButtonChart_BAY_Click(object sender, EventArgs e)
        {
            if (currentData == null || currentData.Count == 0)
            {
                MessageBox.Show("Нет данных для отображения графиков!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (ChartForm_BAY chartForm = new ChartForm_BAY(currentData))
            {
                chartForm.ShowDialog();
            }
        }

        private void ButtonAbout_BAY_Click(object sender, EventArgs e)
        {
            using (AboutForm_BAY aboutForm = new AboutForm_BAY())
            {
                aboutForm.ShowDialog();
            }
        }

        private void DisplayData(List<DataService.Transport> data)
        {
            DataGridViewTransport_BAY.DataSource = null;

            if (data != null && data.Count > 0)
            {
                var bindingSource = new BindingSource();
                bindingSource.DataSource = data;
                DataGridViewTransport_BAY.DataSource = bindingSource;
            }
            else
            {
                DataGridViewTransport_BAY.DataSource = null;
                DataGridViewTransport_BAY.Rows.Clear();
            }
        }

        private void UpdateStatistics_BAY()
        {
            if (currentData != null)
            {
                LabelTotalRoutes_BAY.Text = $"Всего маршрутов: {currentData.Count}";
            }
            else
            {
                LabelTotalRoutes_BAY.Text = "Всего маршрутов: 0";
            }
        }

        private void DataGridViewTransport_BAY_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var transport = DataGridViewTransport_BAY.Rows[e.RowIndex].DataBoundItem as DataService.Transport;
            if (transport != null)
            {
                using (EditForm_BAY editForm = new EditForm_BAY(transport))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        int index = originalData.IndexOf(transport);
                        if (index >= 0)
                        {
                            originalData[index] = editForm.TransportData;
                            currentData = new List<DataService.Transport>(originalData);
                            DisplayData(currentData);
                            UpdateStatistics_BAY();
                        }
                    }
                }
            }
        }

        private void ButtonCreateTestFile_BAY_Click(object sender, EventArgs e)
        {
            try
            {
                string testFilePath = "TransportData.csv";
                string[] testData = {
                    "TransportType;RouteNumber;StartDate;StartStop;EndStop;TravelTime;Notes",
                    "Автобус;1;01.01.2025;ул. Энтузиастов;ул. Таврическая;35;Работает с 6:00 до 23:00",
                    "Автобус;12;01.01.2025;Администрация г. Тюмени;СК Здоровье;25;Интервал 15 минут",
                    "Автобус;52;01.01.2025;Сквер им. Немцова;аэропорт Плеханово;40;Только посадка",
                    "Автобус;141;01.01.2025;Сквер им. Немцова;с. Луговое;50;Пригородный маршрут",
                    "Автобус;43;01.01.2025;Рабочий поселок;Областная научная библиотека;30;Выходной график 1-8.01.2025"
                };

                File.WriteAllLines(testFilePath, testData, System.Text.Encoding.UTF8);

                originalData = dataService.LoadFromFile(testFilePath);
                currentData = new List<DataService.Transport>(originalData);
                DisplayData(currentData);
                UpdateStatistics_BAY();

                MessageBox.Show($"Тестовый файл создан и загружен: {testFilePath}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}