using Incht.Windows;
using Incht.Windows.FontImages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace Incht.WinForm.Framework
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            var workArea = Screen.GetWorkingArea(this);
            this.Size = workArea.Size;
            this.Location = workArea.Location;
            tsMessage.Image = StaticImage.StatusInfo;
            tsMessage.Text = "";
            tsUserInfo.Image = StaticImage.StatusUser;
            tsComputerName.Image = StaticImage.StatusComputer;
            tsComputerName.Text = Environment.MachineName;
        }
        
        public void SetUserName(string name)
        {
            AppFramework.Context.Execute(() =>
            {
                tsUserInfo.Text = name;
            });
        }

        public void SetComputer(string name)
        {
            AppFramework.Context.Execute(() =>
            {
                tsComputerName.Text = name;
            });
        }

        public void TipMessage(string message)
        {
            AppFramework.Context.Execute(() =>
            {
                tsMessage.Text = message;
            });
        }

        public void SetInfo(string info)
        {
            AppFramework.Context.Execute(() =>
            {
                tsInfo.Visible = true;
                tsInfo.Text = info;
            });
        }
    }
}
