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
    public partial class EditForm_BAY : Form
    {
        public DataService.Transport TransportData { get; private set; }

        public EditForm_BAY()
        {
            InitializeComponent();
            TransportData = new DataService.Transport();
        }

        public EditForm_BAY(DataService.Transport transport) : this()
        {
            if (transport != null)
            {
                TransportData = transport;
                TextBoxTransportType_BAY.Text = transport.TransportType ?? "";
                TextBoxRouteNumber_BAY.Text = transport.RouteNumber.ToString();
                DateTimePickerStartDate_BAY.Value = transport.StartDate;
                TextBoxStartStop_BAY.Text = transport.StartStop ?? "";
                TextBoxEndStop_BAY.Text = transport.EndStop ?? "";
                TextBoxTravelTime_BAY.Text = transport.TravelTime.ToString();
                TextBoxNotes_BAY.Text = transport.Notes ?? "";
            }
        }

        private void ButtonSave_BAY_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                TransportData.TransportType = TextBoxTransportType_BAY.Text ?? "";
                TransportData.RouteNumber = int.Parse(TextBoxRouteNumber_BAY.Text);
                TransportData.StartDate = DateTimePickerStartDate_BAY.Value;
                TransportData.StartStop = TextBoxStartStop_BAY.Text ?? "";
                TransportData.EndStop = TextBoxEndStop_BAY.Text ?? "";
                TransportData.TravelTime = int.Parse(TextBoxTravelTime_BAY.Text);
                TransportData.Notes = TextBoxNotes_BAY.Text ?? "";

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void ButtonCancel_BAY_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(TextBoxTransportType_BAY.Text))
            {
                MessageBox.Show("Введите вид транспорта!");
                return false;
            }
            if (!int.TryParse(TextBoxRouteNumber_BAY.Text, out _))
            {
                MessageBox.Show("Номер маршрута должен быть числом!");
                return false;
            }
            if (!int.TryParse(TextBoxTravelTime_BAY.Text, out _))
            {
                MessageBox.Show("Время в пути должно быть числом!");
                return false;
            }
            return true;
        }
    }
}