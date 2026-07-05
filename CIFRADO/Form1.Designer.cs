namespace CIFRADO
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtValor = new TextBox();
            btnCifrar = new Button();
            btndecifrar = new Button();
            txtValor2 = new TextBox();
            txtRcifrado = new TextBox();
            txtRdecifrado = new TextBox();
            SuspendLayout();
            // 
            // txtValor
            // 
            txtValor.BackColor = Color.FromArgb(192, 192, 255);
            txtValor.Location = new Point(12, 23);
            txtValor.Multiline = true;
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(287, 89);
            txtValor.TabIndex = 0;
            // 
            // btnCifrar
            // 
            btnCifrar.BackColor = Color.MediumPurple;
            btnCifrar.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCifrar.ForeColor = Color.Black;
            btnCifrar.Location = new Point(45, 118);
            btnCifrar.Name = "btnCifrar";
            btnCifrar.Size = new Size(198, 59);
            btnCifrar.TabIndex = 1;
            btnCifrar.Text = "CIFRAR";
            btnCifrar.UseVisualStyleBackColor = false;
            btnCifrar.Click += btnCifrar_Click;
            // 
            // btndecifrar
            // 
            btndecifrar.BackColor = Color.FromArgb(128, 128, 255);
            btndecifrar.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btndecifrar.Location = new Point(27, 387);
            btndecifrar.Name = "btndecifrar";
            btndecifrar.Size = new Size(226, 61);
            btndecifrar.TabIndex = 4;
            btndecifrar.Text = "DE-CIFRAR";
            btndecifrar.UseVisualStyleBackColor = false;
            btndecifrar.Click += btndecifrar_Click;
            // 
            // txtValor2
            // 
            txtValor2.BackColor = Color.FromArgb(192, 192, 255);
            txtValor2.Location = new Point(12, 292);
            txtValor2.Multiline = true;
            txtValor2.Name = "txtValor2";
            txtValor2.Size = new Size(287, 89);
            txtValor2.TabIndex = 6;
            // 
            // txtRcifrado
            // 
            txtRcifrado.BackColor = Color.FromArgb(255, 128, 255);
            txtRcifrado.Location = new Point(12, 183);
            txtRcifrado.Multiline = true;
            txtRcifrado.Name = "txtRcifrado";
            txtRcifrado.Size = new Size(287, 79);
            txtRcifrado.TabIndex = 8;
            // 
            // txtRdecifrado
            // 
            txtRdecifrado.BackColor = Color.FromArgb(255, 128, 255);
            txtRdecifrado.Location = new Point(12, 454);
            txtRdecifrado.Multiline = true;
            txtRdecifrado.Name = "txtRdecifrado";
            txtRdecifrado.Size = new Size(287, 89);
            txtRdecifrado.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 255);
            ClientSize = new Size(878, 584);
            Controls.Add(txtRdecifrado);
            Controls.Add(txtRcifrado);
            Controls.Add(txtValor2);
            Controls.Add(btndecifrar);
            Controls.Add(btnCifrar);
            Controls.Add(txtValor);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtValor;
        private Button btnCifrar;
        private Button btndecifrar;
        private TextBox txtValor2;
        private TextBox txtRcifrado;
        private TextBox txtRdecifrado;
    }
}
