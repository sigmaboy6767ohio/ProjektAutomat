using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TvujNazevProjektu // <-- TADY SI UPRAV NAZEV PROJEKTU
{
    public class CustomLabel : Label
    {
        private Color _borderColor = Color.Black;
        private int _borderThickness = 2;

        // Vlastnost pro barvu ohraničení v Properties okně
        [Category("Appearance")]
        [Description("Barva ohraničení labelu.")]
        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; this.Invalidate(); } // překreslí při změně
        }

        // Vlastnost pro tloušťku ohraničení v Properties okně
        [Category("Appearance")]
        [Description("Tloušťka ohraničení v pixelech (0 = bez rámečku).")]
        public int BorderThickness
        {
            get { return _borderThickness; }
            set { _borderThickness = value; this.Invalidate(); }
        }

        public CustomLabel()
        {
            // Vypneme AutoSize, aby šel label libovolně roztahovat do šířky i výšky
            this.AutoSize = false;

            // Výchozí nastavení
            this.TextAlign = ContentAlignment.MiddleCenter;
            this.BackColor = Color.LightGray;
            this.Size = new Size(150, 50);
        }

        // Vlastní vykreslení rámečku
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (_borderThickness > 0)
            {
                using (Pen pen = new Pen(_borderColor, _borderThickness))
                {
                    // Zarovnání pera dovnitř, aby se rámeček neořízl na okrajích
                    pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
                    e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
                }
            }
        }
    }
}

