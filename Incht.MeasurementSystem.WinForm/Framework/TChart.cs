using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.WinForm.Framework
{
    public class TChart : Steema.TeeChart.TChart
    {
        public TChart()
        {
            InitializeComponent();
        }
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // TChart
            // 
            this.Aspect.ZOffset = 0D;
            this.Aspect.ColorPaletteIndex = 0;
            this.Aspect.View3D = false;
            this.Aspect.ZOffset = 0D;
            
            //this.Header.Visible = false;

            this.Legend.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.Legend.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Legend.Brush.Gradient.SigmaFocus = 0F;
            this.Legend.Brush.Gradient.SigmaScale = 0F;
            
            this.Legend.Font.Brush.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.Legend.FontSeriesColor = true;
            this.Legend.LegendStyle = Steema.TeeChart.LegendStyles.Series;
          
            this.Panel.Brush.Color = System.Drawing.Color.Transparent;
            this.Panel.Brush.Gradient.SigmaFocus = 0F;
            this.Panel.Brush.Gradient.SigmaScale = 0F;
            this.Panel.MarginBottom = 2D;
            this.Panel.MarginLeft = 2D;
            this.Panel.MarginRight = 2D;
            this.Panel.MarginTop = 8D;
            this.Panel.MarginUnits = Steema.TeeChart.PanelMarginUnits.Pixels;

         
            this.Walls.Back.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
          
            this.Walls.Bottom.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.Walls.Bottom.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Walls.Bottom.Brush.Gradient.SigmaFocus = 0F;
            this.Walls.Bottom.Brush.Gradient.SigmaScale = 0F;
            this.Walls.Bottom.Brush.Gradient.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
         
            this.Walls.Left.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.Walls.Left.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Walls.Left.Brush.Gradient.SigmaFocus = 0F;
            this.Walls.Left.Brush.Gradient.SigmaScale = 0F;
            this.Walls.Left.Brush.Gradient.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
       
            this.Walls.Right.Brush.Color = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
           
            this.Walls.Right.Brush.Gradient.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(0)))));
            this.Walls.Right.Brush.Gradient.MiddleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Walls.Right.Brush.Gradient.SigmaFocus = 0F;
            this.Walls.Right.Brush.Gradient.SigmaScale = 0F;
            this.Walls.Right.Brush.Gradient.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Walls.Visible = false;

            this.Axes.Depth.TicksInner.Visible = true;
            this.Axes.DepthTop.TicksInner.Visible = true;

            this.Axes.Bottom.TicksInner.Visible = true;
            this.Axes.Left.TicksInner.Visible = true;

            this.Axes.Right.TicksInner.Visible = true;
            this.Axes.Right.Visible = false;
            this.Axes.Top.Labels.Visible = false;
            this.Axes.Top.TicksInner.Visible = true;
            
            this.ResumeLayout(false);
        }
    }
}
