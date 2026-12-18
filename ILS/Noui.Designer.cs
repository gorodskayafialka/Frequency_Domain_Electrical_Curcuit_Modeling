
namespace ILS
{
    partial class Noui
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
            this.njin1_1 = new System.Windows.Forms.Label();
            this.njin1 = new System.Windows.Forms.Label();
            this.njin2_1 = new System.Windows.Forms.Label();
            this.njin2 = new System.Windows.Forms.Label();
            this.nouiNumber = new System.Windows.Forms.Label();
            this.textNouiN1_1 = new System.Windows.Forms.TextBox();
            this.textNouiN1 = new System.Windows.Forms.TextBox();
            this.textNouiN2_1 = new System.Windows.Forms.TextBox();
            this.textNouiN2 = new System.Windows.Forms.TextBox();
            this.textNouiNumber = new System.Windows.Forms.TextBox();
            this.buttonNoui = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // njin1_1
            // 
            this.njin1_1.AutoSize = true;
            this.njin1_1.Location = new System.Drawing.Point(40, 38);
            this.njin1_1.Name = "njin1_1";
            this.njin1_1.Size = new System.Drawing.Size(35, 20);
            this.njin1_1.TabIndex = 0;
            this.njin1_1.Text = "n1+";
            // 
            // njin1
            // 
            this.njin1.AutoSize = true;
            this.njin1.Location = new System.Drawing.Point(40, 82);
            this.njin1.Name = "njin1";
            this.njin1.Size = new System.Drawing.Size(31, 20);
            this.njin1.TabIndex = 1;
            this.njin1.Text = "n1-";
            this.njin1.Click += new System.EventHandler(this.label1_Click);
            // 
            // njin2_1
            // 
            this.njin2_1.AutoSize = true;
            this.njin2_1.Location = new System.Drawing.Point(40, 126);
            this.njin2_1.Name = "njin2_1";
            this.njin2_1.Size = new System.Drawing.Size(35, 20);
            this.njin2_1.TabIndex = 2;
            this.njin2_1.Text = "n2+";
            // 
            // njin2
            // 
            this.njin2.AutoSize = true;
            this.njin2.Location = new System.Drawing.Point(40, 173);
            this.njin2.Name = "njin2";
            this.njin2.Size = new System.Drawing.Size(31, 20);
            this.njin2.TabIndex = 3;
            this.njin2.Text = "n2-";
            // 
            // nouiNumber
            // 
            this.nouiNumber.AutoSize = true;
            this.nouiNumber.Location = new System.Drawing.Point(40, 261);
            this.nouiNumber.Name = "nouiNumber";
            this.nouiNumber.Size = new System.Drawing.Size(57, 20);
            this.nouiNumber.TabIndex = 5;
            this.nouiNumber.Text = "Номер";
            // 
            // textNouiN1_1
            // 
            this.textNouiN1_1.Location = new System.Drawing.Point(189, 35);
            this.textNouiN1_1.Name = "textNouiN1_1";
            this.textNouiN1_1.Size = new System.Drawing.Size(80, 27);
            this.textNouiN1_1.TabIndex = 6;
            // 
            // textNouiN1
            // 
            this.textNouiN1.Location = new System.Drawing.Point(189, 79);
            this.textNouiN1.Name = "textNouiN1";
            this.textNouiN1.Size = new System.Drawing.Size(80, 27);
            this.textNouiN1.TabIndex = 7;
            // 
            // textNouiN2_1
            // 
            this.textNouiN2_1.Location = new System.Drawing.Point(189, 123);
            this.textNouiN2_1.Name = "textNouiN2_1";
            this.textNouiN2_1.Size = new System.Drawing.Size(80, 27);
            this.textNouiN2_1.TabIndex = 8;
            // 
            // textNouiN2
            // 
            this.textNouiN2.Location = new System.Drawing.Point(189, 170);
            this.textNouiN2.Name = "textNouiN2";
            this.textNouiN2.Size = new System.Drawing.Size(80, 27);
            this.textNouiN2.TabIndex = 9;
            // 
            // textNouiNumber
            // 
            this.textNouiNumber.Location = new System.Drawing.Point(189, 258);
            this.textNouiNumber.Name = "textNouiNumber";
            this.textNouiNumber.ReadOnly = true;
            this.textNouiNumber.Size = new System.Drawing.Size(80, 27);
            this.textNouiNumber.TabIndex = 1;
            this.textNouiNumber.Text = "1";
            // 
            // buttonNoui
            // 
            this.buttonNoui.Location = new System.Drawing.Point(102, 332);
            this.buttonNoui.Name = "buttonNoui";
            this.buttonNoui.Size = new System.Drawing.Size(94, 29);
            this.buttonNoui.TabIndex = 12;
            this.buttonNoui.Text = "Ok";
            this.buttonNoui.UseVisualStyleBackColor = true;
            this.buttonNoui.Click += new System.EventHandler(this.buttonNoui_Click);
            // 
            // Noui
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(312, 387);
            this.Controls.Add(this.buttonNoui);
            this.Controls.Add(this.textNouiNumber);
            this.Controls.Add(this.textNouiN2);
            this.Controls.Add(this.textNouiN2_1);
            this.Controls.Add(this.textNouiN1);
            this.Controls.Add(this.textNouiN1_1);
            this.Controls.Add(this.nouiNumber);
            this.Controls.Add(this.njin2);
            this.Controls.Add(this.njin2_1);
            this.Controls.Add(this.njin1);
            this.Controls.Add(this.njin1_1);
            this.Name = "Noui";
            this.Text = "Noui";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label njin1_1;
        private System.Windows.Forms.Label njin1;
        private System.Windows.Forms.Label njin2_1;
        private System.Windows.Forms.Label njin2;
        private System.Windows.Forms.Label nouiNumber;
        private System.Windows.Forms.TextBox textNouiN1_1;
        private System.Windows.Forms.TextBox textNouiN1;
        private System.Windows.Forms.TextBox textNouiN2_1;
        private System.Windows.Forms.TextBox textNouiN2;
        private System.Windows.Forms.TextBox textNouiNumber;
        private System.Windows.Forms.Button buttonNoui;
    }
}