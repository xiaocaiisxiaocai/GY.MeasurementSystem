namespace Incht.WinForm.MeasurementSystem
{
    partial class UserControlWorkTestTip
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
            this.userControlSweepProgress1 = new Incht.WinForm.MeasurementSystem.UserControlSweepProgress();
            this.messageLabel1 = new Incht.WinForm.MeasurementSystem.MessageLabel();
            this.SuspendLayout();
            // 
            // userControlSweepProgress1
            // 
            this.userControlSweepProgress1.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.userControlSweepProgress1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.userControlSweepProgress1.Location = new System.Drawing.Point(0, 0);
            this.userControlSweepProgress1.Margin = new System.Windows.Forms.Padding(48, 24, 48, 24);
            this.userControlSweepProgress1.Name = "userControlSweepProgress1";
            this.userControlSweepProgress1.Size = new System.Drawing.Size(1314, 102);
            this.userControlSweepProgress1.TabIndex = 1;
            this.userControlSweepProgress1.Visible = false;
            // 
            // messageLabel1
            // 
            this.messageLabel1.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.messageLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.messageLabel1.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.messageLabel1.ForeColor = System.Drawing.Color.White;
            this.messageLabel1.Location = new System.Drawing.Point(0, 0);
            this.messageLabel1.Margin = new System.Windows.Forms.Padding(64, 0, 64, 0);
            this.messageLabel1.MinimumSize = new System.Drawing.Size(0, 50);
            this.messageLabel1.Name = "messageLabel1";
            this.messageLabel1.Size = new System.Drawing.Size(1314, 102);
            this.messageLabel1.TabIndex = 0;
            this.messageLabel1.Text = "请先获取归零值";
            this.messageLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UserControlWorkTestTip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.messageLabel1);
            this.Controls.Add(this.userControlSweepProgress1);
            this.Margin = new System.Windows.Forms.Padding(48, 24, 48, 24);
            this.Name = "UserControlWorkTestTip";
            this.Size = new System.Drawing.Size(1314, 102);
            this.ResumeLayout(false);

        }

        #endregion

        private MessageLabel messageLabel1;
        private UserControlSweepProgress userControlSweepProgress1;
    }
}
