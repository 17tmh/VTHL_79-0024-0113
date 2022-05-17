
namespace ProfiConfig.WinForms.View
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.ToolsView = new ProfiConfig.WinForms.View.ToolsView();
            this.StatusAndTps1View1 = new ProfiConfig.WinForms.View.StatusAndTps1View();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.ToolsView, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.StatusAndTps1View1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.98964F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 86.01036F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(984, 579);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // ToolsView
            // 
            this.ToolsView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ToolsView.Location = new System.Drawing.Point(3, 3);
            this.ToolsView.Name = "ToolsView";
            this.ToolsView.Padding = new System.Windows.Forms.Padding(10);
            this.ToolsView.Size = new System.Drawing.Size(978, 75);
            this.ToolsView.TabIndex = 0;
            // 
            // StatusAndTps1View1
            // 
            this.StatusAndTps1View1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StatusAndTps1View1.Location = new System.Drawing.Point(3, 84);
            this.StatusAndTps1View1.Name = "StatusAndTps1View1";
            this.StatusAndTps1View1.Padding = new System.Windows.Forms.Padding(10, 0, 10, 10);
            this.StatusAndTps1View1.Size = new System.Drawing.Size(978, 492);
            this.StatusAndTps1View1.TabIndex = 1;
            // 
            // MainView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 579);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VTHL ProfiConfig";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        public ToolsView ToolsView;
        public StatusAndTps1View StatusAndTps1View1;
    }
}