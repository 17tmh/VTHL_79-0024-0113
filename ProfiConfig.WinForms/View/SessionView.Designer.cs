
namespace ProfiConfig.WinForms.View
{
    partial class SessionView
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
            this.label1 = new System.Windows.Forms.Label();
            this._profinetDeviceComboBox = new System.Windows.Forms.ComboBox();
            this._quitButton = new System.Windows.Forms.Button();
            this._orderIdTextBox = new System.Windows.Forms.TextBox();
            this._continueButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this._profinetDeviceComboBox, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this._quitButton, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this._orderIdTextBox, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this._continueButton, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(684, 179);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.label1, 2);
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Please enter the session information.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _profinetDeviceComboBox
            // 
            this._profinetDeviceComboBox.Dock = System.Windows.Forms.DockStyle.Top;
            this._profinetDeviceComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._profinetDeviceComboBox.FormattingEnabled = true;
            this._profinetDeviceComboBox.Location = new System.Drawing.Point(123, 88);
            this._profinetDeviceComboBox.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this._profinetDeviceComboBox.Name = "_profinetDeviceComboBox";
            this._profinetDeviceComboBox.Size = new System.Drawing.Size(558, 23);
            this._profinetDeviceComboBox.TabIndex = 4;
            // 
            // _quitButton
            // 
            this._quitButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this._quitButton.Location = new System.Drawing.Point(10, 142);
            this._quitButton.Margin = new System.Windows.Forms.Padding(10);
            this._quitButton.Name = "_quitButton";
            this._quitButton.Size = new System.Drawing.Size(100, 27);
            this._quitButton.TabIndex = 5;
            this._quitButton.Text = "Quit";
            this._quitButton.UseVisualStyleBackColor = true;
            // 
            // _orderIdTextBox
            // 
            this._orderIdTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this._orderIdTextBox.Location = new System.Drawing.Point(123, 44);
            this._orderIdTextBox.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this._orderIdTextBox.Name = "_orderIdTextBox";
            this._orderIdTextBox.Size = new System.Drawing.Size(558, 23);
            this._orderIdTextBox.TabIndex = 3;
            this._orderIdTextBox.Text = "Enter number";
            // 
            // _continueButton
            // 
            this._continueButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this._continueButton.Location = new System.Drawing.Point(130, 142);
            this._continueButton.Margin = new System.Windows.Forms.Padding(10);
            this._continueButton.Name = "_continueButton";
            this._continueButton.Size = new System.Drawing.Size(544, 27);
            this._continueButton.TabIndex = 6;
            this._continueButton.Text = "Continue";
            this._continueButton.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(3, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Order ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(3, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Profinet Hardware";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SessionView
            // 
            this.AcceptButton = this._continueButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 199);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "SessionView";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "VTHL ProfiConfig Session";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox _orderIdTextBox;
        private System.Windows.Forms.ComboBox _profinetDeviceComboBox;
        private System.Windows.Forms.Button _quitButton;
        private System.Windows.Forms.Button _continueButton;
    }
}