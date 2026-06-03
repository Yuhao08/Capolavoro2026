using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Registro
{


    public partial class Form3 : Form
    {
        private Registro registro = new Registro();

        public string NomeStudente { get; private set; }
        public string CognomeStudente { get; private set; }
        public int MatricolaStudente { get; private set; }

        public Form3(Registro r)
        {
            InitializeComponent();
            registro = r;
        }



        private void btnConferma_Click(object sender, EventArgs e)
        {
           
            if (!int.TryParse(numMatricola.Text, out int matricola))
            {
                MessageBox.Show("La matricola deve essere un numero intero.");
                return;
            }

            
            if (matricola <= 0)
            {
                MessageBox.Show("La matricola deve essere maggiore di zero.");
                return;
            }

            // Controllo duplicati
            if (registro.Studenti.Any(s => s.Matricola == matricola))
            {
                MessageBox.Show("Questa matricola esiste già.");
                return;
            }
            NomeStudente = tbNome.Text;
            CognomeStudente = tbCognome.Text;
            MatricolaStudente = (int)numMatricola.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAnnulla_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

