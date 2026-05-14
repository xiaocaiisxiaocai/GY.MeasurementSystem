using Incht.Windows;

namespace Incht.WinForm.PointTestSystem
{
    partial class FormQueryByYield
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
            this.pageViwer1 = new Incht.Windows.PageViwer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbGroupType = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbWorkOrderID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbProductID = new System.Windows.Forms.ComboBox();
            this.cbProductTypeID = new System.Windows.Forms.ComboBox();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.tbOperator = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbStationID = new System.Windows.Forms.ComboBox();
            this.button4 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageViwer1
            // 
            this.pageViwer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageViwer1.Location = new System.Drawing.Point(0, 173);
            this.pageViwer1.Margin = new System.Windows.Forms.Padding(4);
            this.pageViwer1.Name = "pageViwer1";
            this.pageViwer1.Size = new System.Drawing.Size(996, 495);
            this.pageViwer1.TabIndex = 9;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbGroupType);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.tbWorkOrderID);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbProductID);
            this.panel1.Controls.Add(this.cbProductTypeID);
            this.panel1.Controls.Add(this.dateTimePicker2);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.checkBox2);
            this.panel1.Controls.Add(this.checkBox1);
            this.panel1.Controls.Add(this.tbOperator);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.cbStationID);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(996, 173);
            this.panel1.TabIndex = 8;
            // 
            // cbGroupType
            // 
            this.cbGroupType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbGroupType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbGroupType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGroupType.FormattingEnabled = true;
            this.cbGroupType.Location = new System.Drawing.Point(278, 126);
            this.cbGroupType.Margin = new System.Windows.Forms.Padding(4);
            this.cbGroupType.Name = "cbGroupType";
            this.cbGroupType.Size = new System.Drawing.Size(238, 20);
            this.cbGroupType.TabIndex = 90;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(276, 110);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 89;
            this.label6.Text = "归类方式";
            // 
            // tbWorkOrderID
            // 
            this.tbWorkOrderID.Location = new System.Drawing.Point(276, 27);
            this.tbWorkOrderID.Margin = new System.Windows.Forms.Padding(4);
            this.tbWorkOrderID.MaxLength = 50;
            this.tbWorkOrderID.Name = "tbWorkOrderID";
            this.tbWorkOrderID.Size = new System.Drawing.Size(239, 21);
            this.tbWorkOrderID.TabIndex = 87;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(273, 8);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 88;
            this.label5.Text = "工单号：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 60);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 12);
            this.label4.TabIndex = 86;
            this.label4.Text = "产品名称：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 110);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 85;
            this.label3.Text = "测试工站：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 12);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 84;
            this.label2.Text = "产品类型：";
            // 
            // cbProductID
            // 
            this.cbProductID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbProductID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbProductID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProductID.FormattingEnabled = true;
            this.cbProductID.Location = new System.Drawing.Point(17, 76);
            this.cbProductID.Margin = new System.Windows.Forms.Padding(4);
            this.cbProductID.Name = "cbProductID";
            this.cbProductID.Size = new System.Drawing.Size(197, 20);
            this.cbProductID.TabIndex = 83;
            // 
            // cbProductTypeID
            // 
            this.cbProductTypeID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbProductTypeID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbProductTypeID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProductTypeID.FormattingEnabled = true;
            this.cbProductTypeID.Location = new System.Drawing.Point(17, 30);
            this.cbProductTypeID.Margin = new System.Windows.Forms.Padding(4);
            this.cbProductTypeID.Name = "cbProductTypeID";
            this.cbProductTypeID.Size = new System.Drawing.Size(197, 20);
            this.cbProductTypeID.TabIndex = 82;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(581, 84);
            this.dateTimePicker2.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(205, 21);
            this.dateTimePicker2.TabIndex = 81;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(581, 36);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(205, 21);
            this.dateTimePicker1.TabIndex = 80;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(581, 63);
            this.checkBox2.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(72, 16);
            this.checkBox2.TabIndex = 79;
            this.checkBox2.Text = "结束日期";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(581, 13);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(4);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(72, 16);
            this.checkBox1.TabIndex = 78;
            this.checkBox1.Text = "开始日期";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // tbOperator
            // 
            this.tbOperator.Location = new System.Drawing.Point(277, 74);
            this.tbOperator.Margin = new System.Windows.Forms.Padding(4);
            this.tbOperator.MaxLength = 50;
            this.tbOperator.Name = "tbOperator";
            this.tbOperator.Size = new System.Drawing.Size(239, 21);
            this.tbOperator.TabIndex = 76;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(274, 57);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 12);
            this.label7.TabIndex = 77;
            this.label7.Text = "作业员：";
            // 
            // cbStationID
            // 
            this.cbStationID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbStationID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbStationID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStationID.FormattingEnabled = true;
            this.cbStationID.Location = new System.Drawing.Point(17, 126);
            this.cbStationID.Margin = new System.Windows.Forms.Padding(4);
            this.cbStationID.Name = "cbStationID";
            this.cbStationID.Size = new System.Drawing.Size(197, 20);
            this.cbStationID.TabIndex = 75;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(659, 118);
            this.button4.Margin = new System.Windows.Forms.Padding(4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(131, 35);
            this.button4.TabIndex = 74;
            this.button4.Text = "统计";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // FormQueryByYield
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(996, 668);
            this.Controls.Add(this.pageViwer1);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormQueryByYield";
            this.Text = "按良率统计";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private PageViwer pageViwer1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cbGroupType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbWorkOrderID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbProductID;
        private System.Windows.Forms.ComboBox cbProductTypeID;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox tbOperator;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbStationID;
        private System.Windows.Forms.Button button4;
    }
}