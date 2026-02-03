using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LanguageTranslator
{
    public partial class instructionLabel : Form
    {
        public instructionLabel()
        {
            InitializeComponent();
        }

        private void spanBtn_Click(object sender, EventArgs e)
        {
            printLabel.Text = "Buen Dia";
        }

        private void italBtn_Click(object sender, EventArgs e)
        {
            printLabel.Text = "Buongiorno";
        }

        private void gerBtn_Click(object sender, EventArgs e)
        {
            printLabel.Text = "Guten Morgen";
        }
    }
}
