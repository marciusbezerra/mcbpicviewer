namespace MCBPicViewer
{
    partial class Form1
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lbCount = new System.Windows.Forms.Label();
            this.pic = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lsFiles = new System.Windows.Forms.ListBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cbCpy = new System.Windows.Forms.ComboBox();
            this.btCopiar = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbDirs = new System.Windows.Forms.ComboBox();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.lbCount);
            this.splitContainer1.Panel1.Controls.Add(this.pic);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panel2);
            this.splitContainer1.Panel2.Controls.Add(this.panel3);
            this.splitContainer1.Panel2.Controls.Add(this.panel1);
            this.splitContainer1.Size = new System.Drawing.Size(919, 496);
            this.splitContainer1.SplitterDistance = 832;
            this.splitContainer1.TabIndex = 2;
            // 
            // lbCount
            // 
            this.lbCount.AutoSize = true;
            this.lbCount.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCount.ForeColor = System.Drawing.Color.White;
            this.lbCount.Location = new System.Drawing.Point(8, 8);
            this.lbCount.Name = "lbCount";
            this.lbCount.Size = new System.Drawing.Size(54, 22);
            this.lbCount.TabIndex = 1;
            this.lbCount.Text = "0000";
            // 
            // pic
            // 
            this.pic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pic.Location = new System.Drawing.Point(0, 0);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(832, 496);
            this.pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic.TabIndex = 0;
            this.pic.TabStop = false;
            this.pic.UseWaitCursor = true;
            this.pic.WaitOnLoad = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lsFiles);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 23);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(83, 409);
            this.panel2.TabIndex = 1;
            // 
            // lsFiles
            // 
            this.lsFiles.BackColor = System.Drawing.Color.Black;
            this.lsFiles.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lsFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsFiles.ForeColor = System.Drawing.Color.White;
            this.lsFiles.FormattingEnabled = true;
            this.lsFiles.Location = new System.Drawing.Point(0, 0);
            this.lsFiles.Name = "lsFiles";
            this.lsFiles.Size = new System.Drawing.Size(83, 409);
            this.lsFiles.TabIndex = 0;
            this.lsFiles.SelectedIndexChanged += new System.EventHandler(this.lsFiles_SelectedIndexChanged);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.cbCpy);
            this.panel3.Controls.Add(this.btCopiar);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 432);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(83, 64);
            this.panel3.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Copiar:";
            // 
            // cbCpy
            // 
            this.cbCpy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.cbCpy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbCpy.BackColor = System.Drawing.Color.Black;
            this.cbCpy.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cbCpy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbCpy.ForeColor = System.Drawing.Color.Yellow;
            this.cbCpy.FormattingEnabled = true;
            this.cbCpy.Location = new System.Drawing.Point(0, 16);
            this.cbCpy.Name = "cbCpy";
            this.cbCpy.Size = new System.Drawing.Size(83, 21);
            this.cbCpy.Sorted = true;
            this.cbCpy.TabIndex = 1;
            this.cbCpy.Enter += new System.EventHandler(this.cbCpy_Enter);
            this.cbCpy.Leave += new System.EventHandler(this.cbCpy_Leave);
            // 
            // btCopiar
            // 
            this.btCopiar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btCopiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btCopiar.ForeColor = System.Drawing.Color.White;
            this.btCopiar.Location = new System.Drawing.Point(0, 37);
            this.btCopiar.Name = "btCopiar";
            this.btCopiar.Size = new System.Drawing.Size(83, 27);
            this.btCopiar.TabIndex = 3;
            this.btCopiar.Text = "Copiar";
            this.btCopiar.UseVisualStyleBackColor = true;
            this.btCopiar.Click += new System.EventHandler(this.btCopiar_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbDirs);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(83, 23);
            this.panel1.TabIndex = 0;
            // 
            // cbDirs
            // 
            this.cbDirs.BackColor = System.Drawing.Color.Black;
            this.cbDirs.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbDirs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDirs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbDirs.ForeColor = System.Drawing.Color.White;
            this.cbDirs.FormattingEnabled = true;
            this.cbDirs.Location = new System.Drawing.Point(0, 0);
            this.cbDirs.Name = "cbDirs";
            this.cbDirs.Size = new System.Drawing.Size(83, 21);
            this.cbDirs.Sorted = true;
            this.cbDirs.TabIndex = 0;
            this.cbDirs.SelectedIndexChanged += new System.EventHandler(this.cbDirs_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(919, 496);
            this.ControlBox = false;
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Opacity = 0.9D;
            this.Text = "MCB Media Organizer";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListBox lsFiles;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbCpy;
        private System.Windows.Forms.ComboBox cbDirs;
        private System.Windows.Forms.PictureBox pic;
        private System.Windows.Forms.Button btCopiar;
        private System.Windows.Forms.Label lbCount;
    }
}

