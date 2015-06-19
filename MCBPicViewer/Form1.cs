using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.IO;

namespace MCBPicViewer
{
    public partial class Form1 : Form
    {

        private readonly string appDir;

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
            var dirs = Directory.GetDirectories(appDir);
            cbDirs.Items.Add("(Nenhum)");
            foreach (var dir in dirs)
            {
                // ReSharper disable AssignNullToNotNullAttribute
                cbDirs.Items.Add(Path.GetFileName(dir));
                cbCpy.Items.Add(Path.GetFileName(dir));
                // ReSharper restore AssignNullToNotNullAttribute
            }
            cbDirs.SelectedIndex = 0;
        }

        private void FillFiles()
        {
            var pathFiles = cbDirs.SelectedIndex == 0 ?
                appDir :
                Path.Combine(appDir, cbDirs.Text);

            var files = new List<string>();
            files.AddRange(Directory.GetFiles(pathFiles, "*.jp*g"));
            files.AddRange(Directory.GetFiles(pathFiles, "*.avi"));
            files.AddRange(Directory.GetFiles(pathFiles, "*.mp*g"));
            files.AddRange(Directory.GetFiles(pathFiles, "*.wmv"));
            files.AddRange(Directory.GetFiles(pathFiles, "*.flv"));

            lsFiles.DataSource = null;
            lsFiles.DataSource = files.Select(Path.GetFileName).ToList();
            lbCount.Text = lsFiles.Items.Count.ToString("D5");
        }

        private void cbDirs_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillFiles();
        }

        private void FillPicture()
        {
            if (lsFiles.SelectedIndex == -1)
            {
                pic.Image = null;
                return;
            }
            try
            {
                var pathFile = GetSelectedFile();
                pic.ImageLocation = pathFile;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string GetSelectedFile()
        {
            return Path.Combine(cbDirs.SelectedIndex == 0 ?
                appDir :
                Path.Combine(appDir, cbDirs.Text), lsFiles.Text);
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
            var sel = lsFiles.SelectedIndex;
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
            var selText = cbDirs.Text;
            FillDirs();
            var sel = cbDirs.Items.IndexOf(selText);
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
                var origem = GetSelectedFile();
                var destino = GetPathCopy(lsFiles.Text);

                // ReSharper disable AssignNullToNotNullAttribute
                if (!Directory.Exists(Path.GetDirectoryName(destino)))
                    Directory.CreateDirectory(Path.GetDirectoryName(destino));
                else if (File.Exists(destino))
                {
                    var fm = new fmOverwrite { FileName = destino };
                    switch (fm.ShowDialog())
                    {
                        case DialogResult.OK:
                            File.Delete(destino);
                            break;
                        case DialogResult.Retry:
                            var fl = Path.GetFileNameWithoutExtension(destino);
                            var ex = Path.GetExtension(destino);
                            var dr = Path.GetDirectoryName(destino);
                            var newName =
                                String.Format("{0}_{1}{2}", fl,
                                DateTime.Now.ToString("yyyyMMddHHmmss"),
                                ex);
                            destino = Path.Combine(dr, newName);
                            break;
                        default:
                            return;
                    }
                }
                // ReSharper restore AssignNullToNotNullAttribute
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
            switch (e.KeyCode)
            {
                case Keys.Down:
                case Keys.Up:
                    if (lsFiles.Focused) return;
                    lsFiles.Focus();
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    Close();
                    break;
                default:
                    if (!cbCpy.Focused)
                    {
                        cbCpy.Focus();
                        e.Handled = true;
                    }
                    break;
            }
        }
    }
}
