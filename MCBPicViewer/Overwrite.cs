using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MCBPicViewer
{
    public partial class fmOverwrite : Form
    {

        public string FileName
        {
            get { return pic.ImageLocation; }
            set { pic.ImageLocation = value; }
        }

        public fmOverwrite()
        {
            InitializeComponent();
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btSubstituir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btRenomear_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Retry;
        }
    }
}
