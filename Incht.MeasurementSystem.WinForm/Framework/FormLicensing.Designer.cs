namespace Incht.WinForm.Framework
{
    partial class FormLicensing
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
            this.tbLicense = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbFtpPort = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbDemo = new System.Windows.Forms.TextBox();
            this.tbFtpPassword = new System.Windows.Forms.TextBox();
            this.tbFtpUser = new System.Windows.Forms.TextBox();
            this.tbFtpServer = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btOK = new System.Windows.Forms.Button();
            this.tbConnectionString = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbMachineCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbSaveType = new System.Windows.Forms.ListBox();
            this.label9 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tbLicense
            // 
            this.tbLicense.Location = new System.Drawing.Point(13, 108);
            this.tbLicense.Multiline = true;
            this.tbLicense.Name = "tbLicense";
            this.tbLicense.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbLicense.Size = new System.Drawing.Size(437, 121);
            this.tbLicense.TabIndex = 33;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 90);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 15);
            this.label7.TabIndex = 32;
            this.label7.Text = "授权序号";
            // 
            // tbFtpPort
            // 
            this.tbFtpPort.Location = new System.Drawing.Point(824, 190);
            this.tbFtpPort.Margin = new System.Windows.Forms.Padding(4);
            this.tbFtpPort.Name = "tbFtpPort";
            this.tbFtpPort.Size = new System.Drawing.Size(133, 25);
            this.tbFtpPort.TabIndex = 31;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(9, 318);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 15);
            this.label6.TabIndex = 30;
            this.label6.Text = "SQL连接例子";
            // 
            // tbDemo
            // 
            this.tbDemo.Location = new System.Drawing.Point(12, 343);
            this.tbDemo.Margin = new System.Windows.Forms.Padding(4);
            this.tbDemo.Multiline = true;
            this.tbDemo.Name = "tbDemo";
            this.tbDemo.ReadOnly = true;
            this.tbDemo.Size = new System.Drawing.Size(437, 44);
            this.tbDemo.TabIndex = 29;
            // 
            // tbFtpPassword
            // 
            this.tbFtpPassword.Location = new System.Drawing.Point(520, 314);
            this.tbFtpPassword.Margin = new System.Windows.Forms.Padding(4);
            this.tbFtpPassword.Name = "tbFtpPassword";
            this.tbFtpPassword.Size = new System.Drawing.Size(437, 25);
            this.tbFtpPassword.TabIndex = 27;
            // 
            // tbFtpUser
            // 
            this.tbFtpUser.Location = new System.Drawing.Point(520, 251);
            this.tbFtpUser.Margin = new System.Windows.Forms.Padding(4);
            this.tbFtpUser.Name = "tbFtpUser";
            this.tbFtpUser.Size = new System.Drawing.Size(437, 25);
            this.tbFtpUser.TabIndex = 26;
            // 
            // tbFtpServer
            // 
            this.tbFtpServer.Location = new System.Drawing.Point(520, 190);
            this.tbFtpServer.Margin = new System.Windows.Forms.Padding(4);
            this.tbFtpServer.Name = "tbFtpServer";
            this.tbFtpServer.Size = new System.Drawing.Size(291, 25);
            this.tbFtpServer.TabIndex = 25;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(517, 295);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 15);
            this.label5.TabIndex = 24;
            this.label5.Text = "文件服务器密码";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(517, 232);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 15);
            this.label4.TabIndex = 23;
            this.label4.Text = "文件服务器帐号";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(517, 171);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 15);
            this.label3.TabIndex = 22;
            this.label3.Text = "文件服务器地址";
            // 
            // btOK
            // 
            this.btOK.Location = new System.Drawing.Point(836, 359);
            this.btOK.Margin = new System.Windows.Forms.Padding(4);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(121, 45);
            this.btOK.TabIndex = 21;
            this.btOK.Text = "确定";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // tbConnectionString
            // 
            this.tbConnectionString.Location = new System.Drawing.Point(13, 251);
            this.tbConnectionString.Margin = new System.Windows.Forms.Padding(4);
            this.tbConnectionString.Multiline = true;
            this.tbConnectionString.Name = "tbConnectionString";
            this.tbConnectionString.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbConnectionString.Size = new System.Drawing.Size(437, 63);
            this.tbConnectionString.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 232);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 15);
            this.label2.TabIndex = 19;
            this.label2.Text = "服务器数据连接";
            // 
            // tbMachineCode
            // 
            this.tbMachineCode.Location = new System.Drawing.Point(13, 35);
            this.tbMachineCode.Margin = new System.Windows.Forms.Padding(4);
            this.tbMachineCode.Multiline = true;
            this.tbMachineCode.Name = "tbMachineCode";
            this.tbMachineCode.ReadOnly = true;
            this.tbMachineCode.Size = new System.Drawing.Size(437, 46);
            this.tbMachineCode.TabIndex = 18;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 15);
            this.label1.TabIndex = 17;
            this.label1.Text = "机器识别码";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(520, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(157, 15);
            this.label8.TabIndex = 34;
            this.label8.Text = "测试原始数据保存方式";
            // 
            // lbSaveType
            // 
            this.lbSaveType.FormattingEnabled = true;
            this.lbSaveType.ItemHeight = 15;
            this.lbSaveType.Location = new System.Drawing.Point(523, 53);
            this.lbSaveType.Name = "lbSaveType";
            this.lbSaveType.Size = new System.Drawing.Size(434, 94);
            this.lbSaveType.TabIndex = 35;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(825, 170);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(112, 15);
            this.label9.TabIndex = 36;
            this.label9.Text = "文件服务器端口";
            // 
            // FormLicensing
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(987, 426);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lbSaveType);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.tbLicense);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tbFtpPort);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.tbDemo);
            this.Controls.Add(this.tbFtpPassword);
            this.Controls.Add(this.tbFtpUser);
            this.Controls.Add(this.tbFtpServer);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btOK);
            this.Controls.Add(this.tbConnectionString);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbMachineCode);
            this.Controls.Add(this.label1);
            this.Name = "FormLicensing";
            this.Text = "系统授权";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbLicense;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbFtpPort;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbDemo;
        private System.Windows.Forms.TextBox tbFtpPassword;
        private System.Windows.Forms.TextBox tbFtpUser;
        private System.Windows.Forms.TextBox tbFtpServer;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.TextBox tbConnectionString;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbMachineCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ListBox lbSaveType;
        private System.Windows.Forms.Label label9;
    }
}