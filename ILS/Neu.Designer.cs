
namespace ILS
{
    partial class Neu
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
            this.buttonNeu = new System.Windows.Forms.Button();
            this.neun1_1 = new System.Windows.Forms.Label();
            this.neun1 = new System.Windows.Forms.Label();
            this.neun2_1 = new System.Windows.Forms.Label();
            this.Neun2 = new System.Windows.Forms.Label();
            this.NeuNominal = new System.Windows.Forms.Label();
            this.textNeuN1_1 = new System.Windows.Forms.TextBox();
            this.textNeuN1 = new System.Windows.Forms.TextBox();
            this.textN2_1 = new System.Windows.Forms.TextBox();
            this.textN2 = new System.Windows.Forms.TextBox();
            this.textNominal = new System.Windows.Forms.TextBox();
            this.neuNumber = new System.Windows.Forms.Label();
            this.textNumber = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // buttonNeu
            // 
            this.buttonNeu.Location = new System.Drawing.Point(82, 285);
            this.buttonNeu.Name = "buttonNeu";
            this.buttonNeu.Size = new System.Drawing.Size(94, 29);
            this.buttonNeu.TabIndex = 18;
            this.buttonNeu.Text = "Ok";
            this.buttonNeu.UseVisualStyleBackColor = true;
            this.buttonNeu.Click += new System.EventHandler(this.button1_Click);
            // 
            // neun1_1
            // 
            this.neun1_1.AutoSize = true;
            this.neun1_1.Location = new System.Drawing.Point(22, 34);
            this.neun1_1.Name = "neun1_1";
            this.neun1_1.Size = new System.Drawing.Size(35, 20);
            this.neun1_1.TabIndex = 19;
            this.neun1_1.Text = "n1+";
            // 
            // neun1
            // 
            this.neun1.AutoSize = true;
            this.neun1.Location = new System.Drawing.Point(22, 69);
            this.neun1.Name = "neun1";
            this.neun1.Size = new System.Drawing.Size(31, 20);
            this.neun1.TabIndex = 20;
            this.neun1.Text = "n1-";
            // 
            // neun2_1
            // 
            this.neun2_1.AutoSize = true;
            this.neun2_1.Location = new System.Drawing.Point(22, 103);
            this.neun2_1.Name = "neun2_1";
            this.neun2_1.Size = new System.Drawing.Size(35, 20);
            this.neun2_1.TabIndex = 21;
            this.neun2_1.Text = "n2+";
            // 
            // Neun2
            // 
            this.Neun2.AutoSize = true;
            this.Neun2.Location = new System.Drawing.Point(22, 137);
            this.Neun2.Name = "Neun2";
            this.Neun2.Size = new System.Drawing.Size(31, 20);
            this.Neun2.TabIndex = 22;
            this.Neun2.Text = "n2-";
            // 
            // NeuNominal
            // 
            this.NeuNominal.AutoSize = true;
            this.NeuNominal.Location = new System.Drawing.Point(22, 169);
            this.NeuNominal.Name = "NeuNominal";
            this.NeuNominal.Size = new System.Drawing.Size(74, 20);
            this.NeuNominal.TabIndex = 23;
            this.NeuNominal.Text = "Номинал";
            // 
            // textNeuN1_1
            // 
            this.textNeuN1_1.Location = new System.Drawing.Point(152, 31);
            this.textNeuN1_1.Name = "textNeuN1_1";
            this.textNeuN1_1.Size = new System.Drawing.Size(73, 27);
            this.textNeuN1_1.TabIndex = 24;
            // 
            // textNeuN1
            // 
            this.textNeuN1.Location = new System.Drawing.Point(152, 66);
            this.textNeuN1.Name = "textNeuN1";
            this.textNeuN1.Size = new System.Drawing.Size(73, 27);
            this.textNeuN1.TabIndex = 25;
            // 
            // textN2_1
            // 
            this.textN2_1.Location = new System.Drawing.Point(152, 100);
            this.textN2_1.Name = "textN2_1";
            this.textN2_1.Size = new System.Drawing.Size(73, 27);
            this.textN2_1.TabIndex = 26;
            // 
            // textN2
            // 
            this.textN2.Location = new System.Drawing.Point(152, 134);
            this.textN2.Name = "textN2";
            this.textN2.Size = new System.Drawing.Size(73, 27);
            this.textN2.TabIndex = 27;
            // 
            // textNominal
            // 
            this.textNominal.Location = new System.Drawing.Point(152, 166);
            this.textNominal.Name = "textNominal";
            this.textNominal.Size = new System.Drawing.Size(73, 27);
            this.textNominal.TabIndex = 28;
            // 
            // neuNumber
            // 
            this.neuNumber.AutoSize = true;
            this.neuNumber.Location = new System.Drawing.Point(22, 223);
            this.neuNumber.Name = "neuNumber";
            this.neuNumber.Size = new System.Drawing.Size(57, 20);
            this.neuNumber.TabIndex = 29;
            this.neuNumber.Text = "Номер";
          
            // 
            // textNumber
            // 
            this.textNumber.Location = new System.Drawing.Point(152, 220);
            this.textNumber.Name = "textNumber";
            this.textNumber.Size = new System.Drawing.Size(73, 27);

            this.textNumber.TabIndex = 1;
            this.textNumber.Text = "1";
            this.textNumber.ReadOnly = true;
        
            // 
            // Neu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(257, 326);
            this.Controls.Add(this.textNumber);
            this.Controls.Add(this.neuNumber);
            this.Controls.Add(this.textNominal);
            this.Controls.Add(this.textN2);
            this.Controls.Add(this.textN2_1);
            this.Controls.Add(this.textNeuN1);
            this.Controls.Add(this.textNeuN1_1);
            this.Controls.Add(this.NeuNominal);
            this.Controls.Add(this.Neun2);
            this.Controls.Add(this.neun2_1);
            this.Controls.Add(this.neun1);
            this.Controls.Add(this.neun1_1);
            this.Controls.Add(this.buttonNeu);
            this.Name = "Neu";
            this.Text = "Neu";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonNeu;
        private System.Windows.Forms.Label neun1_1;
        private System.Windows.Forms.Label neun1;
        private System.Windows.Forms.Label neun2_1;
        private System.Windows.Forms.Label Neun2;
        private System.Windows.Forms.Label NeuNominal;
        private System.Windows.Forms.TextBox textNeuN1_1;
        private System.Windows.Forms.TextBox textNeuN1;
        private System.Windows.Forms.TextBox textN2_1;
        private System.Windows.Forms.TextBox textN2;
        private System.Windows.Forms.TextBox textNominal;
        private System.Windows.Forms.Label neuNumber;
        private System.Windows.Forms.TextBox textNumber;
    }
}