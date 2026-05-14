namespace Incht.WinForm.PointTestSystem
{
    partial class FormQueryDetail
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
            this.dgvTestItems = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgvTestInfo = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvReferencecs = new System.Windows.Forms.DataGridView();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.dgvPointSource = new System.Windows.Forms.DataGridView();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.dgvPDLSource = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvRLSource = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btExport1 = new System.Windows.Forms.Button();
            this.btExport2 = new System.Windows.Forms.Button();
            this.btExport3 = new System.Windows.Forms.Button();
            this.btExport4 = new System.Windows.Forms.Button();
            this.btExport5 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestItems)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestInfo)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReferencecs)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPointSource)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPDLSource)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRLSource)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTestItems
            // 
            this.dgvTestItems.AllowUserToAddRows = false;
            this.dgvTestItems.AllowUserToDeleteRows = false;
            this.dgvTestItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTestItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTestItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTestItems.Location = new System.Drawing.Point(0, 0);
            this.dgvTestItems.Margin = new System.Windows.Forms.Padding(5);
            this.dgvTestItems.Name = "dgvTestItems";
            this.dgvTestItems.ReadOnly = true;
            this.dgvTestItems.RowTemplate.Height = 23;
            this.dgvTestItems.Size = new System.Drawing.Size(709, 599);
            this.dgvTestItems.TabIndex = 4;
            this.dgvTestItems.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgvTestItems_RowPrePaint);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1085, 636);
            this.tabControl1.TabIndex = 5;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.splitContainer1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage1.Size = new System.Drawing.Size(1077, 607);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "测试结果";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(4, 4);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgvTestInfo);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dgvTestItems);
            this.splitContainer1.Size = new System.Drawing.Size(1069, 599);
            this.splitContainer1.SplitterDistance = 355;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 6;
            // 
            // dgvTestInfo
            // 
            this.dgvTestInfo.AllowUserToAddRows = false;
            this.dgvTestInfo.AllowUserToDeleteRows = false;
            this.dgvTestInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTestInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTestInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTestInfo.Location = new System.Drawing.Point(0, 0);
            this.dgvTestInfo.Margin = new System.Windows.Forms.Padding(5);
            this.dgvTestInfo.Name = "dgvTestInfo";
            this.dgvTestInfo.ReadOnly = true;
            this.dgvTestInfo.RowTemplate.Height = 23;
            this.dgvTestInfo.Size = new System.Drawing.Size(355, 599);
            this.dgvTestInfo.TabIndex = 5;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvReferencecs);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage2.Size = new System.Drawing.Size(1077, 607);
            this.tabPage2.TabIndex = 5;
            this.tabPage2.Text = "归零数据";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvReferencecs
            // 
            this.dgvReferencecs.AllowUserToAddRows = false;
            this.dgvReferencecs.AllowUserToDeleteRows = false;
            this.dgvReferencecs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReferencecs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReferencecs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReferencecs.Location = new System.Drawing.Point(4, 4);
            this.dgvReferencecs.Margin = new System.Windows.Forms.Padding(5);
            this.dgvReferencecs.Name = "dgvReferencecs";
            this.dgvReferencecs.ReadOnly = true;
            this.dgvReferencecs.RowTemplate.Height = 23;
            this.dgvReferencecs.Size = new System.Drawing.Size(1069, 599);
            this.dgvReferencecs.TabIndex = 6;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dgvPointSource);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage4.Size = new System.Drawing.Size(1077, 607);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "IL测试原数据";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgvPointSource
            // 
            this.dgvPointSource.AllowUserToAddRows = false;
            this.dgvPointSource.AllowUserToDeleteRows = false;
            this.dgvPointSource.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPointSource.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPointSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPointSource.Location = new System.Drawing.Point(4, 4);
            this.dgvPointSource.Margin = new System.Windows.Forms.Padding(5);
            this.dgvPointSource.Name = "dgvPointSource";
            this.dgvPointSource.ReadOnly = true;
            this.dgvPointSource.RowTemplate.Height = 23;
            this.dgvPointSource.Size = new System.Drawing.Size(1069, 599);
            this.dgvPointSource.TabIndex = 5;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.dgvPDLSource);
            this.tabPage5.Location = new System.Drawing.Point(4, 25);
            this.tabPage5.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage5.Size = new System.Drawing.Size(1077, 607);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "PDL测试原数据";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // dgvPDLSource
            // 
            this.dgvPDLSource.AllowUserToAddRows = false;
            this.dgvPDLSource.AllowUserToDeleteRows = false;
            this.dgvPDLSource.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPDLSource.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPDLSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPDLSource.Location = new System.Drawing.Point(4, 4);
            this.dgvPDLSource.Margin = new System.Windows.Forms.Padding(5);
            this.dgvPDLSource.Name = "dgvPDLSource";
            this.dgvPDLSource.ReadOnly = true;
            this.dgvPDLSource.RowTemplate.Height = 23;
            this.dgvPDLSource.Size = new System.Drawing.Size(1069, 599);
            this.dgvPDLSource.TabIndex = 5;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dgvRLSource);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage3.Size = new System.Drawing.Size(1077, 607);
            this.tabPage3.TabIndex = 6;
            this.tabPage3.Text = "RL测试源数据";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvRLSource
            // 
            this.dgvRLSource.AllowUserToAddRows = false;
            this.dgvRLSource.AllowUserToDeleteRows = false;
            this.dgvRLSource.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRLSource.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRLSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRLSource.Location = new System.Drawing.Point(4, 4);
            this.dgvRLSource.Margin = new System.Windows.Forms.Padding(5);
            this.dgvRLSource.Name = "dgvRLSource";
            this.dgvRLSource.ReadOnly = true;
            this.dgvRLSource.RowTemplate.Height = 23;
            this.dgvRLSource.Size = new System.Drawing.Size(1069, 599);
            this.dgvRLSource.TabIndex = 6;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btExport1);
            this.panel1.Controls.Add(this.btExport2);
            this.panel1.Controls.Add(this.btExport3);
            this.panel1.Controls.Add(this.btExport4);
            this.panel1.Controls.Add(this.btExport5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 636);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(6);
            this.panel1.Size = new System.Drawing.Size(1085, 49);
            this.panel1.TabIndex = 6;
            // 
            // btExport1
            // 
            this.btExport1.Dock = System.Windows.Forms.DockStyle.Right;
            this.btExport1.Location = new System.Drawing.Point(189, 6);
            this.btExport1.Margin = new System.Windows.Forms.Padding(25);
            this.btExport1.Name = "btExport1";
            this.btExport1.Size = new System.Drawing.Size(178, 37);
            this.btExport1.TabIndex = 0;
            this.btExport1.Text = "导出测试结果";
            this.btExport1.UseVisualStyleBackColor = true;
            this.btExport1.Click += new System.EventHandler(this.btExport1_Click);
            // 
            // btExport2
            // 
            this.btExport2.Dock = System.Windows.Forms.DockStyle.Right;
            this.btExport2.Location = new System.Drawing.Point(367, 6);
            this.btExport2.Margin = new System.Windows.Forms.Padding(25);
            this.btExport2.Name = "btExport2";
            this.btExport2.Size = new System.Drawing.Size(178, 37);
            this.btExport2.TabIndex = 4;
            this.btExport2.Text = "导出归零原始数据";
            this.btExport2.UseVisualStyleBackColor = true;
            this.btExport2.Click += new System.EventHandler(this.btExport2_Click);
            // 
            // btExport3
            // 
            this.btExport3.Dock = System.Windows.Forms.DockStyle.Right;
            this.btExport3.Location = new System.Drawing.Point(545, 6);
            this.btExport3.Margin = new System.Windows.Forms.Padding(25);
            this.btExport3.Name = "btExport3";
            this.btExport3.Size = new System.Drawing.Size(178, 37);
            this.btExport3.TabIndex = 1;
            this.btExport3.Text = "导出IL原始数据";
            this.btExport3.UseVisualStyleBackColor = true;
            this.btExport3.Click += new System.EventHandler(this.btExport3_Click);
            // 
            // btExport4
            // 
            this.btExport4.Dock = System.Windows.Forms.DockStyle.Right;
            this.btExport4.Location = new System.Drawing.Point(723, 6);
            this.btExport4.Margin = new System.Windows.Forms.Padding(25);
            this.btExport4.Name = "btExport4";
            this.btExport4.Size = new System.Drawing.Size(178, 37);
            this.btExport4.TabIndex = 2;
            this.btExport4.Text = "导出PDL原始数据";
            this.btExport4.UseVisualStyleBackColor = true;
            this.btExport4.Click += new System.EventHandler(this.btExport4_Click);
            // 
            // btExport5
            // 
            this.btExport5.Dock = System.Windows.Forms.DockStyle.Right;
            this.btExport5.Location = new System.Drawing.Point(901, 6);
            this.btExport5.Margin = new System.Windows.Forms.Padding(25);
            this.btExport5.Name = "btExport5";
            this.btExport5.Size = new System.Drawing.Size(178, 37);
            this.btExport5.TabIndex = 3;
            this.btExport5.Text = "导出RL原始数据";
            this.btExport5.UseVisualStyleBackColor = true;
            this.btExport5.Click += new System.EventHandler(this.btExport5_Click);
            // 
            // FormQueryDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1085, 685);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormQueryDetail";
            this.Text = "查询明细";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestItems)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTestInfo)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReferencecs)).EndInit();
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPointSource)).EndInit();
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPDLSource)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRLSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTestItems;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.DataGridView dgvPointSource;
        private System.Windows.Forms.DataGridView dgvPDLSource;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btExport1;
        private System.Windows.Forms.Button btExport3;
        private System.Windows.Forms.Button btExport4;
        private System.Windows.Forms.DataGridView dgvTestInfo;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dgvReferencecs;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvRLSource;
        private System.Windows.Forms.Button btExport2;
        private System.Windows.Forms.Button btExport5;
    }
}