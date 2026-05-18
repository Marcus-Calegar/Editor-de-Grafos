using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Editor_de_Grafos
{
    public partial class Editor : Form
    {
        public Editor()
        {
            InitializeComponent();            
        }

        #region Botoes de Algoritmo do Menu
        private void BtParesOrd_Click(object sender, EventArgs e)
        {
            string pares = g.ParesOrdenados();
            MessageBox.Show(pares, "Pares Ordenados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtGrafoEuleriano_Click(object sender, EventArgs e)
        {
            if(g.IsEuleriano())
                MessageBox.Show("O grafo e Euleriano!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("O grafo não e Euleriano!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtGrafoUnicursal_Click(object sender, EventArgs e)
        {
            if (g.IsUnicursal())
                MessageBox.Show("O grafo e Unicursal!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("O grafo não e Unicursal!", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtBuscaProfundidade_Click(object sender, EventArgs e)
        {
            g.ProfundidadeToolStrip();
            MessageBox.Show("Algoritimo finalizado");
        }

        #endregion --------------------------------------------------------------------------------------------------

        #region botoes restantes do menu

        private void BtNovo_Click(object sender, EventArgs e)
        {
            g.limpar();
        }

        private void BtAbrir_Click(object sender, EventArgs e)
        {
            if(OPFile.ShowDialog() == DialogResult.OK)
            {
                g.abrirArquivo(OPFile.FileName);
                g.Refresh();
            }
        }

        private void BtSalvar_Click(object sender, EventArgs e)
        {
            if(SVFile.ShowDialog() == DialogResult.OK)
            {
                g.SalvarArquivo(SVFile.FileName);
            }
        }

        private void BtSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtPeso_Click(object sender, EventArgs e)
        {
            if(BtPeso.Checked)
            {
                BtPeso.Checked = false;
                g.setExibirPesos(false);

            }
            else
            {
                BtPeso.Checked = true;
                g.setExibirPesos(true);
            }
            g.Refresh();
        }

        private void BtPesoAleatorio_Click(object sender, EventArgs e)
        {
            if(BtPesoAleatorio.Checked)
            {
                BtPesoAleatorio.Checked = false;
                g.setPesosAleatorios(false);
            }
            else
            {
                BtPesoAleatorio.Checked = true;
                g.setPesosAleatorios(true);
            }
        }

        private void BtSobre_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Editor de Grafos - 2026/1\n\n" +
                "Desenvolvido por:\nNatan Macedo de Magalhaes\n" +
                "Prof. Virgilio Borges de Oliveira\n" +
                "72500549 - MARCUS VINICIUS CALEGAR(co-autor)\n\n" + 
                "Algoritmos e Estruturas de Dados II\nFaculdade COTEMIG\nSomente para fins didáticos.", "Sobre o Editor de Grafos...", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion --------------------------------------------------------------------------------------------------

        private void completarGrafoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.CompletarGrafo();
            g.setVerticeMarcado(null);
        }

        private void corPadraoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.setCorPadrao();
        }

        private void buscaEmLarguraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.LarguraToolStrip();
            MessageBox.Show("Algoritmo finalizado");
        }

        private void éÁrvoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string msg = g.IsArvoeToolStrip() ? "é" : "nâo é";
            MessageBox.Show($"O grafo {msg} árvore!");
        }

        private void árvoreGeradoraMínimaAGMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.AGM(0);
            MessageBox.Show("Algoritmo finalizado!");
        }

        private void caminhoMinimoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCaminhoMinimo formCaminho = new FormCaminhoMinimo();

            if (formCaminho.ShowDialog(this) == DialogResult.OK)
            {
                int? verticeInicio = formCaminho.GetVerticeInicio();
                int? verticeFim = formCaminho.GetVerticeFim();

                if (verticeInicio.HasValue && verticeFim.HasValue)
                {
                    g.CaminhoMinimo(verticeInicio.Value, verticeFim.Value);
                    MessageBox.Show(g.CaminhoMinimoResultado, "Resultado - Caminho Minimo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void numeroCromaticoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            g.NumeroCromatico();
        }
    }
}
