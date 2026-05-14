namespace Incht.WinForm.MeasurementSystem
{
    partial class FormProductTypeModify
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
            this.btSave = new System.Windows.Forms.Button();
            this.panelButton = new System.Windows.Forms.Panel();
            this.panelConten = new System.Windows.Forms.Panel();
            this.panelButton.SuspendLayout();
            this.SuspendLayout();
            // 
            // btSave
            // 
            this.btSave.Dock = System.Windows.Forms.DockStyle.Right;
            this.btSave.Location = new System.Drawing.Point(172, 5);
            this.btSave.Name = "btSave";
            this.btSave.Size = new System.Drawing.Size(93, 32);
            this.btSave.TabIndex = 5;
            this.btSave.Text = "保存";
            this.btSave.UseVisualStyleBackColor = true;
            this.btSave.Click += new System.EventHandler(this.btSave_Click);
            // 
            // panelButton
            // 
            this.panelButton.BackColor = System.Drawing.SystemColors.Control;
            this.panelButton.Controls.Add(this.btSave);
            this.panelButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButton.Location = new System.Drawing.Point(0, 146);
            this.panelButton.Name = "panelButton";
            this.panelButton.Padding = new System.Windows.Forms.Padding(5);
            this.panelButton.Size = new System.Drawing.Size(270, 42);
            this.panelButton.TabIndex = 6;
            // 
            // panelConten
            // 
            this.panelConten.BackColor = System.Drawing.Color.White;
            this.panelConten.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelConten.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelConten.Location = new System.Drawing.Point(0, 0);
            this.panelConten.Name = "panelConten";
            this.panelConten.Padding = new System.Windows.Forms.Padding(20);
            this.panelConten.Size = new System.Drawing.Size(270, 146);
            this.panelConten.TabIndex = 7;
            // 
            // FormProductTypeModify
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(270, 188);
            this.Controls.Add(this.panelConten);
            this.Controls.Add(this.panelButton);
            this.Name = "FormProductTypeModify";
            this.Text = "添加或修改产品类型";
            this.panelButton.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btSave;
        private System.Windows.Forms.Panel panelButton;
        private System.Windows.Forms.Panel panelConten;
    }
}