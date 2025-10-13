namespace Corte2.Formularios
{
    partial class frmString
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblLetras = new System.Windows.Forms.Label();
            this.tbtexto = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ingrese una frase";
            // 
            // lblLetras
            // 
            this.lblLetras.Location = new System.Drawing.Point(171, 72);
            this.lblLetras.Name = "lblLetras";
            this.lblLetras.Size = new System.Drawing.Size(281, 25);
            this.lblLetras.TabIndex = 1;
            this.lblLetras.Text = "0 - 60";
            this.lblLetras.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // tbtexto
            // 
            this.tbtexto.Location = new System.Drawing.Point(175, 23);
            this.tbtexto.Name = "tbtexto";
            this.tbtexto.Size = new System.Drawing.Size(281, 26);
            this.tbtexto.TabIndex = 2;
            this.tbtexto.TextChanged += new System.EventHandler(this.tbtexto_TextChanged);
            // 
            // frmString
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(509, 541);
            this.Controls.Add(this.tbtexto);
            this.Controls.Add(this.lblLetras);
            this.Controls.Add(this.label1);
            this.Name = "frmString";
            this.Text = "Cadena de texto";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblLetras;
        private System.Windows.Forms.TextBox tbtexto;
    }
}