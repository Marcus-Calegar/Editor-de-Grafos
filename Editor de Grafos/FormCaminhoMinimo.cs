using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;

namespace Editor_de_Grafos
{
    public partial class FormCaminhoMinimo : Form
    {
        private int? verticeInicio;
        private int? verticeFim;

        public FormCaminhoMinimo()
        {
            InitializeComponent();
            verticeInicio = null;
            verticeFim = null;
        }

        private void AtualizarComboBoxVertices()
        {
            comboBoxInicio.Items.Clear();
            comboBoxFim.Items.Clear();

            if (GrafoBase.vertices != null)
            {
                foreach (Vertice v in GrafoBase.vertices)
                {
                    comboBoxInicio.Items.Add(v.getRotulo());
                    comboBoxFim.Items.Add(v.getRotulo());
                }
            }
        }

        private void FormCaminhoMinimo_Load(object sender, EventArgs e)
        {
            AtualizarComboBoxVertices();
        }

        private void ComboBoxInicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxInicio.SelectedIndex >= 0)
            {
                verticeInicio = comboBoxInicio.SelectedIndex;
            }
        }

        private void ComboBoxFim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxFim.SelectedIndex >= 0)
            {
                verticeFim = comboBoxFim.SelectedIndex;
            }
        }

        private void BtOk_Click(object sender, EventArgs e)
        {
            if (verticeInicio == null || verticeFim == null)
            {
                MessageBox.Show("Selecione os vértices de início e fim!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (verticeInicio == verticeFim)
            {
                MessageBox.Show("Os vértices de início e fim devem ser diferentes!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        public int? GetVerticeInicio()
        {
            return verticeInicio;
        }

        public int? GetVerticeFim()
        {
            return verticeFim;
        }
    }
}
