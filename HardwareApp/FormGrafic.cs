using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace HardwareApp
{
    public partial class FormGrafic : Form
    {
        List<Procesor> listaProcesoare;
        public FormGrafic(List<Procesor> lista)
        {
            InitializeComponent();
            listaProcesoare = lista;
        }

        private void FormGrafic_Load(object sender, EventArgs e)
        {
            chart1.Series.Clear();

            Series serie = new Series("Preturi Procesoare");
            serie.ChartType = SeriesChartType.Bar;

            foreach(Procesor p in listaProcesoare)
            {
                serie.Points.AddXY(p.Nume, p.Pret);
            }
            chart1.Series.Add(serie);
            chart1.Titles.Add("Preturi Procesoare");
        }
    }
}
