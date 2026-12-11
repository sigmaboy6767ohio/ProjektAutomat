namespace Automat
{
    partial class AUtomat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AUtomat));
            this.Turek = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tbCukr = new System.Windows.Forms.TextBox();
            this.bPlus = new System.Windows.Forms.Button();
            this.bMinus = new System.Windows.Forms.Button();
            this.displejTB = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.OdebratBTN = new RoundedButton();
            this.SuspendLayout();
            // 
            // Turek
            // 
            this.Turek.AutoSize = true;
            this.Turek.Location = new System.Drawing.Point(509, 121);
            this.Turek.Name = "Turek";
            this.Turek.Size = new System.Drawing.Size(35, 13);
            this.Turek.TabIndex = 0;
            this.Turek.Text = "Turek";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(509, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Espresso";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(509, 210);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Flat white";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(367, 241);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Kakao";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(509, 181);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Lungo";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(509, 239);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Černý čaj";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(335, 211);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 13);
            this.label7.TabIndex = 3;
            this.label7.Text = "Bílá krémová";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(349, 182);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(57, 13);
            this.label8.TabIndex = 3;
            this.label8.Text = "Americano";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(342, 153);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(64, 13);
            this.label9.TabIndex = 3;
            this.label9.Text = "Cappucinno";
            this.label9.Click += new System.EventHandler(this.label8_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(375, 123);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(31, 13);
            this.label10.TabIndex = 3;
            this.label10.Text = "Latté";
            this.label10.Click += new System.EventHandler(this.label8_Click);
            // 
            // tbCukr
            // 
            this.tbCukr.Location = new System.Drawing.Point(406, 335);
            this.tbCukr.Name = "tbCukr";
            this.tbCukr.Size = new System.Drawing.Size(99, 20);
            this.tbCukr.TabIndex = 10;
            this.tbCukr.Text = "3";
            this.tbCukr.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // bPlus
            // 
            this.bPlus.Location = new System.Drawing.Point(352, 334);
            this.bPlus.Name = "bPlus";
            this.bPlus.Size = new System.Drawing.Size(48, 21);
            this.bPlus.TabIndex = 11;
            this.bPlus.Text = "+";
            this.bPlus.UseVisualStyleBackColor = true;
            this.bPlus.Click += new System.EventHandler(this.bPlus_Click);
            // 
            // bMinus
            // 
            this.bMinus.Location = new System.Drawing.Point(511, 334);
            this.bMinus.Name = "bMinus";
            this.bMinus.Size = new System.Drawing.Size(48, 21);
            this.bMinus.TabIndex = 11;
            this.bMinus.Text = "-";
            this.bMinus.UseVisualStyleBackColor = true;
            this.bMinus.Click += new System.EventHandler(this.bMinus_Click);
            // 
            // displejTB
            // 
            this.displejTB.Location = new System.Drawing.Point(371, 24);
            this.displejTB.Name = "displejTB";
            this.displejTB.Size = new System.Drawing.Size(169, 70);
            this.displejTB.TabIndex = 13;
            this.displejTB.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(438, 363);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "CUKR";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // OdebratBTN
            // 
            this.OdebratBTN.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.OdebratBTN.BorderRadius = 20;
            this.OdebratBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OdebratBTN.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.OdebratBTN.Location = new System.Drawing.Point(406, 544);
            this.OdebratBTN.Name = "OdebratBTN";
            this.OdebratBTN.Size = new System.Drawing.Size(99, 93);
            this.OdebratBTN.TabIndex = 15;
            this.OdebratBTN.Text = "ODEBRAT KÁVU";
            this.OdebratBTN.UseVisualStyleBackColor = false;
            this.OdebratBTN.Click += new System.EventHandler(this.OdebratBTN_Click);
            // 
            // AUtomat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(913, 649);
            this.Controls.Add(this.OdebratBTN);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.displejTB);
            this.Controls.Add(this.bMinus);
            this.Controls.Add(this.bPlus);
            this.Controls.Add(this.tbCukr);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Turek);
            this.DoubleBuffered = true;
            this.Name = "AUtomat";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Turek;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbCukr;
        private System.Windows.Forms.Button bPlus;
        private System.Windows.Forms.Button bMinus;
        private System.Windows.Forms.RichTextBox displejTB;
        private System.Windows.Forms.Label label1;
        private RoundedButton OdebratBTN;
    }
}

