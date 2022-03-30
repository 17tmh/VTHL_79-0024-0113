
namespace ProfiConfig.View
{
    partial class ModuleReportView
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
            this._moduleReportTextBox = new System.Windows.Forms.TextBox();
            this._continueButton = new System.Windows.Forms.Button();
            this._cancelButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(551, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "You are about to configure the module with the following values:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _moduleReportTextBox
            // 
            this._moduleReportTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._moduleReportTextBox.BackColor = System.Drawing.SystemColors.Window;
            this._moduleReportTextBox.Location = new System.Drawing.Point(12, 54);
            this._moduleReportTextBox.Multiline = true;
            this._moduleReportTextBox.Name = "_moduleReportTextBox";
            this._moduleReportTextBox.ReadOnly = true;
            this._moduleReportTextBox.Size = new System.Drawing.Size(551, 241);
            this._moduleReportTextBox.TabIndex = 1;
            this._moduleReportTextBox.TabStop = false;
            // 
            // _continueButton
            // 
            this._continueButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._continueButton.Location = new System.Drawing.Point(468, 301);
            this._continueButton.Name = "_continueButton";
            this._continueButton.Size = new System.Drawing.Size(95, 23);
            this._continueButton.TabIndex = 2;
            this._continueButton.Text = "Continue";
            this._continueButton.UseVisualStyleBackColor = true;
            this._continueButton.Click += new System.EventHandler(this._continueButton_Click);
            // 
            // _cancelButton
            // 
            this._cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._cancelButton.Location = new System.Drawing.Point(12, 301);
            this._cancelButton.Name = "_cancelButton";
            this._cancelButton.Size = new System.Drawing.Size(95, 23);
            this._cancelButton.TabIndex = 3;
            this._cancelButton.Text = "Cancel";
            this._cancelButton.UseVisualStyleBackColor = true;
            this._cancelButton.Click += new System.EventHandler(this._cancelButton_Click);
            // 
            // ModuleReportView
            // 
            this.AcceptButton = this._continueButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(575, 336);
            this.ControlBox = false;
            this.Controls.Add(this._cancelButton);
            this.Controls.Add(this._continueButton);
            this.Controls.Add(this._moduleReportTextBox);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "ModuleReportView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "VTHL ProfiConfig ModuleReport";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox _moduleReportTextBox;
        private System.Windows.Forms.Button _continueButton;
        private System.Windows.Forms.Button _cancelButton;
    }
}