using MastermindGUILogic;

namespace MastermindGUIUI
{
    partial class NumberOfGuessesSetup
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
            this.NumberOfChancesButton = new System.Windows.Forms.Button();
            this.StartButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // NumberOfChancesButton
            // 
            this.NumberOfChancesButton.BackColor = System.Drawing.Color.Aquamarine;
            this.NumberOfChancesButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.NumberOfChancesButton.Location = new System.Drawing.Point(29, 21);
            this.NumberOfChancesButton.Margin = new System.Windows.Forms.Padding(2);
            this.NumberOfChancesButton.Name = "NumberOfChancesButton";
            this.NumberOfChancesButton.Size = new System.Drawing.Size(193, 27);
            this.NumberOfChancesButton.TabIndex = 0;
            this.NumberOfChancesButton.UseVisualStyleBackColor = false;
            this.NumberOfChancesButton.Click += new System.EventHandler(this.numberOfChancesButton_Click);
            // 
            // StartButton
            // 
            this.StartButton.BackColor = System.Drawing.SystemColors.Window;
            this.StartButton.Location = new System.Drawing.Point(147, 83);
            this.StartButton.Margin = new System.Windows.Forms.Padding(2);
            this.StartButton.Name = "StartButton";
            this.StartButton.Size = new System.Drawing.Size(93, 23);
            this.StartButton.TabIndex = 1;
            this.StartButton.Text = "Start";
            this.StartButton.UseVisualStyleBackColor = false;
            this.StartButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // NumberOfGuessesSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(251, 118);
            this.Controls.Add(this.StartButton);
            this.Controls.Add(this.NumberOfChancesButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NumberOfGuessesSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bool Pgia";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button NumberOfChancesButton;
        private System.Windows.Forms.Button StartButton;
    }
}