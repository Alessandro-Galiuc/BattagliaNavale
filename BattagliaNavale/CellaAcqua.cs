using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattagliaNavale
{
    public class CellaAcqua : Cella
    {
        public CellaAcqua(int x, int y) : base(x, y) { }

        protected override void OnClick()
        {
            Bottone.BackColor = Color.Aqua;
            Bottone.Text = " ";
        }
    }
}
