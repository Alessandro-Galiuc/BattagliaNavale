using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;

namespace BattagliaNavale
{
    public class MainForm : Form
    {
        private const int GRID_WIDTH = 10;
        private const int GRID_HEIGHT = 10;

        private Cella[,] griglia = new Cella[GRID_WIDTH, GRID_HEIGHT];

        private Label lblPunteggio;
        private Button btnNuovaPartita;
        private int sottomariniTrovati = 0;

        public MainForm()
        {
            Text = "Battaglia Navale";
            Width = 500;
            Height = 540;

            lblPunteggio = new Label
            {
                Text = "Sub affondati: 0",
                Left = 20,
                Top = 410,
                Width = 200
            };

            btnNuovaPartita = new Button
            {
                Text = "Nuova partita",
                Left = 300,
                Top = 405,
                Width = 120
            };
            btnNuovaPartita.Click += (s, e) => ResetPartita();

            Controls.Add(lblPunteggio);
            Controls.Add(btnNuovaPartita);

            GeneraGriglia();
        }

        private void GeneraGriglia()
        {
            Random rnd = new Random();

            for (int x = 0; x < GRID_WIDTH; x++)
            {
                for (int y = 0; y < GRID_HEIGHT; y++)
                {
                    bool isSub = rnd.Next(100) < 15;



                    // Aggiungo un evento per aggiornare il punteggio
                    cella.Bottone.Click += (s, e) =>
                    {
                        if (cella is CellaSottomarino sub && sub.Colpito)
                            AggiornaPunteggio();
                    };

                    griglia[x, y] = cella;
                    Controls.Add(cella.Bottone);
                }
            }
        }

        private void AggiornaPunteggio()
        {
            sottomariniTrovati++;
            lblPunteggio.Text = $"Sub affondati: {sottomariniTrovati}";
        }

        private void ResetPartita()
        {
            Controls.Clear();
            Controls.Add(lblPunteggio);
            Controls.Add(btnNuovaPartita);

            sottomariniTrovati = 0;
            lblPunteggio.Text = "Sub affondati: 0";

            GeneraGriglia();
        }
    }
}
