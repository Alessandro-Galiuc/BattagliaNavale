using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BattagliaNavale
{
    public abstract class Cella
    {
        public Button Bottone { get; private set; }
        public int X { get; }
        public int Y { get; }

        protected Cella(int x, int y)
        {
            X = x;
            Y = y;
            Bottone = new Button
            {
                Width = 40,
                Height = 40,
                Top = y * 40,
                Left = x * 40,
                Text = "",
                BackColor = System.Drawing.Color.LightBlue
            };

            Bottone.Click += (s, e) => OnClick();
        }

        protected abstract void OnClick();
        
    }
}
