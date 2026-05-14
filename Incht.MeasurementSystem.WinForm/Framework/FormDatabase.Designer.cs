namespace Incht.WinForm.Framework
{
    partial class FormDatabase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label6 = new System.Windows.Forms.Label();
            this.tbDemo = new System.Windows.Forms.TextBox();
            this.btOK = new System.Windows.Forms.Button();
            this.tbConnectionString = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lbSaveType = new System.Windows.Forms.ListBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbFtpPort = new System.Windows.Forms.TextBox();
            this.tbFtpPassword = new System.Windows.Forms.TextBox();
            this.tbFtpUser = new System.Windows.Forms.TextBox();
            this.tbFtpServer = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tbPws = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(26, 257);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 12);
            this.label6.TabIndex = 34;
            this.label6.Text = "SQL连接例子";
            // 
            // tbDemo
            // 
            this.tbDemo.Location = new System.Drawing.Point(29, 282);
            this.tbDemo.Margin = new System.Windows.Forms.Padding(4);
            this.tbDemo.Multiline = true;
            this.tbDemo.Name = "tbDemo";
            this.tbDemo.ReadOnly = true;
            this.tbDemo.Size = new System.Drawing.Size(437, 44);
            this.tbDemo.TabIndex = 33;
            // 
            // btOK
            // 
            this.btOK.Dock = System.Windows.Forms.DockStyle.Right;
            this.btOK.Location = new System.Drawing.Point(831, 10);
            this.btOK.Margin = new System.Windows.Forms.Padding(4);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(121, 33);
            this.btOK.TabIndex = 32;
            this.btOK.Text = "确定";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // tbConnectionString
            // 
            this.tbConnectionString.Location = new System.Drawing.Point(29, 43);
            this.tbConnectionString.Margin = new System.Windows.Forms.Padding(4);
            this.tbConnectionString.Multiline = true;
            this.tbConnectionString.Name = "tbConnectionString";
            this.tbConnectionString.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbConnectionString.Size = new System.Drawing.Size(437, 194);
            this.tbConnectionString.TabIndex = 31;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(797, 160);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(89, 12);
            this.label9.TabIndex = 46;
            this.label9.Text = "文件服务器端口";
            // 
            // lbSaveType
            // 
            this.lbSaveType.FormattingEnabled = true;
            this.lbSaveType.ItemHeight = 12;
            this.lbSaveType.Location = new System.Drawing.Point(495, 43);
            this.lbSaveType.Name = "lbSaveType";
            this.lbSaveType.Size = new System.Drawing.Size(434, 88);
            this.lbSaveType.TabIndex = 45;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(492, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 12);
            this.label8.TabIndex = 44;
            this.label8.Text = "测试原始数据保存方式";
            // 
            // tbFtpPort
            // 
            this.tbFtpPort.Location = new System.Drawing.Point(796, 180);
            this.tbFtpPort.Margin = new System.Windows.Forms.Padding(4);
            this.tbFtpPort.Name = "tbFtpPort";
            this.tbFtpPort.Size = new System.Drawing.Size(133, 21);
            this.tbFtpPort.TabIndex = 43;
            // 
            // tbFtpPassword
            // 
            this.tbFtpPassword.Location = new System.Drawing.Point(492, 304);
            this.tbFtpPassword.Margin = new System.Windows.Forms.Padding(4);
            this.tbFtpPassword.Name = "tbFtpPassword";
            this.tbFtpPassword.Size = new System.Drawing.Size(437, 21);
            this.tbFtpPassword.TabIndex = 42;
            // 
            // tbFtpUser
            // 
            this.tbFtpUser.Location = new System.Drawing.Point(492, 241);
            this.tbFtpUser.Margin = new System.Windows.Forms.Padding(4);
            this.tbFtpUser.Name = "tbFtpUser";
            this.tbFtpUser.Size = new System.Drawing.Size(437, 21);
            this.tbFtpUser.TabIndex = 41;
            // 
            // tbFtpServer
            // 
            this.tbFtpServer.Location = new System.Drawing.Point(492, 180);
            this.tbFtpServer.Margin = new System.Windows.Forms.Padding(4);
            this.tbFtpServer.Name = "tbFtpServer";
            this.tbFtpServer.Size = new System.Drawing.Size(291, 21);
            this.tbFtpServer.TabIndex = 40;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(489, 285);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 12);
            this.label5.TabIndex = 39;
            this.label5.Text = "文件服务器密码";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(489, 222);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 12);
            this.label4.TabIndex = 38;
            this.label4.Text = "文件服务器帐号";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(489, 161);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 12);
            this.label3.TabIndex = 37;
            this.label3.Text = "文件服务器地址";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 24);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 12);
            this.label2.TabIndex = 47;
            this.label2.Text = "服务器数据连接";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.tbPws);
            this.panel1.Controls.Add(this.btOK);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 384);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            this.panel1.Size = new System.Drawing.Size(962, 53);
            this.panel1.TabIndex = 48;
            // 
            // tbPws
            // 
            this.tbPws.Location = new System.Drawing.Point(636, 10);
            this.tbPws.Name = "tbPws";
            this.tbPws.Size = new System.Drawing.Size(166, 21);
            this.tbPws.TabIndex = 33;
            this.tbPws.UseSystemPasswordChar = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.tbConnectionString);
            this.panel2.Controls.Add(this.tbDemo);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.lbSaveType);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.tbFtpPort);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.tbFtpPassword);
            this.panel2.Controls.Add(this.tbFtpServer);
            this.panel2.Controls.Add(this.tbFtpUser);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(962, 384);
            this.panel2.TabIndex = 49;
            // 
            // FormDatabase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(962, 437);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FormDatabase";
            this.Text = "数据库设置";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbDemo;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.TextBox tbConnectionString;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ListBox lbSaveType;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbFtpPort;
        private System.Windows.Forms.TextBox tbFtpPassword;
        private System.Windows.Forms.TextBox tbFtpUser;
        private System.Windows.Forms.TextBox tbFtpServer;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox tbPws;
        private System.Windows.Forms.Panel panel2;
    }
}