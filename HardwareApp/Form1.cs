using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using Microsoft.Data.Sqlite;

namespace HardwareApp
{
    public partial class Form1 : Form
    {
        // Use a standard SQLite connection string format (no "Version=3")
        string cs = "Data Source=HardwareDB.db";
        public Form1()
        {
            InitializeComponent();

            listView1.Columns.Add("Nume", 150);
            listView1.Columns.Add("Procesor", 100);
            listView1.Columns.Add("Pret", 80);
            listView1.Columns.Add("Socket", 80);
            listView1.Columns.Add("Nr Nuclee", 80);
            listView1.Columns.Add("Frecventa", 80);
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            Procesor procesorNou= new Procesor();
            FormProcesor fp= new FormProcesor(procesorNou);

            if(fp.ShowDialog()==DialogResult.OK)
            {
                ListViewItem lv = new ListViewItem(new string[]
                {
                    procesorNou.Nume,
                    procesorNou.Producator,
                    procesorNou.Pret.ToString(),
                    procesorNou.TipSocket,
                    procesorNou.NrNuclee.ToString(),
                    procesorNou.Frecventa.ToString()
                });

                lv.Tag= procesorNou;
                listView1.Items.Add(lv);    
            }
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            XmlWriter xw = XmlWriter.Create("procesoare.xml");
            xw.WriteStartDocument();
            xw.WriteStartElement("Procesoare");

            foreach(ListViewItem lv in listView1.Items)
            {
                Procesor p=(Procesor)lv.Tag;
                xw.WriteStartElement("Procesor");

                xw.WriteElementString("Nume", p.Nume);
                xw.WriteElementString("Producator", p.Producator);
                xw.WriteElementString("Pret", p.Pret.ToString());
                xw.WriteElementString("AnFabricatie", p.AnFabricatie.ToString());
                xw.WriteElementString("Descriere", p.Descriere);
                xw.WriteElementString("NrNuclee", p.NrNuclee.ToString());
                xw.WriteElementString("Frecventa", p.Frecventa.ToString());
                xw.WriteElementString("TipSocket", p.TipSocket);

                xw.WriteEndElement();
            }
            xw.WriteEndElement();
            xw.WriteEndDocument();
            xw.Close();

            MessageBox.Show("Date salvate cu succes!");
        }

        private void btnIncarca_Click(object sender, EventArgs e)
        {
            if (!File.Exists("procesoare.xml"))
            {
                MessageBox.Show("Fisierul nu exista");
                return;
            }
            listView1.Items.Clear();

            XmlDocument doc = new XmlDocument();
            doc.Load("procesoare.xml");

            XmlNodeList noduri = doc.GetElementsByTagName("Procesor");

            foreach(XmlNode nod in noduri)
            {
                Procesor p = new Procesor();
                p.Nume = nod["Nume"].InnerText;
                p.Producator = nod["Producator"].InnerText;
                p.Pret = float.Parse(nod["Pret"].InnerText);
                p.AnFabricatie = int.Parse(nod["AnFabricatie"].InnerText);
                p.Descriere = nod["Descriere"].InnerText;
                p.NrNuclee = int.Parse(nod["NrNuclee"].InnerText);
                p.Frecventa = double.Parse(nod["Frecventa"].InnerText);
                p.TipSocket = nod["TipSocket"].InnerText;

                ListViewItem lv = new ListViewItem(new string[]
                {
                    p.Nume, 
                    p.Producator, 
                    p.Pret.ToString(), 
                    p.TipSocket,
                    p.NrNuclee.ToString(), 
                    p.Frecventa.ToString()
                });

                lv.Tag = p;
                listView1.Items.Add(lv);
            }
            MessageBox.Show("Date incarcate cu succes!");
        }

        private void adaugaProcesorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAdauga_Click(sender, e);
        }

        private void salveazaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnSalveaza_Click(sender, e);
        }

        private void incarcaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnIncarca_Click(sender, e);
        }

        private void iesireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void despreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Aplicatie Hardware - Componente si Calculatoare");
        }

        private void adaugaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAdauga_Click(sender, e);
        }

        private void stergeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }
            else
            {
                MessageBox.Show("Selectati un procesor din lista!");
            }
        }

        private void editeazaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem lv = listView1.SelectedItems[0];
                Procesor p = (Procesor)lv.Tag;

                FormProcesor fp = new FormProcesor(p);
                if (fp.ShowDialog() == DialogResult.OK)
                {
                    lv.SubItems[0].Text = p.Nume;
                    lv.SubItems[1].Text = p.Producator;
                    lv.SubItems[2].Text = p.Pret.ToString();
                    lv.SubItems[3].Text = p.TipSocket;
                    lv.SubItems[4].Text = p.NrNuclee.ToString();
                    lv.SubItems[5].Text = p.Frecventa.ToString();
                }
            }
            else
                MessageBox.Show("Selectati un procesor din lista!");
        }

        private void btnGrafic_Click(object sender, EventArgs e)
        {
            List<Procesor> lista = new List<Procesor>();

            foreach(ListViewItem lv in listView1.Items)
            {
                lista.Add((Procesor)lv.Tag);
            }
            if (lista.Count == 0)
            {
                MessageBox.Show("Nu exista procesoare in lista!");
                return;
            }
            FormGrafic fg = new FormGrafic(lista);
            fg.ShowDialog();
        }

        private void graficToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnGrafic_Click(sender, e);
        }

        private void btnPrinteaza_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float y = 50;
            Font font = new Font("Arial", 12);
            Font fontTitlu = new Font("Arial", 14, FontStyle.Bold);

            e.Graphics.DrawString("Lista Procesoare", fontTitlu, Brushes.Black, 50, y);
            y += 40;

            foreach(ListViewItem lv in listView1.Items)
            {
                Procesor p = (Procesor)lv.Tag;
                string linie = p.Nume + " | " + p.Producator + " | " + p.Pret + " RON | " + p.TipSocket;
                e.Graphics.DrawString(linie, font, Brushes.Black, 50, y);
                y += 25;
            }
        }

        private void printeazaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnPrinteaza_Click(sender, e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void listView1_ItemDrag_1(object sender, ItemDragEventArgs e)
        {
            ListViewItem lv = (ListViewItem)e.Item;
            Procesor p = (Procesor)lv.Tag;
            listView1.DoDragDrop(p.Nume, DragDropEffects.Copy);

        }

        private void listBox1_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void listBox1_DragDrop(object sender, DragEventArgs e)
        {
            string nume = (string)e.Data.GetData(typeof(string));
            listBox1.Items.Add(nume);
        }

        private void btnSalveazaDB_Click(object sender, EventArgs e)
        {
            XmlWriter xw = XmlWriter.Create("procesoare.xml");
            xw.WriteStartDocument();
            xw.WriteStartElement("Procesoare");

            foreach (ListViewItem lv in listView1.Items)
            {
                Procesor p = (Procesor)lv.Tag;
                xw.WriteStartElement("Procesor");
                xw.WriteElementString("Nume", p.Nume);
                xw.WriteElementString("Producator", p.Producator);
                xw.WriteElementString("Pret", p.Pret.ToString());
                xw.WriteElementString("AnFabricatie", p.AnFabricatie.ToString());
                xw.WriteElementString("Descriere", p.Descriere);
                xw.WriteElementString("NrNuclee", p.NrNuclee.ToString());
                xw.WriteElementString("Frecventa", p.Frecventa.ToString());
                xw.WriteElementString("TipSocket", p.TipSocket);
                xw.WriteEndElement();
            }

            xw.WriteEndElement();
            xw.WriteEndDocument();
            xw.Close();
            MessageBox.Show("Date salvate cu succes!");
        }

        private void btnIncarcaDB_Click(object sender, EventArgs e)
        {

            if(!File.Exists("procesoare.xml")){
                MessageBox.Show("Fisierul nu exista!");
                return;
            }

            listView1.Items.Clear();

            XmlDocument doc = new XmlDocument();
            doc.Load("procesoare.xml");

            XmlNodeList noduri = doc.GetElementsByTagName("Procesor");

            foreach (XmlNode nod in noduri)
            {
                Procesor p = new Procesor();
                p.Nume = nod["Nume"].InnerText;
                p.Producator = nod["Producator"].InnerText;
                p.Pret = float.Parse(nod["Pret"].InnerText);
                p.AnFabricatie = int.Parse(nod["AnFabricatie"].InnerText);
                p.Descriere = nod["Descriere"].InnerText;
                p.NrNuclee = int.Parse(nod["NrNuclee"].InnerText);
                p.Frecventa = double.Parse(nod["Frecventa"].InnerText);
                p.TipSocket = nod["TipSocket"].InnerText;

                ListViewItem lv = new ListViewItem(new string[]
                {
            p.Nume, p.Producator, p.Pret.ToString(),
            p.TipSocket, p.NrNuclee.ToString(),
            p.Frecventa.ToString()
                });

                lv.Tag = p;
                listView1.Items.Add(lv);
            }

            MessageBox.Show("Date incarcate cu succes!");
        

        }
    }
}
