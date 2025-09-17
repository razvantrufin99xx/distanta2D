/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 9/9/2025
 * Time: 4:31 AM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace distanta2D
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		public int w;
		public int h;
		public int mx;
		public int my;
		
		 public float distantaintredouapuncte2dxy(float x1, float y1, float x2, float y2)

        {

            float c;

            c = (float)Math.Sqrt(Math.Abs(x1 - x2) * Math.Abs(x1 - x2) + Math.Abs(y1 - y2) * Math.Abs(y1 - y2));

            return c;

        }
		void MainFormLoad(object sender, EventArgs e)
		{
			w = this.Width;
			h = this.Height;
			mx = w/2;
			my = h/2;
			
			
		}
		void MainFormMouseMove(object sender, MouseEventArgs e)
		{
			
			float z = distantaintredouapuncte2dxy(e.X,e.Y,mx,my);
			Text = z.ToString();
			
			this.panel1.Height = (int)z;
			this.panel1.Top = h-(int)z;
			
			this.panel2.Width = (int)z;
			this.panel2.Left = w-(int)z;
		}
		 
		 
	}
}
