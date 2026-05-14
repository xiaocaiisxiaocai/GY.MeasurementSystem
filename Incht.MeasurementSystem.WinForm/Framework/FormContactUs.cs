using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Incht.WinForm.Framework
{
    public partial class FormContactUs : Form
    {
        public FormContactUs()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            webBrowser1.Navigate($"{AppDomain.CurrentDomain.BaseDirectory}Documents\\ContactUs.html");
        }
    }
}
