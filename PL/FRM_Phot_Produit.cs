using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GestionDeStock.PL
{
    public partial class FRM_Phot_Produit : Form
    {
        public FRM_Phot_Produit()
        {
            InitializeComponent();
        }

        private void btnquitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
