using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MoveR_Wearable
{
    public partial class Plot : Form
    {
        public Plot()
        {
            InitializeComponent();
        }

        public void SetPlotModel(OxyPlot.PlotModel model)
        {
            Time_Series.Model = model;
            Time_Series.InvalidatePlot(true);
        }


        private void Time_Series_Click(object sender, EventArgs e)
        {

        }
    }
}
