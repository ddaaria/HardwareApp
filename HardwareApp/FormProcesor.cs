using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HardwareApp
{
    public partial class FormProcesor : Form
    {
        Procesor procesorLocal;
        public FormProcesor(Procesor p)
        {
            InitializeComponent();
            procesorLocal = p;
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            if (tbNume.Text==""|| tbProducator.Text == "" || tbSocket.Text == "" || tbDescriere.Text == "")
            {
                MessageBox.Show("Completati toate campurile!");
                this.DialogResult = DialogResult.None;
                return;
            }

            try
            {
                procesorLocal.Nume = tbNume.Text;
                procesorLocal.Producator = tbProducator.Text;
                procesorLocal.Pret = float.Parse(tbPret.Text);
                procesorLocal.Descriere = tbDescriere.Text;
                procesorLocal.NrNuclee = int.Parse(tbNrNuclee.Text);
                procesorLocal.Frecventa = double.Parse(tbFrecventa.Text);
                procesorLocal.TipSocket = tbSocket.Text;
            }
            catch
            {
                MessageBox.Show("Valorile numerice sunt incorecte!");
                this.DialogResult= DialogResult.None;
            }

        }
        private void tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Return)
            {
                this.SelectNextControl((Control)sender, true, true, true, true);
                e.Handled = true;
            }
        }
    }
}
