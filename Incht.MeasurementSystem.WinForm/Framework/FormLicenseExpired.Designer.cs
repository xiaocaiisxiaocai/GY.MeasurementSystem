namespace Incht.WinForm.Framework
{
    partial class FormLicenseExpired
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
            this.label3 = new System.Windows.Forms.Label();
            this.btEnter = new System.Windows.Forms.Button();
            this.tbLicense = new System.Windows.Forms.TextBox();
            this.tbMachineCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 272);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(262, 15);
            this.label3.TabIndex = 10;
            this.label3.Text = "请将识别码提供给供应商，获取授权号";
            // 
            // btEnter
            // 
            this.btEnter.Location = new System.Drawing.Point(304, 258);
            this.btEnter.Name = "btEnter";
            this.btEnter.Size = new System.Drawing.Size(171, 42);
            this.btEnter.TabIndex = 9;
            this.btEnter.Text = "确定";
            this.btEnter.UseVisualStyleBackColor = true;
            this.btEnter.Click += new System.EventHandler(this.btEnter_Click);
            // 
            // tbLicense
            // 
            this.tbLicense.Location = new System.Drawing.Point(22, 147);
            this.tbLicense.Multiline = true;
            this.tbLicense.Name = "tbLicense";
            this.tbLicense.Size = new System.Drawing.Size(453, 92);
            this.tbLicense.TabIndex = 8;
            // 
            // tbMachineCode
            // 
            this.tbMachineCode.Location = new System.Drawing.Point(22, 37);
            this.tbMachineCode.Multiline = true;
            this.tbMachineCode.Name = "tbMachineCode";
            this.tbMachineCode.ReadOnly = true;
            this.tbMachineCode.Size = new System.Drawing.Size(453, 62);
            this.tbMachineCode.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 5;
            this.label2.Text = "授权序号";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "本机识别码";
            // 
            // FormLicenseExpired
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(508, 331);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btEnter);
            this.Controls.Add(this.tbLicense);
            this.Controls.Add(this.tbMachineCode);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormLicenseExpired";
            this.Text = "系统授权";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btEnter;
        private System.Windows.Forms.TextBox tbLicense;
        private System.Windows.Forms.TextBox tbMachineCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}