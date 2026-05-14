namespace Incht.WinForm.MeasurementSystem
{
    partial class FormSelectWorkInfo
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
            this.panelConten = new System.Windows.Forms.Panel();
            this.btEnter = new System.Windows.Forms.Button();
            this.lbCustomerName = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelConten
            // 
            this.panelConten.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelConten.Location = new System.Drawing.Point(0, 79);
            this.panelConten.Name = "panelConten";
            this.panelConten.Padding = new System.Windows.Forms.Padding(30, 30, 40, 10);
            this.panelConten.Size = new System.Drawing.Size(405, 262);
            this.panelConten.TabIndex = 0;
            // 
            // btEnter
            // 
            this.btEnter.Dock = System.Windows.Forms.DockStyle.Right;
            this.btEnter.Location = new System.Drawing.Point(261, 10);
            this.btEnter.Name = "btEnter";
            this.btEnter.Size = new System.Drawing.Size(134, 40);
            this.btEnter.TabIndex = 1;
            this.btEnter.Text = "确定";
            this.btEnter.UseVisualStyleBackColor = true;
            this.btEnter.Click += new System.EventHandler(this.btEnter_Click);
            // 
            // lbCustomerName
            // 
            this.lbCustomerName.AutoSize = true;
            this.lbCustomerName.Font = new System.Drawing.Font("微软雅黑", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbCustomerName.Location = new System.Drawing.Point(112, 34);
            this.lbCustomerName.Name = "lbCustomerName";
            this.lbCustomerName.Size = new System.Drawing.Size(138, 28);
            this.lbCustomerName.TabIndex = 50;
            this.lbCustomerName.Text = "客户公司名称";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SteelBlue;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 74);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(405, 5);
            this.panel2.TabIndex = 49;
            // 
            // pbLogo
            // 
            this.pbLogo.BackColor = System.Drawing.Color.Transparent;
            this.pbLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbLogo.Location = new System.Drawing.Point(23, 12);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(84, 57);
            this.pbLogo.TabIndex = 51;
            this.pbLogo.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.pbLogo);
            this.panel3.Controls.Add(this.lbCustomerName);
            this.panel3.Controls.Add(this.panel2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(405, 79);
            this.panel3.TabIndex = 52;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btEnter);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 341);
            this.panel4.Name = "panel4";
            this.panel4.Padding = new System.Windows.Forms.Padding(10);
            this.panel4.Size = new System.Drawing.Size(405, 60);
            this.panel4.TabIndex = 53;
            // 
            // FormSelectWorkInfo
            // 
            this.AcceptButton = this.btEnter;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(405, 401);
            this.Controls.Add(this.panelConten);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Name = "FormSelectWorkInfo";
            this.Text = "测试作业选择";
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelConten;
        private System.Windows.Forms.Button btEnter;
        private System.Windows.Forms.Label lbCustomerName;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
    }
}