using System;
using Microsoft.VisualBasic;
using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Editor_de_Grafos
{
    public class Aresta
    {
        private int peso;
        private Color cor;
        Panel ed;
        private ContextMenuStrip menu;

        public Aresta(int peso, Color cor, Panel ed)
        {
            this.peso = peso;
            this.cor = cor;
            this.ed = ed;

            // Criar o menu de contexto
            menu = new ContextMenuStrip();
            menu.Items.Add(new ToolStripMenuItem("Definir Peso", null, (sender, e) =>
            {
                string input = Interaction.InputBox("Digite um novo peso para aresta:", "Definir Peso");
                if (!string.IsNullOrEmpty(input))
                {
                    try
                    {
                        int novoP = int.Parse(input);
                        if (novoP > 0)
                        {
                            this.setPeso(novoP);
                        }
                        else
                        {
                            MessageBox.Show("O peso deve ser um número positivo!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Digite um valor numérico válido!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }));
        }

        // Retorna o menu de contexto
        public ContextMenuStrip GetContextMenu()
        {
            return menu;
        }

        /* DEFINE O PESO */
        public void setPeso(int peso)
        {
            this.peso = peso;
            ed.Refresh();
        }

        /* RETORNA O PESO */
        public int getPeso()
        {
            return this.peso;
        }

        /* DEFINE A COR DA ARESTA */
        public void setCor(Color cor)
        {
            this.cor = cor;
            ed.Refresh();
        }

        /* RETORNA A COR DA ARESTA */
        public Color getCor()
        {
            return this.cor;
        }

        public void setCorPadrao()
        {
            this.setCor(Color.DeepPink);
        }
    }
}
