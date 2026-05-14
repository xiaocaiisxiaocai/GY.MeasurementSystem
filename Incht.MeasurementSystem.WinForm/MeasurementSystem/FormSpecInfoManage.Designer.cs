namespace Incht.WinForm.MeasurementSystem
{
    partial class FormSpecInfoManage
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
            this.btDelete = new System.Windows.Forms.Button();
            this.btModify = new System.Windows.Forms.Button();
            this.btAdd = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btQuery = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btAudit = new System.Windows.Forms.Button();
            this.pvDataGrid = new Incht.Windows.PageViwer();
            this.btCopy = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btDelete
            // 
            this.btDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDelete.Location = new System.Drawing.Point(221, 5);
            this.btDelete.Margin = new System.Windows.Forms.Padding(5);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(62, 27);
            this.btDelete.TabIndex = 8;
            this.btDelete.Text = "删除";
            this.btDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDelete.UseVisualStyleBackColor = true;
            // 
            // btModify
            // 
            this.btModify.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btModify.Location = new System.Drawing.Point(77, 5);
            this.btModify.Margin = new System.Windows.Forms.Padding(5);
            this.btModify.Name = "btModify";
            this.btModify.Size = new System.Drawing.Size(62, 27);
            this.btModify.TabIndex = 7;
            this.btModify.Text = "修改";
            this.btModify.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btModify.UseVisualStyleBackColor = true;
            // 
            // btAdd
            // 
            this.btAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btAdd.Location = new System.Drawing.Point(5, 5);
            this.btAdd.Margin = new System.Windows.Forms.Padding(5);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(62, 27);
            this.btAdd.TabIndex = 6;
            this.btAdd.Text = "添加";
            this.btAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btAdd.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(967, 64);
            this.panel2.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btQuery);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(591, 64);
            this.panel1.TabIndex = 4;
            // 
            // btQuery
            // 
            this.btQuery.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btQuery.Location = new System.Drawing.Point(272, 16);
            this.btQuery.Name = "btQuery";
            this.btQuery.Size = new System.Drawing.Size(69, 25);
            this.btQuery.TabIndex = 2;
            this.btQuery.Text = "搜索";
            this.btQuery.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btQuery.UseVisualStyleBackColor = true;
            this.btQuery.Click += new System.EventHandler(this.btQuery_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(90, 18);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(157, 21);
            this.textBox1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "规格名称";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.flowLayoutPanel1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel4.Location = new System.Drawing.Point(591, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(376, 64);
            this.panel4.TabIndex = 3;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btAdd);
            this.flowLayoutPanel1.Controls.Add(this.btModify);
            this.flowLayoutPanel1.Controls.Add(this.btCopy);
            this.flowLayoutPanel1.Controls.Add(this.btDelete);
            this.flowLayoutPanel1.Controls.Add(this.btAudit);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 20);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(376, 44);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // btAudit
            // 
            this.btAudit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btAudit.Location = new System.Drawing.Point(293, 5);
            this.btAudit.Margin = new System.Windows.Forms.Padding(5);
            this.btAudit.Name = "btAudit";
            this.btAudit.Size = new System.Drawing.Size(62, 27);
            this.btAudit.TabIndex = 9;
            this.btAudit.Text = "审核";
            this.btAudit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btAudit.UseVisualStyleBackColor = true;
            // 
            // pvDataGrid
            // 
            this.pvDataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pvDataGrid.Location = new System.Drawing.Point(0, 64);
            this.pvDataGrid.Margin = new System.Windows.Forms.Padding(4);
            this.pvDataGrid.Name = "pvDataGrid";
            this.pvDataGrid.Size = new System.Drawing.Size(967, 523);
            this.pvDataGrid.TabIndex = 2;
            // 
            // btCopy
            // 
            this.btCopy.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btCopy.Location = new System.Drawing.Point(149, 5);
            this.btCopy.Margin = new System.Windows.Forms.Padding(5);
            this.btCopy.Name = "btCopy";
            this.btCopy.Size = new System.Drawing.Size(62, 27);
            this.btCopy.TabIndex = 10;
            this.btCopy.Text = "复制";
            this.btCopy.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btCopy.UseVisualStyleBackColor = true;
            // 
            // FormSpecInfoManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(967, 587);
            this.Controls.Add(this.pvDataGrid);
            this.Controls.Add(this.panel2);
            this.Name = "FormSpecInfoManage";
            this.Text = "测试规格管理";
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btAdd;
        private System.Windows.Forms.Button btModify;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Windows.PageViwer pvDataGrid;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btQuery;
        private System.Windows.Forms.Button btAudit;
        private System.Windows.Forms.Button btCopy;
    }
}
