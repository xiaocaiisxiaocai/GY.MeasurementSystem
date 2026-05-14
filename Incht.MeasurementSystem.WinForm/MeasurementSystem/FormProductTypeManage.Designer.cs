namespace Incht.WinForm.MeasurementSystem
{
    partial class FormProductTypeManage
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.pvProductType = new Incht.Windows.PageViwer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btDeleteType = new System.Windows.Forms.Button();
            this.btModifyType = new System.Windows.Forms.Button();
            this.btAddType = new System.Windows.Forms.Button();
            this.panelTestSystem = new System.Windows.Forms.Panel();
            this.pvTestItem = new Incht.Windows.PageViwer();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btDeleteTest = new System.Windows.Forms.Button();
            this.btModifyTest = new System.Windows.Forms.Button();
            this.btAddTest = new System.Windows.Forms.Button();
            this.pvTestGroup = new Incht.Windows.PageViwer();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btDeleteGroup = new System.Windows.Forms.Button();
            this.btModifyGroup = new System.Windows.Forms.Button();
            this.btAddGroup = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageNone = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.button7 = new System.Windows.Forms.Button();
            this.btDeleteProductClass = new System.Windows.Forms.Button();
            this.btModifyProductClass = new System.Windows.Forms.Button();
            this.btAddProductClass = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelTestSystem.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.pvProductType);
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panelTestSystem);
            this.splitContainer1.Panel2.Controls.Add(this.tabControl1);
            this.splitContainer1.Panel2.Controls.Add(this.panel2);
            this.splitContainer1.Size = new System.Drawing.Size(924, 606);
            this.splitContainer1.SplitterDistance = 279;
            this.splitContainer1.TabIndex = 0;
            // 
            // pvProductType
            // 
            this.pvProductType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pvProductType.Location = new System.Drawing.Point(0, 36);
            this.pvProductType.Margin = new System.Windows.Forms.Padding(4);
            this.pvProductType.Name = "pvProductType";
            this.pvProductType.Size = new System.Drawing.Size(275, 566);
            this.pvProductType.TabIndex = 1;
            this.pvProductType.PageSelectChanged += new System.EventHandler(this.pvProductType_PageSelectChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btDeleteType);
            this.panel1.Controls.Add(this.btModifyType);
            this.panel1.Controls.Add(this.btAddType);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(275, 36);
            this.panel1.TabIndex = 0;
            // 
            // btDeleteType
            // 
            this.btDeleteType.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDeleteType.Location = new System.Drawing.Point(183, 4);
            this.btDeleteType.Name = "btDeleteType";
            this.btDeleteType.Size = new System.Drawing.Size(88, 27);
            this.btDeleteType.TabIndex = 5;
            this.btDeleteType.Text = "删除类型";
            this.btDeleteType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDeleteType.UseVisualStyleBackColor = true;
            // 
            // btModifyType
            // 
            this.btModifyType.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btModifyType.Location = new System.Drawing.Point(95, 4);
            this.btModifyType.Name = "btModifyType";
            this.btModifyType.Size = new System.Drawing.Size(88, 27);
            this.btModifyType.TabIndex = 4;
            this.btModifyType.Text = "修改类型";
            this.btModifyType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btModifyType.UseVisualStyleBackColor = true;
            // 
            // btAddType
            // 
            this.btAddType.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btAddType.Location = new System.Drawing.Point(4, 4);
            this.btAddType.Name = "btAddType";
            this.btAddType.Size = new System.Drawing.Size(88, 27);
            this.btAddType.TabIndex = 3;
            this.btAddType.Text = "添加类型";
            this.btAddType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btAddType.UseVisualStyleBackColor = true;
            // 
            // panelTestSystem
            // 
            this.panelTestSystem.Controls.Add(this.pvTestItem);
            this.panelTestSystem.Controls.Add(this.panel4);
            this.panelTestSystem.Controls.Add(this.pvTestGroup);
            this.panelTestSystem.Controls.Add(this.panel3);
            this.panelTestSystem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTestSystem.Location = new System.Drawing.Point(0, 68);
            this.panelTestSystem.Name = "panelTestSystem";
            this.panelTestSystem.Size = new System.Drawing.Size(637, 534);
            this.panelTestSystem.TabIndex = 13;
            // 
            // pvTestItem
            // 
            this.pvTestItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pvTestItem.Location = new System.Drawing.Point(0, 254);
            this.pvTestItem.Margin = new System.Windows.Forms.Padding(4);
            this.pvTestItem.Name = "pvTestItem";
            this.pvTestItem.Size = new System.Drawing.Size(637, 280);
            this.pvTestItem.TabIndex = 12;
            // 
            // panel4
            // 
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.btDeleteTest);
            this.panel4.Controls.Add(this.btModifyTest);
            this.panel4.Controls.Add(this.btAddTest);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 217);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(637, 37);
            this.panel4.TabIndex = 11;
            // 
            // btDeleteTest
            // 
            this.btDeleteTest.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDeleteTest.Location = new System.Drawing.Point(228, 6);
            this.btDeleteTest.Name = "btDeleteTest";
            this.btDeleteTest.Size = new System.Drawing.Size(103, 23);
            this.btDeleteTest.TabIndex = 2;
            this.btDeleteTest.Text = "删除测试项";
            this.btDeleteTest.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDeleteTest.UseVisualStyleBackColor = true;
            // 
            // btModifyTest
            // 
            this.btModifyTest.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btModifyTest.Location = new System.Drawing.Point(118, 6);
            this.btModifyTest.Name = "btModifyTest";
            this.btModifyTest.Size = new System.Drawing.Size(103, 23);
            this.btModifyTest.TabIndex = 1;
            this.btModifyTest.Text = "修改测试项";
            this.btModifyTest.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btModifyTest.UseVisualStyleBackColor = true;
            // 
            // btAddTest
            // 
            this.btAddTest.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btAddTest.Location = new System.Drawing.Point(8, 6);
            this.btAddTest.Name = "btAddTest";
            this.btAddTest.Size = new System.Drawing.Size(103, 23);
            this.btAddTest.TabIndex = 0;
            this.btAddTest.Text = "添加测试项";
            this.btAddTest.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btAddTest.UseVisualStyleBackColor = true;
            // 
            // pvTestGroup
            // 
            this.pvTestGroup.Dock = System.Windows.Forms.DockStyle.Top;
            this.pvTestGroup.Location = new System.Drawing.Point(0, 39);
            this.pvTestGroup.Margin = new System.Windows.Forms.Padding(4);
            this.pvTestGroup.Name = "pvTestGroup";
            this.pvTestGroup.Size = new System.Drawing.Size(637, 178);
            this.pvTestGroup.TabIndex = 10;
            this.pvTestGroup.PageSelectChanged += new System.EventHandler(this.pvTestGroup_PageSelectChanged);
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.btDeleteGroup);
            this.panel3.Controls.Add(this.btModifyGroup);
            this.panel3.Controls.Add(this.btAddGroup);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(637, 39);
            this.panel3.TabIndex = 9;
            // 
            // btDeleteGroup
            // 
            this.btDeleteGroup.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDeleteGroup.Location = new System.Drawing.Point(236, 8);
            this.btDeleteGroup.Name = "btDeleteGroup";
            this.btDeleteGroup.Size = new System.Drawing.Size(106, 24);
            this.btDeleteGroup.TabIndex = 2;
            this.btDeleteGroup.Text = "删除测试组";
            this.btDeleteGroup.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDeleteGroup.UseVisualStyleBackColor = true;
            // 
            // btModifyGroup
            // 
            this.btModifyGroup.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btModifyGroup.Location = new System.Drawing.Point(124, 8);
            this.btModifyGroup.Name = "btModifyGroup";
            this.btModifyGroup.Size = new System.Drawing.Size(106, 24);
            this.btModifyGroup.TabIndex = 1;
            this.btModifyGroup.Text = "修改测试组";
            this.btModifyGroup.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btModifyGroup.UseVisualStyleBackColor = true;
            // 
            // btAddGroup
            // 
            this.btAddGroup.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btAddGroup.Location = new System.Drawing.Point(10, 8);
            this.btAddGroup.Name = "btAddGroup";
            this.btAddGroup.Size = new System.Drawing.Size(106, 24);
            this.btAddGroup.TabIndex = 0;
            this.btAddGroup.Text = "添加测试组";
            this.btAddGroup.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btAddGroup.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControl1.Controls.Add(this.tabPageNone);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl1.Location = new System.Drawing.Point(0, 40);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(637, 28);
            this.tabControl1.TabIndex = 12;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPageNone
            // 
            this.tabPageNone.Location = new System.Drawing.Point(4, 28);
            this.tabPageNone.Name = "tabPageNone";
            this.tabPageNone.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageNone.Size = new System.Drawing.Size(629, 0);
            this.tabPageNone.TabIndex = 0;
            this.tabPageNone.Text = "没有规格";
            this.tabPageNone.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.button7);
            this.panel2.Controls.Add(this.btDeleteProductClass);
            this.panel2.Controls.Add(this.btModifyProductClass);
            this.panel2.Controls.Add(this.btAddProductClass);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(637, 40);
            this.panel2.TabIndex = 7;
            // 
            // panel5
            // 
            this.panel5.Location = new System.Drawing.Point(12, 6);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(151, 23);
            this.panel5.TabIndex = 4;
            this.panel5.Visible = false;
            // 
            // button7
            // 
            this.button7.Enabled = false;
            this.button7.Location = new System.Drawing.Point(12, 53);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(183, 23);
            this.button7.TabIndex = 3;
            this.button7.Text = "修改测试站的测试项目";
            this.button7.UseVisualStyleBackColor = true;
            // 
            // btDeleteProductClass
            // 
            this.btDeleteProductClass.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btDeleteProductClass.Location = new System.Drawing.Point(545, 4);
            this.btDeleteProductClass.Name = "btDeleteProductClass";
            this.btDeleteProductClass.Size = new System.Drawing.Size(85, 28);
            this.btDeleteProductClass.TabIndex = 2;
            this.btDeleteProductClass.Text = "删除规格";
            this.btDeleteProductClass.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btDeleteProductClass.UseVisualStyleBackColor = true;
            this.btDeleteProductClass.Click += new System.EventHandler(this.btDeleteProductClass_Click);
            // 
            // btModifyProductClass
            // 
            this.btModifyProductClass.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btModifyProductClass.Location = new System.Drawing.Point(450, 4);
            this.btModifyProductClass.Name = "btModifyProductClass";
            this.btModifyProductClass.Size = new System.Drawing.Size(85, 28);
            this.btModifyProductClass.TabIndex = 1;
            this.btModifyProductClass.Text = "修改规格";
            this.btModifyProductClass.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btModifyProductClass.UseVisualStyleBackColor = true;
            this.btModifyProductClass.Click += new System.EventHandler(this.btModifyProductClass_Click);
            // 
            // btAddProductClass
            // 
            this.btAddProductClass.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btAddProductClass.Location = new System.Drawing.Point(360, 4);
            this.btAddProductClass.Name = "btAddProductClass";
            this.btAddProductClass.Size = new System.Drawing.Size(85, 28);
            this.btAddProductClass.TabIndex = 0;
            this.btAddProductClass.Text = "添加规格";
            this.btAddProductClass.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btAddProductClass.UseVisualStyleBackColor = true;
            this.btAddProductClass.Click += new System.EventHandler(this.btAddProductClass_Click);
            // 
            // FormProductTypeManage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(924, 606);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormProductTypeManage";
            this.Text = "系统模型设置";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panelTestSystem.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel1;
        private Windows.PageViwer pvProductType;
        private System.Windows.Forms.Button btDeleteType;
        private System.Windows.Forms.Button btModifyType;
        private System.Windows.Forms.Button btAddType;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button btDeleteProductClass;
        private System.Windows.Forms.Button btModifyProductClass;
        private System.Windows.Forms.Button btAddProductClass;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btDeleteGroup;
        private System.Windows.Forms.Button btModifyGroup;
        private System.Windows.Forms.Button btAddGroup;
        private Windows.PageViwer pvTestGroup;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageNone;
        private System.Windows.Forms.Panel panelTestSystem;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btDeleteTest;
        private System.Windows.Forms.Button btModifyTest;
        private System.Windows.Forms.Button btAddTest;
        private Windows.PageViwer pvTestItem;
        private System.Windows.Forms.Panel panel5;
    }
}