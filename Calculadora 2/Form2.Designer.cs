namespace Calculadora_2
{
    partial class Form2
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
            this.BtnSuma = new System.Windows.Forms.Button();
            this.BtnResta = new System.Windows.Forms.Button();
            this.BtnDiv = new System.Windows.Forms.Button();
            this.BtnProducto = new System.Windows.Forms.Button();
            this.TextNum1 = new System.Windows.Forms.TextBox();
            this.TextNum2 = new System.Windows.Forms.TextBox();
            this.TextNum3 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // BtnSuma
            // 
            this.BtnSuma.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnSuma.Location = new System.Drawing.Point(571, 79);
            this.BtnSuma.Name = "BtnSuma";
            this.BtnSuma.Size = new System.Drawing.Size(75, 23);
            this.BtnSuma.TabIndex = 0;
            this.BtnSuma.Text = "Sumar";
            this.BtnSuma.UseVisualStyleBackColor = false;
            this.BtnSuma.Click += new System.EventHandler(this.BtnSuma_Click);
            // 
            // BtnResta
            // 
            this.BtnResta.BackColor = System.Drawing.Color.Lime;
            this.BtnResta.Location = new System.Drawing.Point(561, 122);
            this.BtnResta.Name = "BtnResta";
            this.BtnResta.Size = new System.Drawing.Size(75, 23);
            this.BtnResta.TabIndex = 1;
            this.BtnResta.Text = "Resta";
            this.BtnResta.UseVisualStyleBackColor = false;
            // 
            // BtnDiv
            // 
            this.BtnDiv.BackColor = System.Drawing.Color.Blue;
            this.BtnDiv.Location = new System.Drawing.Point(561, 167);
            this.BtnDiv.Name = "BtnDiv";
            this.BtnDiv.Size = new System.Drawing.Size(75, 23);
            this.BtnDiv.TabIndex = 2;
            this.BtnDiv.Text = "Dividir";
            this.BtnDiv.UseVisualStyleBackColor = false;
            // 
            // BtnProducto
            // 
            this.BtnProducto.BackColor = System.Drawing.Color.Green;
            this.BtnProducto.Location = new System.Drawing.Point(561, 216);
            this.BtnProducto.Name = "BtnProducto";
            this.BtnProducto.Size = new System.Drawing.Size(75, 23);
            this.BtnProducto.TabIndex = 3;
            this.BtnProducto.Text = "Producto";
            this.BtnProducto.UseVisualStyleBackColor = false;
            // 
            // TextNum1
            // 
            this.TextNum1.Location = new System.Drawing.Point(60, 156);
            this.TextNum1.Name = "TextNum1";
            this.TextNum1.Size = new System.Drawing.Size(100, 22);
            this.TextNum1.TabIndex = 4;
            // 
            // TextNum2
            // 
            this.TextNum2.Location = new System.Drawing.Point(199, 156);
            this.TextNum2.Name = "TextNum2";
            this.TextNum2.Size = new System.Drawing.Size(100, 22);
            this.TextNum2.TabIndex = 5;
            // 
            // TextNum3
            // 
            this.TextNum3.Location = new System.Drawing.Point(121, 233);
            this.TextNum3.Name = "TextNum3";
            this.TextNum3.Size = new System.Drawing.Size(100, 22);
            this.TextNum3.TabIndex = 6;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TextNum3);
            this.Controls.Add(this.TextNum2);
            this.Controls.Add(this.TextNum1);
            this.Controls.Add(this.BtnProducto);
            this.Controls.Add(this.BtnDiv);
            this.Controls.Add(this.BtnResta);
            this.Controls.Add(this.BtnSuma);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnSuma;
        private System.Windows.Forms.Button BtnResta;
        private System.Windows.Forms.Button BtnDiv;
        private System.Windows.Forms.Button BtnProducto;
        private System.Windows.Forms.TextBox TextNum1;
        private System.Windows.Forms.TextBox TextNum2;
        private System.Windows.Forms.TextBox TextNum3;
    }
}