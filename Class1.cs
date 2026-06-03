using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;



namespace Registro
{
    public class Persona
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }

        public Persona(string nome, string cognome)
        {
            this.Nome = nome;
            this.Cognome = cognome;
        }

    }

    public class Registro
    {
        public List<Studente> Studenti { get; set; } = new List<Studente>();

        private string filePath = "registro.json";

        public void AggiungiStudente(Studente s)
        {
            Studenti.Add(s);
        }

        public void Salva()
        {
            string json = JsonConvert.SerializeObject(Studenti, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        public void Carica()
        {
            if (!File.Exists(filePath))
                return;

            string json = File.ReadAllText(filePath);
            Studenti = JsonConvert.DeserializeObject<List<Studente>>(json);
        }
    }

    public class Voto

    {
        public float Valore { get; set; }
        public DateTime Data { get; set; }

        public override string ToString()
        {
            return $"{Data.ToShortDateString()} - {Valore}";
        }
    }

    public class Studente : Persona
    {
        public int Matricola { get; set; }
        public int Assenze { get; set; }
        public int Ritardi { get; set; }
        public int Uscite { get; set; }

        
        public Dictionary<string, List<Voto>> Voti { get; set; }

        public Studente(string nome, string cognome, int matricola)
            : base(nome, cognome)
        {
            Matricola = matricola;

            Assenze = 0;
            Ritardi = 0;
            Uscite = 0;

            Voti = new Dictionary<string, List<Voto>>()
        {
            { "Italiano", new List<Voto>() },
            { "Storia", new List<Voto>() },
            { "Informatica", new List<Voto>() },
            { "Inglese", new List<Voto>() },
            { "Matematica", new List<Voto>() },
            { "Scienze Motorie", new List<Voto>() },
            { "Telecomunicazioni", new List<Voto>() },
            { "Sistemi e Reti", new List<Voto>() },
            { "Educazione Civica", new List<Voto>() },
            { "TPS", new List<Voto>() }
        };
        }

        public void AggiungiVoto(string materia, Voto voto)
        {
            if (Voti.ContainsKey(materia))
                Voti[materia].Add(voto);
        }

        public List<Voto> GetVoti(string materia)
        {
            if (Voti.ContainsKey(materia))
                return Voti[materia];

            return new List<Voto>();
        }

        public float MediaMateria(string materia)
        {
            if (!Voti.ContainsKey(materia) || Voti[materia].Count == 0)
                return 0;

            return Voti[materia].Average(v => v.Valore);
        }
    }


}
