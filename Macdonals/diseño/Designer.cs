using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//diseño
using System.Drawing.Drawing2D; // <--- Importante arriba
using System.Drawing.Drawing2D; // muy importante arriba

namespace Macdonals.diseño
{
    internal class Designer
    {
        
       public void AplicarBordesRedondeados(Button boton)
       {
           GraphicsPath path = new GraphicsPath();
           path.AddArc(0, 0, 20, 20, 180, 90);
           path.AddArc(boton.Width - 20, 0, 20, 20, 270, 90);
           path.AddArc(boton.Width - 20, boton.Height - 20, 20, 20, 0, 90);
           path.AddArc(0, boton.Height - 20, 20, 20, 90, 90);
           path.CloseAllFigures();
           boton.Region = new Region(path);
       }
       // Método para dibujar un GroupBox redondeado
       public void RedondearGroupBox(GroupBox box)
       {
           box.Paint += (sender, e) =>
           {
               Graphics g = e.Graphics;
               g.SmoothingMode = SmoothingMode.AntiAlias;
               Rectangle rect = box.ClientRectangle;
               rect.Width -= 1;
               rect.Height -= 1;
               GraphicsPath path = new GraphicsPath();
               int radio = 20; // Radio de la curva
               path.AddArc(rect.X, rect.Y, radio, radio, 180, 90);
               path.AddArc(rect.Right - radio, rect.Y, radio, radio, 270, 90);
               path.AddArc(rect.Right - radio, rect.Bottom - radio, radio, radio, 0, 90);
               path.AddArc(rect.X, rect.Bottom - radio, radio, radio, 90, 90);
               path.CloseFigure();

               box.Region = new Region(path);
               g.DrawPath(Pens.Gray, path); // Opcional: dibuja borde gris
           };  
       } 
    }
}
