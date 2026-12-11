using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class KruhovyRadioButton : RadioButton
{
    public KruhovyRadioButton()
    {
        this.Appearance = Appearance.Button; // Chová se jako tlačítko
        this.FlatStyle = FlatStyle.Flat;
        this.FlatAppearance.BorderSize = 0;
        this.Size = new Size(40, 40); // Stejná šířka a výška pro dokonalý kruh
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias; // Vyhlazení hran

        // Vyčištění pozadí barvou rodiče (formuláře)
        g.Clear(this.Parent.BackColor);

        // Barva podle toho, zda je zaškrtnuto
        Color barva = this.Checked ? Color.DodgerBlue : Color.LightGray;

        using (SolidBrush brush = new SolidBrush(barva))
        {
            g.FillEllipse(brush, 1, 1, this.Width - 3, this.Height - 3);
        }

        // Vykreslení textu doprostřed
        TextRenderer.DrawText(g, this.Text, this.Font, this.ClientRectangle,
            this.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        // Zajistí, že klikací oblast bude také kulatá
        using (GraphicsPath path = new GraphicsPath())
        {
            path.AddEllipse(0, 0, this.Width, this.Height);
            this.Region = new Region(path);
        }
    }
}

