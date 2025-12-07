using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.BiryukovAY.Sprint7.Project.V14.Lib;

namespace Tyuiu.BiryukovAY.Sprint7.Project.V14
{
    public partial class StatisticsForm_BAY : Form
    {
        private List<DataService.Transport> data;
        private DataService dataService;

        public StatisticsForm_BAY(List<DataService.Transport> transportData, DataService service)
        {
            InitializeComponent();
            data = transportData ?? new List<DataService.Transport>();
            dataService = service ?? new DataService();
            DisplayStatistics();
        }

        private void DisplayStatistics()
        {
            if (data == null || data.Count == 0)
            {
                LabelTotalRoutes_BAY.Text = "Нет данных для отображения";
                return;
            }

            LabelTotalRoutes_BAY.Text = $"Всего маршрутов: {dataService.GetTotalRoutes(data)}";
            LabelAverageTime_BAY.Text = $"Среднее время пути: {dataService.GetAverageTravelTime(data):F1} мин";
            LabelMinTime_BAY.Text = $"Минимальное время: {dataService.GetMinTravelTime(data)} мин";
            LabelMaxTime_BAY.Text = $"Максимальное время: {dataService.GetMaxTravelTime(data)} мин";
            LabelTotalTime_BAY.Text = $"Общее время всех маршрутов: {dataService.GetTotalTravelTime(data)} мин";

            var typeStats = dataService.GetTransportTypeStats(data);
            DataGridViewStats_BAY.Rows.Clear();
            foreach (var stat in typeStats)
            {
                DataGridViewStats_BAY.Rows.Add(stat.Key, stat.Value);
            }
        }

        private void ButtonClose_BAY_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}