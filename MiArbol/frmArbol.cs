using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiArbol
{
    public partial class frmArbol : Form
    {
        public object Hijos { get; private set; }

        public frmArbol()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)

        {

            TreeNode nodoRaiz = new TreeNode($"{tbNodo.Text}");
            for (int i = 1; i <= Convert.ToInt32(Hijos); i++)
            {
                TreeNode nodoHijo = new TreeNode($"Hijo {i}");
                nodoRaiz.Nodes.Add(nodoHijo);
                tvNodo.Nodes.Add(nodoRaiz);
                tvNodo.ExpandAll();
        }
    }

        private void tvNodo_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (e.Node == tvNodo.SelectedNode)
            {
                e.Graphics.FillRectangle(Brushes.BlueViolet, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, tvNodo.Font, e.Bounds, Color.White, TextFormatFlags.Default);
            }
            else
            {
                e.DrawDefault = true;
            }
        }
    }
}
