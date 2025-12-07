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
    public partial class ChartForm_BAY : Form
    {
        private List<DataService.Transport> data;

        public ChartForm_BAY(List<DataService.Transport> transportData)
        {
            InitializeComponent();
            data = transportData;
        }

        private void ButtonClose_BAY_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
