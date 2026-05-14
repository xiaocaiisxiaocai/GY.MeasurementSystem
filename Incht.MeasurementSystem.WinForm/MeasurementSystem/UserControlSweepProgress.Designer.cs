namespace Incht.WinForm.MeasurementSystem
{
    partial class UserControlSweepProgress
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
            this.lbText = new System.Windows.Forms.Label();
            this.pbTestinfo = new System.Windows.Forms.ProgressBar();
            this.pBottom = new System.Windows.Forms.Panel();
            this.pBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbText
            // 
            this.lbText.AutoSize = true;
            this.lbText.Font = new System.Drawing.Font("微软雅黑", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbText.ForeColor = System.Drawing.Color.White;
            this.lbText.Location = new System.Drawing.Point(14, 4);
            this.lbText.Name = "lbText";
            this.lbText.Size = new System.Drawing.Size(111, 28);
            this.lbText.TabIndex = 22;
            this.lbText.Text = "正在扫描...";
            // 
            // pbTestinfo
            // 
            this.pbTestinfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbTestinfo.Location = new System.Drawing.Point(10, 10);
            this.pbTestinfo.Name = "pbTestinfo";
            this.pbTestinfo.Size = new System.Drawing.Size(631, 34);
            this.pbTestinfo.TabIndex = 0;
            // 
            // pBottom
            // 
            this.pBottom.Controls.Add(this.pbTestinfo);
            this.pBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pBottom.Location = new System.Drawing.Point(0, 42);
            this.pBottom.Name = "pBottom";
            this.pBottom.Padding = new System.Windows.Forms.Padding(10);
            this.pBottom.Size = new System.Drawing.Size(651, 54);
            this.pBottom.TabIndex = 21;
            // 
            // UserControlSweepProgress
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.Controls.Add(this.lbText);
            this.Controls.Add(this.pBottom);
            this.Name = "UserControlSweepProgress";
            this.Size = new System.Drawing.Size(651, 96);
            this.pBottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbText;
        private System.Windows.Forms.ProgressBar pbTestinfo;
        private System.Windows.Forms.Panel pBottom;
    }
}
