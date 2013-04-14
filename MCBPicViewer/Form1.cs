using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace MCBPicViewer
{
    public partial class Form1 : Form
    {

        private string appDir;

        public Form1()
        {
            InitializeComponent();
            appDir = Path.GetDirectoryName(Application.ExecutablePath);
            FillDirs();
            FillFiles();
            FillPicture();
        }

        private void FillDirs()
        {
            cbDirs.Items.Clear();
            cbCpy.Items.Clear();
            string[] dirs = Directory.GetDirectories(appDir);
            cbDirs.Items.Add("(Nenhum)");
            foreach (string dir in dirs)
            {
                cbDirs.Items.Add(Path.GetFileName(dir));
                cbCpy.Items.Add(Path.GetFileName(dir));
            }
            cbDirs.SelectedIndex = 0;
        }

        private void FillFiles()
        {
            string pathFiles = String.Empty;
            if (cbDirs.SelectedIndex == 0)
                pathFiles = appDir;
            else
                pathFiles = Path.Combine(appDir, cbDirs.Text);

            List<string> files = new List<string>();
            files.AddRange(Directory.GetFiles(pathFiles, "*.jp*g"));
            files.AddRange(Directory.GetFiles(pathFiles, "*.avi"));
            files.AddRange(Directory.GetFiles(pathFiles, "*.mp*g"));
            files.AddRange(Directory.GetFiles(pathFiles, "*.wmv"));
            files.AddRange(Directory.GetFiles(pathFiles, "*.flv"));
            lsFiles.Items.Clear();
            foreach (string file in files)
            {
                lsFiles.Items.Add(Path.GetFileName(file));
            }
        }

        private void cbDirs_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillFiles();
        }

        private void FillPicture()
        {
            if (lsFiles.SelectedIndex == -1) return;
            try
            {
                string pathFile = String.Empty;

                pathFile = GetSelectedFile();

                pic.ImageLocation = pathFile;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string GetSelectedFile()
        {
            if (cbDirs.SelectedIndex == 0)
                return Path.Combine(appDir, lsFiles.Text);
            else
                return Path.Combine(Path.Combine(appDir, cbDirs.Text), lsFiles.Text);
        }

        private string GetPathCopy(string file)
        {
            return Path.Combine(Path.Combine(appDir, cbCpy.Text), file);
        }

        private void lsFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillPicture();
        }

        private void RefreshFiles()
        {
            int sel = lsFiles.SelectedIndex;
            RefreshDirs();
            FillFiles();
            if (sel == -1) return;
            if (lsFiles.Items.Count == -1) return;
            if (sel < lsFiles.Items.Count)
                lsFiles.SelectedIndex = sel;
            else
                lsFiles.SelectedIndex = lsFiles.Items.Count - 1;
        }

        private void RefreshDirs()
        {
            string selText = cbDirs.Text;
            FillDirs();
            int sel = cbDirs.Items.IndexOf(selText);
            if (sel == -1) return;
            if (cbDirs.Items.Count == -1) return;
            if (sel < cbDirs.Items.Count)
                cbDirs.SelectedIndex = sel;
            else
                cbDirs.SelectedIndex = cbDirs.Items.Count - 1;
        }

        private void btCopiar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lsFiles.SelectedIndex == -1) return;
                if (cbCpy.Text == String.Empty) return;
                string origem = GetSelectedFile();
                string destino = GetPathCopy(lsFiles.Text);

                if (!Directory.Exists(Path.GetDirectoryName(destino)))
                    Directory.CreateDirectory(Path.GetDirectoryName(destino));
                else if (File.Exists(destino))
                {
                    fmOverwrite fm = new fmOverwrite();
                    fm.FileName = destino;
                    switch (fm.ShowDialog())
                    {
                        case DialogResult.OK:
                            File.Delete(destino);
                            break;
                        case DialogResult.Retry:
                            string fl = Path.GetFileNameWithoutExtension(destino);
                            string ex = Path.GetExtension(destino);
                            string dr = Path.GetDirectoryName(destino);
                            string newName =
                                String.Format("{0}_{1}{2}", fl,
                                DateTime.Now.ToString("yyyyMMddHHmmss"),
                                ex);
                            destino = Path.Combine(dr, newName);
                            break;
                        default:
                            return;
                    }
                }
                File.Move(origem, destino);
                RefreshFiles();
                FillPicture();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cbCpy_Enter(object sender, EventArgs e)
        {
            AcceptButton = btCopiar;
        }

        private void cbCpy_Leave(object sender, EventArgs e)
        {
            AcceptButton = null;
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)27)
                Close();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Up) || (e.KeyCode == Keys.Down))
            {
                if (!lsFiles.Focused)
                {
                    lsFiles.Focus();
                    e.Handled = true;
                }
            }
            else if (!cbCpy.Focused)
            {
                cbCpy.Focus();
                e.Handled = true;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {

        }
    }
}
