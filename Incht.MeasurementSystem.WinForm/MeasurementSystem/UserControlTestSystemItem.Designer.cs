namespace Incht.WinForm.MeasurementSystem
{
    partial class UserControlTestSystemItem
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.gbPanel = new System.Windows.Forms.GroupBox();
            this.cbNoCheck = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbSpec = new System.Windows.Forms.ComboBox();
            this.tbSetting = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbPanel
            // 
            this.gbPanel.AutoSize = true;
            this.gbPanel.Controls.Add(this.cbNoCheck);
            this.gbPanel.Controls.Add(this.label2);
            this.gbPanel.Controls.Add(this.cbSpec);
            this.gbPanel.Controls.Add(this.tbSetting);
            this.gbPanel.Controls.Add(this.label1);
            this.gbPanel.Location = new System.Drawing.Point(0, 0);
            this.gbPanel.Name = "gbPanel";
            this.gbPanel.Size = new System.Drawing.Size(358, 101);
            this.gbPanel.TabIndex = 1;
            this.gbPanel.TabStop = false;
            this.gbPanel.Text = "项目名称";
            // 
            // cbNoCheck
            // 
            this.cbNoCheck.AutoSize = true;
            this.cbNoCheck.Location = new System.Drawing.Point(16, 66);
            this.cbNoCheck.Margin = new System.Windows.Forms.Padding(2);
            this.cbNoCheck.Name = "cbNoCheck";
            this.cbNoCheck.Size = new System.Drawing.Size(144, 16);
            this.cbNoCheck.TabIndex = 10;
            this.cbNoCheck.Text = "进行测试但不判断规格";
            this.cbNoCheck.UseVisualStyleBackColor = true;
            this.cbNoCheck.CheckedChanged += new System.EventHandler(this.cbNoCheck_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(230, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 9;
            this.label2.Text = "符号";
            // 
            // cbSpec
            // 
            this.cbSpec.FormattingEnabled = true;
            this.cbSpec.Location = new System.Drawing.Point(232, 40);
            this.cbSpec.Name = "cbSpec";
            this.cbSpec.Size = new System.Drawing.Size(76, 20);
            this.cbSpec.TabIndex = 8;
            // 
            // tbSetting
            // 
            this.tbSetting.Location = new System.Drawing.Point(16, 40);
            this.tbSetting.Name = "tbSetting";
            this.tbSetting.Size = new System.Drawing.Size(203, 21);
            this.tbSetting.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 7;
            this.label1.Text = "项目设置";
            // 
            // UserControlTestSystemItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.gbPanel);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "UserControlTestSystemItem";
            this.Size = new System.Drawing.Size(361, 104);
            this.gbPanel.ResumeLayout(false);
            this.gbPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbPanel;
        private System.Windows.Forms.CheckBox cbNoCheck;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbSpec;
        private System.Windows.Forms.TextBox tbSetting;
        private System.Windows.Forms.Label label1;
    }
}
