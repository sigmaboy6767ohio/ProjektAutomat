using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedButton : Button
{
    private int _borderRadius = 15;

    [Category("Vzhled")]
    [Description("Určuje poloměr zaoblení rohů tlačítka.")]
    [DefaultValue(15)]
    public int BorderRadius
    {
        get => _borderRadius;
        set
        {
            // Zabrání záporným hodnotám
            _borderRadius = Math.Max(0, value);
            UpdateRegion();
            this.Invalidate(); // Okamžitě překreslí tlačítko v Designeru
        }
    }

    // Konstruktor je prázdný – vše (barvy, styl, velikost) zůstává jako u klasického Buttonu

    private GraphicsPath GetFigurePath(RectangleF rect, float radius)
    {
        GraphicsPath path = new GraphicsPath();
        // Ošetření, aby poloměr nebyl větší než polovina výšky nebo šířky tlačítka
        float maxRadius = Math.Min(rect.Width, rect.Height) / 2F;
        float safeRadius = Math.Min(radius, maxRadius);
        float curveSize = safeRadius * 2F;

        path.StartFigure();
        path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
        path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
        path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
        path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void UpdateRegion()
    {
        if (this.Width <= 0 || this.Height <= 0) return;

        if (_borderRadius > 0)
        {
            RectangleF rectSurface = new RectangleF(0, 0, this.Width, this.Height);
            using (GraphicsPath pathSurface = GetFigurePath(rectSurface, _borderRadius))
            {
                this.Region = new Region(pathSurface);
            }
        }
        else
        {
            // Pokud je radius 0, vrátí se standardní obdélníkový tvar
            this.Region = null;
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateRegion();
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        // Vykreslí úplně standardní Windows tlačítko se všemi jeho efekty
        base.OnPaint(pevent);

        // Vyhlazení oříznutých hran, aby nebyly "zubaté"
        if (_borderRadius > 0 && this.Parent != null)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rectSurface = new RectangleF(0, 0, this.Width, this.Height);

            using (GraphicsPath pathSurface = GetFigurePath(rectSurface, _borderRadius))
            using (Pen penSurface = new Pen(this.Parent.BackColor, 2))
            {
                pevent.Graphics.DrawPath(penSurface, pathSurface);
            }
        }
    }
}

