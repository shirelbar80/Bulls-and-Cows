using System.Drawing;

namespace MastermindGUIUI
{
    partial class GameBoard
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
        private void InitializeComponent()
        {
            this.SequenceButton1 = new System.Windows.Forms.Button();
            this.SequenceButton2 = new System.Windows.Forms.Button();
            this.SequenceButton3 = new System.Windows.Forms.Button();
            this.SequenceButton4 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // SequenceButton1
            // 
            this.SequenceButton1.BackColor = System.Drawing.Color.Black;
            this.SequenceButton1.Enabled = false;
            this.SequenceButton1.Location = new System.Drawing.Point(12, 12);
            this.SequenceButton1.Name = "SequenceButton1";
            this.SequenceButton1.Size = new System.Drawing.Size(42, 42);
            this.SequenceButton1.TabIndex = 0;
            this.SequenceButton1.UseVisualStyleBackColor = false;
            // 
            // SequenceButton2
            // 
            this.SequenceButton2.BackColor = System.Drawing.Color.Black;
            this.SequenceButton2.Enabled = false;
            this.SequenceButton2.Location = new System.Drawing.Point(65, 12);
            this.SequenceButton2.Name = "SequenceButton2";
            this.SequenceButton2.Size = new System.Drawing.Size(42, 42);
            this.SequenceButton2.TabIndex = 1;
            this.SequenceButton2.UseVisualStyleBackColor = false;
            // 
            // SequenceButton3
            // 
            this.SequenceButton3.BackColor = System.Drawing.Color.Black;
            this.SequenceButton3.Enabled = false;
            this.SequenceButton3.Location = new System.Drawing.Point(118, 12);
            this.SequenceButton3.Name = "SequenceButton3";
            this.SequenceButton3.Size = new System.Drawing.Size(42, 42);
            this.SequenceButton3.TabIndex = 2;
            this.SequenceButton3.UseVisualStyleBackColor = false;
            // 
            // SequenceButton4
            // 
            this.SequenceButton4.BackColor = System.Drawing.Color.Black;
            this.SequenceButton4.Enabled = false;
            this.SequenceButton4.Location = new System.Drawing.Point(171, 12);
            this.SequenceButton4.Name = "SequenceButton4";
            this.SequenceButton4.Size = new System.Drawing.Size(42, 42);
            this.SequenceButton4.TabIndex = 3;
            this.SequenceButton4.UseVisualStyleBackColor = false;
            // 
            // GameBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(329, 572);
            this.Controls.Add(this.SequenceButton4);
            this.Controls.Add(this.SequenceButton3);
            this.Controls.Add(this.SequenceButton2);
            this.Controls.Add(this.SequenceButton1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GameBoard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bool Pgia";
            this.ResumeLayout(false);

        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>




        #endregion

        private System.Windows.Forms.Button SequenceButton1;
        private System.Windows.Forms.Button SequenceButton2;
        private System.Windows.Forms.Button SequenceButton3;
        private System.Windows.Forms.Button SequenceButton4;
    }
}