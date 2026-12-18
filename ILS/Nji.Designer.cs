
namespace ILS
{
    partial class Nji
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
            this.buttonNji = new System.Windows.Forms.Button();
            this.njin1_1 = new System.Windows.Forms.Label();
            this.njin1 = new System.Windows.Forms.Label();
            this.njin2_1 = new System.Windows.Forms.Label();
            this.njin2 = new System.Windows.Forms.Label();
            this.njiNominal = new System.Windows.Forms.Label();
            this.textNjiN1_1 = new System.Windows.Forms.TextBox();
            this.textNjiN1 = new System.Windows.Forms.TextBox();
            this.textNjiN2_1 = new System.Windows.Forms.TextBox();
            this.textNjiN2 = new System.Windows.Forms.TextBox();
            this.textNjiNominal = new System.Windows.Forms.TextBox();
            this.njiNumber = new System.Windows.Forms.Label();
            this.njiNumberText = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // buttonNji
            // 
            this.buttonNji.Location = new System.Drawing.Point(69, 278);
            this.buttonNji.Name = "buttonNji";
            this.buttonNji.Size = new System.Drawing.Size(94, 29);
            this.buttonNji.TabIndex = 0;
            this.buttonNji.Text = "Ok";
            this.buttonNji.UseVisualStyleBackColor = true;
            this.buttonNji.Click += new System.EventHandler(this.buttonNji_Click);
            // 
            // njin1_1
            // 
            this.njin1_1.AutoSize = true;
            this.njin1_1.Location = new System.Drawing.Point(27, 38);
            this.njin1_1.Name = "njin1_1";
            this.njin1_1.Size = new System.Drawing.Size(35, 20);
            this.njin1_1.TabIndex = 1;
            this.njin1_1.Text = "n1+";
            // 
            // njin1
            // 
            this.njin1.AutoSize = true;
            this.njin1.Location = new System.Drawing.Point(27, 74);
            this.njin1.Name = "njin1";
            this.njin1.Size = new System.Drawing.Size(31, 20);
            this.njin1.TabIndex = 2;
            this.njin1.Text = "n1-";
            // 
            // njin2_1
            // 
            this.njin2_1.AutoSize = true;
            this.njin2_1.Location = new System.Drawing.Point(27, 110);
            this.njin2_1.Name = "njin2_1";
            this.njin2_1.Size = new System.Drawing.Size(35, 20);
            this.njin2_1.TabIndex = 3;
            this.njin2_1.Text = "n2+";
            // 
            // njin2
            // 
            this.njin2.AutoSize = true;
            this.njin2.Location = new System.Drawing.Point(27, 140);
            this.njin2.Name = "njin2";
            this.njin2.Size = new System.Drawing.Size(31, 20);
            this.njin2.TabIndex = 4;
            this.njin2.Text = "n2-";
            // 
            // njiNominal
            // 
            this.njiNominal.AutoSize = true;
            this.njiNominal.Location = new System.Drawing.Point(27, 173);
            this.njiNominal.Name = "njiNominal";
            this.njiNominal.Size = new System.Drawing.Size(74, 20);
            this.njiNominal.TabIndex = 5;
            this.njiNominal.Text = "Номинал";
            // 
            // textNjiN1_1
            // 
            this.textNjiN1_1.Location = new System.Drawing.Point(134, 35);
            this.textNjiN1_1.Name = "textNjiN1_1";
            this.textNjiN1_1.Size = new System.Drawing.Size(74, 27);
            this.textNjiN1_1.TabIndex = 6;
            // 
            // textNjiN1
            // 
            this.textNjiN1.Location = new System.Drawing.Point(134, 71);
            this.textNjiN1.Name = "textNjiN1";
            this.textNjiN1.Size = new System.Drawing.Size(74, 27);
            this.textNjiN1.TabIndex = 7;
            // 
            // textNjiN2_1
            // 
            this.textNjiN2_1.Location = new System.Drawing.Point(134, 107);
            this.textNjiN2_1.Name = "textNjiN2_1";
            this.textNjiN2_1.Size = new System.Drawing.Size(74, 27);
            this.textNjiN2_1.TabIndex = 8;
            // 
            // textNjiN2
            // 
            this.textNjiN2.Location = new System.Drawing.Point(134, 137);
            this.textNjiN2.Name = "textNjiN2";
            this.textNjiN2.Size = new System.Drawing.Size(74, 27);
            this.textNjiN2.TabIndex = 9;
            // 
            // textNjiNominal
            // 
            this.textNjiNominal.Location = new System.Drawing.Point(134, 170);
            this.textNjiNominal.Name = "textNjiNominal";
            this.textNjiNominal.Size = new System.Drawing.Size(74, 27);
            this.textNjiNominal.TabIndex = 10;
            this.textNjiNominal.TextChanged += new System.EventHandler(this.textNjiNominal_TextChanged);
            // 
            // njiNumber
            // 
            this.njiNumber.AutoSize = true;
            this.njiNumber.Location = new System.Drawing.Point(27, 222);
            this.njiNumber.Name = "njiNumber";
            this.njiNumber.Size = new System.Drawing.Size(57, 20);
            this.njiNumber.TabIndex = 11;
            this.njiNumber.Text = "Номер";
            // 
            // njiNumberText
            // 
            this.njiNumberText.Location = new System.Drawing.Point(134, 219);
            this.njiNumberText.Name = "njiNumberText";
            this.njiNumberText.Size = new System.Drawing.Size(74, 27);
            this.njiNumberText.TabIndex = 1;
            this.njiNumberText.Text = "1";
            this.njiNumberText.ReadOnly = true;
            // 
            // Nji
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(238, 319);
            this.Controls.Add(this.njiNumberText);
            this.Controls.Add(this.njiNumber);
            this.Controls.Add(this.textNjiNominal);
            this.Controls.Add(this.textNjiN2);
            this.Controls.Add(this.textNjiN2_1);
            this.Controls.Add(this.textNjiN1);
            this.Controls.Add(this.textNjiN1_1);
            this.Controls.Add(this.njiNominal);
            this.Controls.Add(this.njin2);
            this.Controls.Add(this.njin2_1);
            this.Controls.Add(this.njin1);
            this.Controls.Add(this.njin1_1);
            this.Controls.Add(this.buttonNji);
            this.Name = "Nji";
            this.Text = "Nji";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonNji;
        private System.Windows.Forms.Label njin1_1;
        private System.Windows.Forms.Label njin1;
        private System.Windows.Forms.Label njin2_1;
        private System.Windows.Forms.Label njin2;
        private System.Windows.Forms.Label njiNominal;
        private System.Windows.Forms.TextBox textNjiN1_1;
        private System.Windows.Forms.TextBox textNjiN1;
        private System.Windows.Forms.TextBox textNjiN2_1;
        private System.Windows.Forms.TextBox textNjiN2;
        private System.Windows.Forms.TextBox textNjiNominal;
        private System.Windows.Forms.Label njiNumber;
        private System.Windows.Forms.TextBox njiNumberText;
    }
}