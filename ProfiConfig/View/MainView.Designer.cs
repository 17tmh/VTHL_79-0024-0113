
namespace ProfiConfig.View
{
    partial class MainView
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
            this.toolsView1 = new ProfiConfig.View.ToolsView();
            this.statusAndTps1View1 = new ProfiConfig.View.StatusAndTps1View();
            this.SuspendLayout();
            // 
            // toolsView1
            // 
            this.toolsView1.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolsView1.Location = new System.Drawing.Point(0, 0);
            this.toolsView1.Name = "toolsView1";
            this.toolsView1.Padding = new System.Windows.Forms.Padding(10);
            this.toolsView1.Size = new System.Drawing.Size(984, 72);
            this.toolsView1.TabIndex = 0;
            // 
            // statusAndTps1View1
            // 
            this.statusAndTps1View1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusAndTps1View1.Location = new System.Drawing.Point(0, 69);
            this.statusAndTps1View1.Name = "statusAndTps1View1";
            this.statusAndTps1View1.Padding = new System.Windows.Forms.Padding(10, 0, 10, 10);
            this.statusAndTps1View1.Size = new System.Drawing.Size(984, 510);
            this.statusAndTps1View1.TabIndex = 1;
            // 
            // MainView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 579);
            this.Controls.Add(this.statusAndTps1View1);
            this.Controls.Add(this.toolsView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VTHL ProfiConfig";
            this.ResumeLayout(false);

        }

        #endregion

        private ToolsView toolsView1;
        private StatusAndTps1View statusAndTps1View1;
    }
}