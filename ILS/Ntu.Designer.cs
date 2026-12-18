
namespace ILS
{
    partial class Ntu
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
            this.ntun1_1 = new System.Windows.Forms.Label();
            this.ntun1 = new System.Windows.Forms.Label();
            this.ntun2_1 = new System.Windows.Forms.Label();
            this.ntun2 = new System.Windows.Forms.Label();
            this.textNtuN1_1 = new System.Windows.Forms.TextBox();
            this.textNtuN1 = new System.Windows.Forms.TextBox();
            this.textNtuN2_1 = new System.Windows.Forms.TextBox();
            this.textNtuN2 = new System.Windows.Forms.TextBox();
            this.ntuNominal = new System.Windows.Forms.Label();
            this.textNtuNominal = new System.Windows.Forms.TextBox();
            this.buttonNtu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ntun1_1
            // 
            this.ntun1_1.AutoSize = true;
            this.ntun1_1.Location = new System.Drawing.Point(31, 42);
            this.ntun1_1.Name = "ntun1_1";
            this.ntun1_1.Size = new System.Drawing.Size(35, 20);
            this.ntun1_1.TabIndex = 0;
            this.ntun1_1.Text = "n1+";
            // 
            // ntun1
            // 
            this.ntun1.AutoSize = true;
            this.ntun1.Location = new System.Drawing.Point(31, 80);
            this.ntun1.Name = "ntun1";
            this.ntun1.Size = new System.Drawing.Size(31, 20);
            this.ntun1.TabIndex = 1;
            this.ntun1.Text = "n1-";
            // 
            // ntun2_1
            // 
            this.ntun2_1.AutoSize = true;
            this.ntun2_1.Location = new System.Drawing.Point(31, 115);
            this.ntun2_1.Name = "ntun2_1";
            this.ntun2_1.Size = new System.Drawing.Size(35, 20);
            this.ntun2_1.TabIndex = 2;
            this.ntun2_1.Text = "n2+";
            // 
            // ntun2
            // 
            this.ntun2.AutoSize = true;
            this.ntun2.Location = new System.Drawing.Point(31, 154);
            this.ntun2.Name = "ntun2";
            this.ntun2.Size = new System.Drawing.Size(31, 20);
            this.ntun2.TabIndex = 3;
            this.ntun2.Text = "n2-";
            // 
            // textNtuN1_1
            // 
            this.textNtuN1_1.Location = new System.Drawing.Point(123, 39);
            this.textNtuN1_1.Name = "textNtuN1_1";
            this.textNtuN1_1.Size = new System.Drawing.Size(67, 27);
            this.textNtuN1_1.TabIndex = 4;
            // 
            // textNtuN1
            // 
            this.textNtuN1.Location = new System.Drawing.Point(123, 77);
            this.textNtuN1.Name = "textNtuN1";
            this.textNtuN1.Size = new System.Drawing.Size(67, 27);
            this.textNtuN1.TabIndex = 5;
            // 
            // textNtuN2_1
            // 
            this.textNtuN2_1.Location = new System.Drawing.Point(123, 113);
            this.textNtuN2_1.Name = "textNtuN2_1";
            this.textNtuN2_1.Size = new System.Drawing.Size(67, 27);
            this.textNtuN2_1.TabIndex = 6;
            // 
            // textNtuN2
            // 
            this.textNtuN2.Location = new System.Drawing.Point(123, 151);
            this.textNtuN2.Name = "textNtuN2";
            this.textNtuN2.Size = new System.Drawing.Size(67, 27);
            this.textNtuN2.TabIndex = 7;
            // 
            // ntuNominal
            // 
            this.ntuNominal.AutoSize = true;
            this.ntuNominal.Location = new System.Drawing.Point(31, 197);
            this.ntuNominal.Name = "ntuNominal";
            this.ntuNominal.Size = new System.Drawing.Size(74, 20);
            this.ntuNominal.TabIndex = 8;
            this.ntuNominal.Text = "Номинал";
            // 
            // textNtuNominal
            // 
            this.textNtuNominal.Location = new System.Drawing.Point(123, 194);
            this.textNtuNominal.Name = "textNtuNominal";
            this.textNtuNominal.Size = new System.Drawing.Size(67, 27);
            this.textNtuNominal.TabIndex = 9;
            // 
            // buttonNtu
            // 
            this.buttonNtu.Location = new System.Drawing.Point(62, 265);
            this.buttonNtu.Name = "buttonNtu";
            this.buttonNtu.Size = new System.Drawing.Size(94, 29);
            this.buttonNtu.TabIndex = 10;
            this.buttonNtu.Text = "Ok";
            this.buttonNtu.UseVisualStyleBackColor = true;
            this.buttonNtu.Click += new System.EventHandler(this.buttonNtu_Click);
            // 
            // Ntu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(233, 306);
            this.Controls.Add(this.buttonNtu);
            this.Controls.Add(this.textNtuNominal);
            this.Controls.Add(this.ntuNominal);
            this.Controls.Add(this.textNtuN2);
            this.Controls.Add(this.textNtuN2_1);
            this.Controls.Add(this.textNtuN1);
            this.Controls.Add(this.textNtuN1_1);
            this.Controls.Add(this.ntun2);
            this.Controls.Add(this.ntun2_1);
            this.Controls.Add(this.ntun1);
            this.Controls.Add(this.ntun1_1);
            this.Name = "Ntu";
            this.Text = "Ntu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ntun1_1;
        private System.Windows.Forms.Label ntun1;
        private System.Windows.Forms.Label ntun2_1;
        private System.Windows.Forms.Label ntun2;
        private System.Windows.Forms.TextBox textNtuN1_1;
        private System.Windows.Forms.TextBox textNtuN1;
        private System.Windows.Forms.TextBox textNtuN2_1;
        private System.Windows.Forms.TextBox textNtuN2;
        private System.Windows.Forms.Label ntuNominal;
        private System.Windows.Forms.TextBox textNtuNominal;
        private System.Windows.Forms.Button buttonNtu;
    }
}