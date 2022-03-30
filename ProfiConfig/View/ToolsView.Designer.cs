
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
            this._newModuleButton = new System.Windows.Forms.Button();
            this._closeSerialButton = new System.Windows.Forms.Button();
            this._infoButton = new System.Windows.Forms.Button();
            this._saveLogsButton = new System.Windows.Forms.Button();
            this.lights1 = new ProfiConfig.View.Lights();
            this.SuspendLayout();
            // 
            // _serialPortComboBox
            // 
            this._serialPortComboBox.FormattingEnabled = true;
            this._serialPortComboBox.Location = new System.Drawing.Point(13, 13);
            this._serialPortComboBox.Name = "_serialPortComboBox";
            this._serialPortComboBox.Size = new System.Drawing.Size(120, 23);
            this._serialPortComboBox.TabIndex = 0;
            this._serialPortComboBox.TabStop = false;
            this._serialPortComboBox.Text = "Select serial port";
            // 
            // _newModuleButton
            // 
            this._newModuleButton.Location = new System.Drawing.Point(13, 42);
            this._newModuleButton.Name = "_newModuleButton";
            this._newModuleButton.Size = new System.Drawing.Size(246, 23);
            this._newModuleButton.TabIndex = 1;
            this._newModuleButton.TabStop = false;
            this._newModuleButton.Text = "New Module";
            this._newModuleButton.UseVisualStyleBackColor = true;
            // 
            // _closeSerialButton
            // 
            this._closeSerialButton.Location = new System.Drawing.Point(139, 13);
            this._closeSerialButton.Name = "_closeSerialButton";
            this._closeSerialButton.Size = new System.Drawing.Size(120, 23);
            this._closeSerialButton.TabIndex = 3;
            this._closeSerialButton.TabStop = false;
            this._closeSerialButton.Text = "Close serial port";
            this._closeSerialButton.UseVisualStyleBackColor = true;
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
            // _saveLogsButton
            // 
            this._saveLogsButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._saveLogsButton.Location = new System.Drawing.Point(610, 42);
            this._saveLogsButton.Name = "_saveLogsButton";
            this._saveLogsButton.Size = new System.Drawing.Size(120, 23);
            this._saveLogsButton.TabIndex = 6;
            this._saveLogsButton.Text = "Save Logs";
            this._saveLogsButton.UseVisualStyleBackColor = true;
            // 
            // lights1
            // 
            this.lights1.BackColor = System.Drawing.SystemColors.WindowText;
            this.lights1.Location = new System.Drawing.Point(265, 13);
            this.lights1.Name = "lights1";
            this.lights1.Size = new System.Drawing.Size(100, 52);
            this.lights1.TabIndex = 7;
            // 
            // ToolsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lights1);
            this.Controls.Add(this._saveLogsButton);
            this.Controls.Add(this._infoButton);
            this.Controls.Add(this._closeSerialButton);
            this.Controls.Add(this._newModuleButton);
            this.Controls.Add(this._serialPortComboBox);
            this.Name = "ToolsView";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Size = new System.Drawing.Size(743, 119);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox _serialPortComboBox;
        private System.Windows.Forms.Button _newModuleButton;
        private System.Windows.Forms.Button _closeSerialButton;
        private System.Windows.Forms.Button _infoButton;
        private System.Windows.Forms.Button _saveLogsButton;
        private Lights lights1;
    }
}
