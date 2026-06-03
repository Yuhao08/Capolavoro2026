using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Registro
{
    public partial class Form2 : Form
    {
        private Registro registro = new Registro();

        public Form2()
        {
            InitializeComponent();
            numVotoTPS.Maximum = 10;
            numVotoTPS.Minimum = 1;
            numVotoTPS.DecimalPlaces = 1;
            numVotoTPS.Increment = 0.1M;

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void AggiornaListaStudenti()
        {
            lbStudenti.Items.Clear();

            foreach (var s in registro.Studenti)
            {
                lbStudenti.Items.Add(
                    $"{s.Nome} {s.Cognome} - {s.Matricola} | A:{s.Assenze} R:{s.Ritardi} U:{s.Uscite}"
                );
            }
        }

        private void AggiornaListaVotiTPS(Studente s)
        {
            lbTPS.Items.Clear();

            foreach (var v in s.Voti["TPS"])
                lbTPS.Items.Add($"{v.Valore} - {v.Data.ToShortDateString()}");

            // Se vuoi mostrare la media
            lblMediaTPS.Text = $"Media: {CalcolaMediaTPS(s):0.00}";
        }

        private float CalcolaMediaTPS(Studente s)
        {
            var voti = s.Voti["TPS"];

            if (voti.Count == 0)
                return 0;

            return voti.Average(v => v.Valore);
        }


        private void bAggiungi_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(registro);

            if (form3.ShowDialog() == DialogResult.OK)
            {
                Studente nuovo = new Studente(
                    form3.NomeStudente,
                    form3.CognomeStudente,
                    form3.MatricolaStudente
                );

                registro.AggiungiStudente(nuovo);
                registro.Salva();

                AggiornaListaStudenti();
            }
        }

        private void bCarica_Click(object sender, EventArgs e)
        {
            registro.Carica();          
            AggiornaListaStudenti();    

            MessageBox.Show("Dati caricati correttamente!");
        }

        private void bSalva_Click(object sender, EventArgs e)
        {
            registro.Salva();
            MessageBox.Show("Dati salvati correttamente!");
        }

        private void numAssenze_ValueChanged(object sender, EventArgs e)
        {
            if (lbStudenti.SelectedIndex == -1) return;

            registro.Studenti[lbStudenti.SelectedIndex].Assenze = (int)numAssenze.Value;
        }

        private void numRitardi_ValueChanged(object sender, EventArgs e)
        {
            if (lbStudenti.SelectedIndex == -1) return;

            registro.Studenti[lbStudenti.SelectedIndex].Ritardi = (int)numRitardi.Value;
        }

        private void numUscite_ValueChanged(object sender, EventArgs e)
        {
            if (lbStudenti.SelectedIndex == -1) return;

            registro.Studenti[lbStudenti.SelectedIndex].Uscite = (int)numUscite.Value;
        }

        private void btnAggiungiVotoTPS_Click(object sender, EventArgs e)
        {
            if (lbStudenti.SelectedIndex == -1)
            {
                MessageBox.Show("Seleziona prima uno studente!");
                return;
            }

            Studente s = registro.Studenti[lbStudenti.SelectedIndex];

            Voto nuovo = new Voto
            {
                Valore = (float)numVotoTPS.Value,
                Data = dateTimePickerTPS.Value
            };

            s.AggiungiVoto("TPS", nuovo);

            AggiornaListaVotiTPS(s);
            registro.Salva();
        }

        private void btnRimuoviVotoTPS_Click(object sender, EventArgs e)
        {
            if (lbStudenti.SelectedIndex == -1 || lbTPS.SelectedIndex == -1)
            {
                MessageBox.Show("Seleziona uno studente e un voto da rimuovere!");
                return;
            }

            Studente s = registro.Studenti[lbStudenti.SelectedIndex];
            s.Voti["TPS"].RemoveAt(lbTPS.SelectedIndex);

            AggiornaListaVotiTPS(s);
            registro.Salva();
        }

        private void lbStudenti_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbStudenti.SelectedIndex == -1)
                return;

            // Prendo lo studente selezionato
            Studente s = registro.Studenti[lbStudenti.SelectedIndex];

            // Carico assenze, ritardi e uscite
            numAssenze.Value = s.Assenze;
            numRitardi.Value = s.Ritardi;
            numUscite.Value = s.Uscite;

            // Carico i voti TPS
            AggiornaListaVotiTPS(s);

            // Carico la media generale
            lblVotoGenerale.Text = $"Media Generale: {CalcolaMediaGenerale(s):0.00}";
        }

        private float CalcolaMediaGenerale(Studente s)
        {
            float sommaMedie = 0;
            int materieConVoti = 0;

            foreach (var materia in s.Voti)
            {
                if (materia.Value.Count > 0)
                {
                    sommaMedie += materia.Value.Average(v => v.Valore);
                    materieConVoti++;
                }
            }

            if (materieConVoti == 0)
                return 0;

            return sommaMedie / materieConVoti;
        }

    }
}
