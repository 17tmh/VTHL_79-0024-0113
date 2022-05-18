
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
            this._toolsView = new ProfiConfig.WinForms.View.ToolsView();
            this._statusLoggerView = new ProfiConfig.WinForms.View.LoggerView();
            this._tps1UartLoggerView = new ProfiConfig.WinForms.View.LoggerView();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this._toolsView, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this._statusLoggerView, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this._tps1UartLoggerView, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.98964F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 86.01036F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(984, 579);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // _toolsView
            // 
            this.tableLayoutPanel1.SetColumnSpan(this._toolsView, 2);
            this._toolsView.Dock = System.Windows.Forms.DockStyle.Fill;
            this._toolsView.Location = new System.Drawing.Point(3, 3);
            this._toolsView.Name = "_toolsView";
            this._toolsView.Padding = new System.Windows.Forms.Padding(10);
            this._toolsView.Size = new System.Drawing.Size(978, 75);
            this._toolsView.TabIndex = 0;
            // 
            // _statusLoggerView
            // 
            this._statusLoggerView.Dock = System.Windows.Forms.DockStyle.Fill;
            this._statusLoggerView.Location = new System.Drawing.Point(3, 84);
            this._statusLoggerView.Name = "_statusLoggerView";
            this._statusLoggerView.Size = new System.Drawing.Size(486, 492);
            this._statusLoggerView.TabIndex = 1;
            // 
            // _tps1UartLoggerView
            // 
            this._tps1UartLoggerView.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tps1UartLoggerView.Location = new System.Drawing.Point(495, 84);
            this._tps1UartLoggerView.Name = "_tps1UartLoggerView";
            this._tps1UartLoggerView.Size = new System.Drawing.Size(486, 492);
            this._tps1UartLoggerView.TabIndex = 2;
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
        private ToolsView _toolsView;
        private LoggerView _statusLoggerView;
        private LoggerView _tps1UartLoggerView;
    }
}