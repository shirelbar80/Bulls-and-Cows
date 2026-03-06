namespace MastermindGUIUI
{
    partial class ColorSelection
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
            this.PurpleColor = new System.Windows.Forms.Button();
            this.RedColor = new System.Windows.Forms.Button();
            this.GreenColor = new System.Windows.Forms.Button();
            this.LightBlueColor = new System.Windows.Forms.Button();
            this.BlueColor = new System.Windows.Forms.Button();
            this.YellowColor = new System.Windows.Forms.Button();
            this.BrownColor = new System.Windows.Forms.Button();
            this.WhiteColor = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // PurpleColor
            // 
            this.PurpleColor.BackColor = System.Drawing.Color.BlueViolet;
            this.PurpleColor.Location = new System.Drawing.Point(12, 12);
            this.PurpleColor.Name = "PurpleColor";
            this.PurpleColor.Size = new System.Drawing.Size(45, 40);
            this.PurpleColor.TabIndex = 0;
            this.PurpleColor.UseVisualStyleBackColor = false;
            this.PurpleColor.Click += new System.EventHandler(this.purpleColor_Click);
            // 
            // RedColor
            // 
            this.RedColor.BackColor = System.Drawing.Color.IndianRed;
            this.RedColor.Location = new System.Drawing.Point(69, 12);
            this.RedColor.Name = "RedColor";
            this.RedColor.Size = new System.Drawing.Size(45, 40);
            this.RedColor.TabIndex = 1;
            this.RedColor.UseVisualStyleBackColor = false;
            this.RedColor.Click += new System.EventHandler(this.redColor_Click);
            // 
            // GreenColor
            // 
            this.GreenColor.BackColor = System.Drawing.Color.LightGreen;
            this.GreenColor.Location = new System.Drawing.Point(126, 12);
            this.GreenColor.Name = "GreenColor";
            this.GreenColor.Size = new System.Drawing.Size(45, 40);
            this.GreenColor.TabIndex = 2;
            this.GreenColor.UseVisualStyleBackColor = false;
            this.GreenColor.Click += new System.EventHandler(this.greenColor_Click);
            // 
            // LightBlueColor
            // 
            this.LightBlueColor.BackColor = System.Drawing.Color.LightSkyBlue;
            this.LightBlueColor.Location = new System.Drawing.Point(181, 12);
            this.LightBlueColor.Name = "LightBlueColor";
            this.LightBlueColor.Size = new System.Drawing.Size(45, 40);
            this.LightBlueColor.TabIndex = 3;
            this.LightBlueColor.UseVisualStyleBackColor = false;
            this.LightBlueColor.Click += new System.EventHandler(this.lightBlueColor_Click);
            // 
            // BlueColor
            // 
            this.BlueColor.BackColor = System.Drawing.Color.RoyalBlue;
            this.BlueColor.Location = new System.Drawing.Point(12, 65);
            this.BlueColor.Name = "BlueColor";
            this.BlueColor.Size = new System.Drawing.Size(45, 43);
            this.BlueColor.TabIndex = 7;
            this.BlueColor.UseVisualStyleBackColor = false;
            this.BlueColor.Click += new System.EventHandler(this.blueColor_Click);
            // 
            // YellowColor
            // 
            this.YellowColor.BackColor = System.Drawing.Color.Yellow;
            this.YellowColor.Location = new System.Drawing.Point(69, 65);
            this.YellowColor.Name = "YellowColor";
            this.YellowColor.Size = new System.Drawing.Size(45, 43);
            this.YellowColor.TabIndex = 6;
            this.YellowColor.UseVisualStyleBackColor = false;
            this.YellowColor.Click += new System.EventHandler(this.yellowColor_Click);
            // 
            // BrownColor
            // 
            this.BrownColor.BackColor = System.Drawing.Color.SaddleBrown;
            this.BrownColor.Location = new System.Drawing.Point(126, 65);
            this.BrownColor.Name = "BrownColor";
            this.BrownColor.Size = new System.Drawing.Size(45, 43);
            this.BrownColor.TabIndex = 5;
            this.BrownColor.UseVisualStyleBackColor = false;
            this.BrownColor.Click += new System.EventHandler(this.brownColor_Click);
            // 
            // WhiteColor
            // 
            this.WhiteColor.BackColor = System.Drawing.Color.White;
            this.WhiteColor.Location = new System.Drawing.Point(183, 65);
            this.WhiteColor.Name = "WhiteColor";
            this.WhiteColor.Size = new System.Drawing.Size(45, 43);
            this.WhiteColor.TabIndex = 4;
            this.WhiteColor.UseVisualStyleBackColor = false;
            this.WhiteColor.Click += new System.EventHandler(this.whiteColor_Click);
            // 
            // ColorSelection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(235, 119);
            this.Controls.Add(this.BlueColor);
            this.Controls.Add(this.YellowColor);
            this.Controls.Add(this.BrownColor);
            this.Controls.Add(this.WhiteColor);
            this.Controls.Add(this.LightBlueColor);
            this.Controls.Add(this.GreenColor);
            this.Controls.Add(this.RedColor);
            this.Controls.Add(this.PurpleColor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ColorSelection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pick A Color:";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button PurpleColor;
        private System.Windows.Forms.Button RedColor;
        private System.Windows.Forms.Button GreenColor;
        private System.Windows.Forms.Button LightBlueColor;
        private System.Windows.Forms.Button BlueColor;
        private System.Windows.Forms.Button YellowColor;
        private System.Windows.Forms.Button BrownColor;
        private System.Windows.Forms.Button WhiteColor;
    }
}