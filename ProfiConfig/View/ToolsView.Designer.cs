
namespace ProfiConfig.View
{
    partial class ToolsView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._serialPortComboBox = new System.Windows.Forms.ComboBox();
            this._eraseFlashButton = new System.Windows.Forms.Button();
            this._fullInitButton = new System.Windows.Forms.Button();
            this._closeSerialButton = new System.Windows.Forms.Button();
            this._forceStartButton = new System.Windows.Forms.Button();
            this._infoButton = new System.Windows.Forms.Button();
            this._test01Button = new System.Windows.Forms.Button();
            this._test02Button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // _serialPortComboBox
            // 
            this._serialPortComboBox.FormattingEnabled = true;
            this._serialPortComboBox.Location = new System.Drawing.Point(13, 13);
            this._serialPortComboBox.Name = "_serialPortComboBox";
            this._serialPortComboBox.Size = new System.Drawing.Size(246, 23);
            this._serialPortComboBox.TabIndex = 0;
            this._serialPortComboBox.TabStop = false;
            this._serialPortComboBox.Text = "Select serial port";
            // 
            // _eraseFlashButton
            // 
            this._eraseFlashButton.Location = new System.Drawing.Point(13, 42);
            this._eraseFlashButton.Name = "_eraseFlashButton";
            this._eraseFlashButton.Size = new System.Drawing.Size(120, 23);
            this._eraseFlashButton.TabIndex = 1;
            this._eraseFlashButton.TabStop = false;
            this._eraseFlashButton.Text = "Erase Flash";
            this._eraseFlashButton.UseVisualStyleBackColor = true;
            // 
            // _fullInitButton
            // 
            this._fullInitButton.Location = new System.Drawing.Point(139, 42);
            this._fullInitButton.Name = "_fullInitButton";
            this._fullInitButton.Size = new System.Drawing.Size(120, 23);
            this._fullInitButton.TabIndex = 2;
            this._fullInitButton.TabStop = false;
            this._fullInitButton.Text = "Full Init";
            this._fullInitButton.UseVisualStyleBackColor = true;
            // 
            // _closeSerialButton
            // 
            this._closeSerialButton.Location = new System.Drawing.Point(265, 13);
            this._closeSerialButton.Name = "_closeSerialButton";
            this._closeSerialButton.Size = new System.Drawing.Size(120, 23);
            this._closeSerialButton.TabIndex = 3;
            this._closeSerialButton.TabStop = false;
            this._closeSerialButton.Text = "Close serial port";
            this._closeSerialButton.UseVisualStyleBackColor = true;
            // 
            // _forceStartButton
            // 
            this._forceStartButton.Location = new System.Drawing.Point(265, 42);
            this._forceStartButton.Name = "_forceStartButton";
            this._forceStartButton.Size = new System.Drawing.Size(120, 23);
            this._forceStartButton.TabIndex = 4;
            this._forceStartButton.TabStop = false;
            this._forceStartButton.Text = "Force Start";
            this._forceStartButton.UseVisualStyleBackColor = true;
            // 
            // _infoButton
            // 
            this._infoButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._infoButton.Location = new System.Drawing.Point(610, 13);
            this._infoButton.Name = "_infoButton";
            this._infoButton.Size = new System.Drawing.Size(120, 23);
            this._infoButton.TabIndex = 5;
            this._infoButton.TabStop = false;
            this._infoButton.Text = "Info";
            this._infoButton.UseVisualStyleBackColor = true;
            // 
            // _test01Button
            // 
            this._test01Button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._test01Button.BackColor = System.Drawing.SystemColors.ControlDark;
            this._test01Button.Location = new System.Drawing.Point(554, 13);
            this._test01Button.Name = "_test01Button";
            this._test01Button.Size = new System.Drawing.Size(50, 23);
            this._test01Button.TabIndex = 6;
            this._test01Button.TabStop = false;
            this._test01Button.Text = "Test01";
            this._test01Button.UseVisualStyleBackColor = false;
            // 
            // _test02Button
            // 
            this._test02Button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._test02Button.BackColor = System.Drawing.SystemColors.ControlDark;
            this._test02Button.Location = new System.Drawing.Point(498, 13);
            this._test02Button.Name = "_test02Button";
            this._test02Button.Size = new System.Drawing.Size(50, 23);
            this._test02Button.TabIndex = 7;
            this._test02Button.TabStop = false;
            this._test02Button.Text = "Test02";
            this._test02Button.UseVisualStyleBackColor = false;
            // 
            // ToolsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._test02Button);
            this.Controls.Add(this._test01Button);
            this.Controls.Add(this._infoButton);
            this.Controls.Add(this._forceStartButton);
            this.Controls.Add(this._closeSerialButton);
            this.Controls.Add(this._fullInitButton);
            this.Controls.Add(this._eraseFlashButton);
            this.Controls.Add(this._serialPortComboBox);
            this.Name = "ToolsView";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(743, 119);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox _serialPortComboBox;
        private System.Windows.Forms.Button _eraseFlashButton;
        private System.Windows.Forms.Button _fullInitButton;
        private System.Windows.Forms.Button _closeSerialButton;
        private System.Windows.Forms.Button _forceStartButton;
        private System.Windows.Forms.Button _infoButton;
        private System.Windows.Forms.Button _test01Button;
        private System.Windows.Forms.Button _test02Button;
    }
}
