
namespace ProfiConfig.WinForms.View
{
    partial class InfoView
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
            this._tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this._pictureBox1 = new System.Windows.Forms.PictureBox();
            this._copyButton = new System.Windows.Forms.Button();
            this._closeButton = new System.Windows.Forms.Button();
            this._infoTextBox = new System.Windows.Forms.TextBox();
            this._tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // _tableLayoutPanel1
            // 
            this._tableLayoutPanel1.ColumnCount = 1;
            this._tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tableLayoutPanel1.Controls.Add(this._pictureBox1, 0, 0);
            this._tableLayoutPanel1.Controls.Add(this._copyButton, 0, 2);
            this._tableLayoutPanel1.Controls.Add(this._closeButton, 0, 3);
            this._tableLayoutPanel1.Controls.Add(this._infoTextBox, 0, 1);
            this._tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tableLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this._tableLayoutPanel1.Name = "_tableLayoutPanel1";
            this._tableLayoutPanel1.RowCount = 4;
            this._tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this._tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._tableLayoutPanel1.Size = new System.Drawing.Size(314, 499);
            this._tableLayoutPanel1.TabIndex = 0;
            // 
            // _pictureBox1
            // 
            this._pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pictureBox1.Image = global::ProfiConfig.WinForms.Properties.Resources.voith_logo;
            this._pictureBox1.Location = new System.Drawing.Point(3, 3);
            this._pictureBox1.Name = "_pictureBox1";
            this._pictureBox1.Size = new System.Drawing.Size(308, 54);
            this._pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._pictureBox1.TabIndex = 0;
            this._pictureBox1.TabStop = false;
            // 
            // _copyButton
            // 
            this._copyButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this._copyButton.Location = new System.Drawing.Point(3, 442);
            this._copyButton.Name = "_copyButton";
            this._copyButton.Size = new System.Drawing.Size(308, 24);
            this._copyButton.TabIndex = 2;
            this._copyButton.Text = "Copy to Clipboard";
            this._copyButton.UseVisualStyleBackColor = true;
            // 
            // _closeButton
            // 
            this._closeButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this._closeButton.Location = new System.Drawing.Point(3, 472);
            this._closeButton.Name = "_closeButton";
            this._closeButton.Size = new System.Drawing.Size(308, 24);
            this._closeButton.TabIndex = 1;
            this._closeButton.Text = "Close";
            this._closeButton.UseVisualStyleBackColor = true;
            // 
            // _infoTextBox
            // 
            this._infoTextBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this._infoTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._infoTextBox.Location = new System.Drawing.Point(16, 68);
            this._infoTextBox.Multiline = true;
            this._infoTextBox.Name = "_infoTextBox";
            this._infoTextBox.ReadOnly = true;
            this._infoTextBox.Size = new System.Drawing.Size(281, 363);
            this._infoTextBox.TabIndex = 9;
            this._infoTextBox.TabStop = false;
            this._infoTextBox.Text = "{{info text}}";
            // 
            // InfoView
            // 
            this.AcceptButton = this._closeButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 519);
            this.ControlBox = false;
            this.Controls.Add(this._tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "InfoView";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "VTHL ProfiConfig Info";
            this._tableLayoutPanel1.ResumeLayout(false);
            this._tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tableLayoutPanel1;
        private System.Windows.Forms.PictureBox _pictureBox1;
        private System.Windows.Forms.Button _copyButton;
        private Button _closeButton;
        private TextBox _infoTextBox;
    }
}