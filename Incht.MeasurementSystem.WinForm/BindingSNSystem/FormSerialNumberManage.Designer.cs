
namespace Incht.WinForm.BindingSNSystem
{
    partial class FormSerialNumberManage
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
            this.pvDataGrid = new Incht.Windows.PageViwer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btDelete = new System.Windows.Forms.Button();
            this.tbCSN = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btQuery = new System.Windows.Forms.Button();
            this.tbSN = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pvDataGrid
            // 
            this.pvDataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pvDataGrid.Location = new System.Drawing.Point(0, 127);
            this.pvDataGrid.Margin = new System.Windows.Forms.Padding(4);
            this.pvDataGrid.Name = "pvDataGrid";
            this.pvDataGrid.Size = new System.Drawing.Size(927, 519);
            this.pvDataGrid.TabIndex = 10;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btDelete);
            this.panel1.Controls.Add(this.tbCSN);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btQuery);
            this.panel1.Controls.Add(this.tbSN);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(927, 127);
            this.panel1.TabIndex = 9;
            // 
            // btDelete
            // 
            this.btDelete.Location = new System.Drawing.Point(793, 86);
            this.btDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(110, 26);
            this.btDelete.TabIndex = 66;
            this.btDelete.Text = "解绑";
            this.btDelete.UseVisualStyleBackColor = true;
            // 
            // tbCSN
            // 
            this.tbCSN.Location = new System.Drawing.Point(25, 89);
            this.tbCSN.Margin = new System.Windows.Forms.Padding(4);
            this.tbCSN.MaxLength = 50;
            this.tbCSN.Name = "tbCSN";
            this.tbCSN.Size = new System.Drawing.Size(239, 21);
            this.tbCSN.TabIndex = 64;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 69);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 65;
            this.label1.Text = "出货SN：";
            // 
            // btQuery
            // 
            this.btQuery.Location = new System.Drawing.Point(665, 87);
            this.btQuery.Margin = new System.Windows.Forms.Padding(4);
            this.btQuery.Name = "btQuery";
            this.btQuery.Size = new System.Drawing.Size(110, 26);
            this.btQuery.TabIndex = 63;
            this.btQuery.Text = "查询";
            this.btQuery.UseVisualStyleBackColor = true;
            this.btQuery.Click += new System.EventHandler(this.btQuery_Click);
            // 
            // tbSN
            // 
            this.tbSN.Location = new System.Drawing.Point(25, 39);
            this.tbSN.Margin = new System.Windows.Forms.Padding(4);
            this.tbSN.MaxLength = 50;
            this.tbSN.Name = "tbSN";
            this.tbSN.Size = new System.Drawing.Size(239, 21);
            this.tbSN.TabIndex = 55;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(25, 19);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 56;
            this.label7.Text = "SN号：";
            // 
            // FormSerialNumberManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(927, 646);
            this.Controls.Add(this.pvDataGrid);
            this.Controls.Add(this.panel1);
            this.Name = "FormSerialNumberManage";
            this.Text = "绑定SN信息管理";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Windows.PageViwer pvDataGrid;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btQuery;
        private System.Windows.Forms.TextBox tbSN;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbCSN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btDelete;
    }
}