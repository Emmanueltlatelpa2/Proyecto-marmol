namespace PROYECTO_INTEGRADOR_ONE
{
    partial class Form4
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
            this.txtConfirmar = new System.Windows.Forms.TextBox();
            this.lblConfirmar = new System.Windows.Forms.Label();
            this.btnRegistrarCuenta = new System.Windows.Forms.Button();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblGmail = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtGmail = new System.Windows.Forms.TextBox();
            this.panelRegistro = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtConfirmar
            // 
            this.txtConfirmar.Location = new System.Drawing.Point(222, 250);
            this.txtConfirmar.Name = "txtConfirmar";
            this.txtConfirmar.Size = new System.Drawing.Size(150, 22);
            this.txtConfirmar.TabIndex = 9;
            // 
            // lblConfirmar
            // 
            this.lblConfirmar.AutoSize = true;
            this.lblConfirmar.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmar.Location = new System.Drawing.Point(30, 250);
            this.lblConfirmar.Name = "lblConfirmar";
            this.lblConfirmar.Size = new System.Drawing.Size(127, 23);
            this.lblConfirmar.TabIndex = 8;
            this.lblConfirmar.Text = "Confirmar";
            // 
            // btnRegistrarCuenta
            // 
            this.btnRegistrarCuenta.Location = new System.Drawing.Point(189, 367);
            this.btnRegistrarCuenta.Name = "btnRegistrarCuenta";
            this.btnRegistrarCuenta.Size = new System.Drawing.Size(125, 49);
            this.btnRegistrarCuenta.TabIndex = 7;
            this.btnRegistrarCuenta.Text = "Registrar";
            this.btnRegistrarCuenta.UseVisualStyleBackColor = true;
            this.btnRegistrarCuenta.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPass.Location = new System.Drawing.Point(30, 162);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(140, 23);
            this.lblPass.TabIndex = 5;
            this.lblPass.Text = "Contraseña";
            // 
            // txtPass
            // 
            this.txtPass.Location = new System.Drawing.Point(222, 164);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(150, 22);
            this.txtPass.TabIndex = 4;
            // 
            // lblGmail
            // 
            this.lblGmail.AutoSize = true;
            this.lblGmail.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGmail.Location = new System.Drawing.Point(30, 74);
            this.lblGmail.Name = "lblGmail";
            this.lblGmail.Size = new System.Drawing.Size(75, 23);
            this.lblGmail.TabIndex = 3;
            this.lblGmail.Text = "Gmail";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(184, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 28);
            this.label2.TabIndex = 2;
            this.label2.Text = "Registro";
            // 
            // txtGmail
            // 
            this.txtGmail.Location = new System.Drawing.Point(222, 76);
            this.txtGmail.Name = "txtGmail";
            this.txtGmail.Size = new System.Drawing.Size(150, 22);
            this.txtGmail.TabIndex = 1;
            // 
            // panelRegistro
            // 
            this.panelRegistro.Controls.Add(this.label2);
            this.panelRegistro.Controls.Add(this.btnRegistrarCuenta);
            this.panelRegistro.Controls.Add(this.txtConfirmar);
            this.panelRegistro.Controls.Add(this.lblGmail);
            this.panelRegistro.Controls.Add(this.lblConfirmar);
            this.panelRegistro.Controls.Add(this.txtGmail);
            this.panelRegistro.Controls.Add(this.lblPass);
            this.panelRegistro.Controls.Add(this.txtPass);
            this.panelRegistro.Location = new System.Drawing.Point(12, 47);
            this.panelRegistro.Name = "panelRegistro";
            this.panelRegistro.Size = new System.Drawing.Size(589, 531);
            this.panelRegistro.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::PROYECTO_INTEGRADOR_ONE.Properties.Resources.inici;
            this.pictureBox1.Location = new System.Drawing.Point(639, 93);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(229, 203);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PROYECTO_INTEGRADOR_ONE.Properties.Resources.negro;
            this.ClientSize = new System.Drawing.Size(1109, 616);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelRegistro);
            this.Name = "Form4";
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.Resize += new System.EventHandler(this.Form4_Resize);
            this.panelRegistro.ResumeLayout(false);
            this.panelRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnRegistrarCuenta;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label lblGmail;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtGmail;
        private System.Windows.Forms.TextBox txtConfirmar;
        private System.Windows.Forms.Label lblConfirmar;
        private System.Windows.Forms.Panel panelRegistro;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}