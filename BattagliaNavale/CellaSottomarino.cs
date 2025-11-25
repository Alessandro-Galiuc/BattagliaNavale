using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BattagliaNavale
{
    public class CellaSottomarino : Cella
    {
        public bool Colpito { get; private set; } = false;
        public bool Abbattuto { get; set; }
        public int Limite = 8;

        public CellaSottomarino(bool abbattuto, int x, int y) : base(x, y)
        {
            Abbattuto = abbattuto;
        }

        protected override void OnClick()
        {
            Colpito = true;
            Bottone.BackColor = Color.Red;
            Bottone.Text = "X";
        }
        
        protected void AbbattutoSottomarino()
        {
            if(Abbattuto == true && Colpito == true)
            {
                Bottone.BackColor = Color.Gray;
                Bottone.Text = " ";
                MessageBox.Show("Colpito!");
            } else
            {
                Bottone.BackColor = Color.Aqua;
                Bottone.Text = " ";
                MessageBox.Show("Acqua!");
            }
        }
    }
}
