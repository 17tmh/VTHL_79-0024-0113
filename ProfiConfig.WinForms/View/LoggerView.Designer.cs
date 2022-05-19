namespace ProfiConfig.WinForms.View
{
    partial class LoggerView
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
            this._header = new System.Windows.Forms.Label();
            this._text = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // _header
            // 
            this._header.AutoSize = true;
            this._header.Location = new System.Drawing.Point(5, 5);
            this._header.Margin = new System.Windows.Forms.Padding(5);
            this._header.Name = "_header";
            this._header.Size = new System.Drawing.Size(61, 15);
            this._header.TabIndex = 0;
            this._header.Text = "{{Header}}";
            // 
            // _text
            // 
            this._text.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._text.BackColor = System.Drawing.SystemColors.Window;
            this._text.Location = new System.Drawing.Point(5, 30);
            this._text.Margin = new System.Windows.Forms.Padding(5);
            this._text.Multiline = true;
            this._text.Name = "_text";
            this._text.ReadOnly = true;
            this._text.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._text.Size = new System.Drawing.Size(252, 237);
            this._text.TabIndex = 1;
            this._text.Text = "{{Text}}";
            // 
            // LoggerView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._text);
            this.Controls.Add(this._header);
            this.Name = "LoggerView";
            this.Size = new System.Drawing.Size(262, 272);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label _header;
        private TextBox _text;
    }
}
