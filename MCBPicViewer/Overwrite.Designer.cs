namespace MCBPicViewer
{
    partial class fmOverwrite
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
            this.pic = new System.Windows.Forms.PictureBox();
            this.btSubstituir = new System.Windows.Forms.Button();
            this.btRenomear = new System.Windows.Forms.Button();
            this.btCancelar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.SuspendLayout();
            // 
            // pic
            // 
            this.pic.Location = new System.Drawing.Point(12, 4);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(82, 77);
            this.pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic.TabIndex = 0;
            this.pic.TabStop = false;
            // 
            // btSubstituir
            // 
            this.btSubstituir.Location = new System.Drawing.Point(12, 87);
            this.btSubstituir.Name = "btSubstituir";
            this.btSubstituir.Size = new System.Drawing.Size(113, 23);
            this.btSubstituir.TabIndex = 0;
            this.btSubstituir.Text = "&Substituir";
            this.btSubstituir.UseVisualStyleBackColor = true;
            this.btSubstituir.Click += new System.EventHandler(this.btSubstituir_Click);
            // 
            // btRenomear
            // 
            this.btRenomear.Location = new System.Drawing.Point(131, 87);
            this.btRenomear.Name = "btRenomear";
            this.btRenomear.Size = new System.Drawing.Size(113, 23);
            this.btRenomear.TabIndex = 1;
            this.btRenomear.Text = "&Renomear";
            this.btRenomear.UseVisualStyleBackColor = true;
            this.btRenomear.Click += new System.EventHandler(this.btRenomear_Click);
            // 
            // btCancelar
            // 
            this.btCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btCancelar.Location = new System.Drawing.Point(250, 87);
            this.btCancelar.Name = "btCancelar";
            this.btCancelar.Size = new System.Drawing.Size(113, 23);
            this.btCancelar.TabIndex = 2;
            this.btCancelar.Text = "&Cancelar";
            this.btCancelar.UseVisualStyleBackColor = true;
            this.btCancelar.Click += new System.EventHandler(this.btCancelar_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(100, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 77);
            this.label1.TabIndex = 4;
            this.label1.Text = "Já existe um arquivo com o mesmo nome. O que deseja fazer?";
            // 
            // fmOverwrite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btCancelar;
            this.ClientSize = new System.Drawing.Size(372, 122);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btCancelar);
            this.Controls.Add(this.btRenomear);
            this.Controls.Add(this.btSubstituir);
            this.Controls.Add(this.pic);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.Name = "fmOverwrite";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Arquivo existente";
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pic;
        private System.Windows.Forms.Button btSubstituir;
        private System.Windows.Forms.Button btRenomear;
        private System.Windows.Forms.Button btCancelar;
        private System.Windows.Forms.Label label1;
    }
}