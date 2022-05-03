
namespace ProfiConfig.WinForms.View
{
    partial class ModeView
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
            this.label1 = new System.Windows.Forms.Label();
            this._eraseFlashButton = new System.Windows.Forms.Button();
            this._fullInitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "What would you like to do?";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _eraseFlashButton
            // 
            this._eraseFlashButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._eraseFlashButton.Location = new System.Drawing.Point(12, 63);
            this._eraseFlashButton.Name = "_eraseFlashButton";
            this._eraseFlashButton.Size = new System.Drawing.Size(75, 23);
            this._eraseFlashButton.TabIndex = 2;
            this._eraseFlashButton.Text = "Erase Flash";
            this._eraseFlashButton.UseVisualStyleBackColor = true;
            // 
            // _fullInitButton
            // 
            this._fullInitButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._fullInitButton.Location = new System.Drawing.Point(145, 63);
            this._fullInitButton.Name = "_fullInitButton";
            this._fullInitButton.Size = new System.Drawing.Size(75, 23);
            this._fullInitButton.TabIndex = 1;
            this._fullInitButton.Text = "Full Init";
            this._fullInitButton.UseVisualStyleBackColor = true;
            // 
            // ModeView
            // 
            this.AcceptButton = this._fullInitButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(232, 98);
            this.ControlBox = false;
            this.Controls.Add(this._fullInitButton);
            this.Controls.Add(this._eraseFlashButton);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "ModeView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "VTHL ProfiConfig Mode Selection";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button _eraseFlashButton;
        private System.Windows.Forms.Button _fullInitButton;
    }
}