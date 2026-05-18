using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Editor_de_Grafos
{
    public class Grafo : GrafoBase, iGrafo
    {
        public bool[] visitado;

        public void AGM(int v)
        {
            if (this.getN() <= 1)
                return;

            this.setCorPadrao();

            bool[] emAGM = new bool[this.getN()];

            // Depois de muito quebrar a cabeca, decidi usar uma lista de int para guardar as arestas, ao inves de uma lista de objetos Aresta.
            // Decidi fazer isso pq a classe de aresta nao tem os vertices que ela esta ligada, com a minha expressao eu consigo isso (eu estava com preguica de modificar a classe)
            // usei uma expressao matematica pra guardar ambos os indices (i * N + j).
            // fazendo a divisao inteira por N, consigo o indice i
            // fazendo o modulo por N, consigo o indice j

            List<int> arestas = new List<int>();
            for (int i = 0; i < this.getN(); i++)
                for (int j = i + 1; j < this.getN(); j++)
                    if (this.getAresta(i, j) != null)
                        arestas.Add(i * this.getN() + j);

            arestas.Sort((a, b) =>
            {
                // A
                int i1 = a / this.getN();
                int j1 = a % this.getN();
                // B
                int i2 = b / this.getN();
                int j2 = b % this.getN();
                return this.getAresta(i1, j1).getPeso().CompareTo(this.getAresta(i2, j2).getPeso());
            });

            int cont = 0;
            for (int idx = 0; idx < arestas.Count && cont < this.getN() - 1; idx++)
            {
                int i = arestas[idx] / this.getN();
                int j = arestas[idx] % this.getN();
                if (!(emAGM[i] && emAGM[j]))
                {
                    this.getAresta(i, j).setCor(Color.LimeGreen);
                    this.getVertice(i).setCor(Color.LimeGreen);
                    this.getVertice(j).setCor(Color.LimeGreen);
                    emAGM[i] = true;
                    emAGM[j] = true;
                    cont++;
                    Thread.Sleep(450);
                    this.Refresh();
                }
            }
        }

        public string CaminhoMinimoResultado { get; set; }

        public void CaminhoMinimo(int i, int j)
        {
            int n = this.getN();

            int[] distancia = new int[n];
            int[] antecessor = new int[n];
            bool[] visitado = new bool[n];

            for (int k = 0; k < n; k++)
            {
                distancia[k] = int.MaxValue;
                antecessor[k] = -1;
                visitado[k] = false;
            }

            distancia[i] = 0;

            for (int cont = 0; cont < n - 1; cont++)
            {
                int u = -1;
                int menorDist = int.MaxValue;

                for (int v = 0; v < n; v++)
                {
                    if (!visitado[v] && distancia[v] < menorDist)
                    {
                        menorDist = distancia[v];
                        u = v;
                    }
                }

                if (u == -1 || distancia[u] == int.MaxValue)
                    break;

                visitado[u] = true;

                for (int v = 0; v < n; v++)
                {
                    Aresta aresta = this.getAresta(u, v);
                    if (aresta != null && !visitado[v])
                    {
                        int novaDistancia = distancia[u] + aresta.getPeso();
                        if (novaDistancia < distancia[v])
                        {
                            distancia[v] = novaDistancia;
                            antecessor[v] = u;
                        }
                    }
                }
            }

            List<int> caminho = new List<int>();
            int atual = j;
            while (atual != -1)
            {
                caminho.Insert(0, atual);
                atual = antecessor[atual];
            }

            VisualizarCaminho(caminho, distancia[j]);

            string resultado = "Caminho mínimo encontrado!\n" +
                                "Distância total: " + distancia[j] + "\n" +
                                "Caminho: ";

            for (int k = 0; k < caminho.Count; k++)
            {
                resultado += this.getVertice(caminho[k]).getRotulo();
                if (k < caminho.Count - 1)
                    resultado += " -> ";
            }

            CaminhoMinimoResultado = resultado.ToString();
        }

        private void VisualizarCaminho(List<int> caminho, int distanciaTotal)
        {
            this.setCorPadrao();

            for (int i = 0; i < caminho.Count; i++)
            {
                this.getVertice(caminho[i]).setCor(Color.LimeGreen);

                if (i < caminho.Count - 1)
                {
                    int u = caminho[i];
                    int v = caminho[i + 1];
                    Aresta aresta = this.getAresta(u, v);
                    if (aresta != null)
                    {
                        aresta.setCor(Color.LimeGreen);
                        this.getVertice(u).setCor(Color.LimeGreen);
                        this.getVertice(v).setCor(Color.LimeGreen);
                    }
                }

                Thread.Sleep(200);
                this.Refresh();
            }
        }

        public void CompletarGrafo()
        {
            Random r = new Random();
            for (int i = 0; i < this.getN(); i++)
            {
                for (int j = 0; j < this.getN(); j++)
                {
                    if (this.getAresta(i, j) == null && i != j)
                    {
                        if (this.getPesosAleatorios())
                            this.setAresta(i, j, r.Next(1, 100));
                        else
                            this.setAresta(i, j, 1);
                    }
                }
            }
        }

        public bool IsEuleriano()
        {
            for (int i = 0; i < this.getN(); i++)
            {
                if (grau(i) % 2 != 0)
                {
                    return false;
                }
            }
            return true;
        }

        public bool IsUnicursal()
        {
            int qtdeImpar = 0;
            for (int i = 0; i < this.getN(); i++)
            {
                if (grau(i) % 2 != 0)
                {
                    qtdeImpar++;
                }
            }

            return qtdeImpar == 2 ? true : false;
        }

        public void LarguraToolStrip()
        {
            if (vertices.Count > 1)
            {
                Vertice vertice = getVertice(0);
                if (this.getVerticeMarcado() != null)
                {
                    vertice = this.getVerticeMarcado();
                }
                this.setCorPadrao();
                this.Largura(vertice.getNum());
            }
        }

        public void Largura(int v)
        {
            this.visitado = new bool[this.getN()];
            Fila fila = new Fila(this.getN());
            fila.enfileirar(v);
            this.getVertice(v).setCor(Color.Gold);
            Thread.Sleep(350);

            while (!fila.vazia())
            {
                int atual = fila.desenfileirar();


                for (int i = 0; i < getN(); i++)
                {
                    if (this.getAresta(atual, i) != null && !visitado[i])
                    {
                        visitado[i] = true;

                        this.getVertice(i).setCor(Color.Gold);
                        this.getAresta(atual, i).setCor(Color.Gold);
                        fila.enfileirar(i);

                        Refresh();
                        Thread.Sleep(350);
                    }
                }
            }
        }

        public void NumeroCromatico()
        {
            int[] corVertice = new int[getN()];
            for (int i = 0; i < getN(); i++)
            {
                corVertice[i] = -1;
            }

            bool[] disponivel = new bool[getN()];

            Color[] paletaCores = new Color[]
            {
                Color.Chartreuse, Color.LightBlue, Color.Orange, Color.Pink,
                Color.Yellow, Color.Orchid, Color.MediumTurquoise, Color.Tomato,
                Color.Aquamarine, Color.SandyBrown, Color.LightCoral, Color.Violet
            };

            corVertice[0] = 0;

            getVertice(0).setCor(paletaCores[0 % paletaCores.Length]);
            this.Refresh();
            Thread.Sleep(300);

            for (int u = 1; u < getN(); u++)
            {
                for (int c = 0; c < getN(); c++)
                {
                    disponivel[c] = true;
                }

                for (int i = 0; i < getN(); i++)
                {
                    if (getAresta(u, i) != null || getAresta(i, u) != null)
                    {
                        if (corVertice[i] != -1)
                        {
                            disponivel[corVertice[i]] = false;
                        }
                    }
                }

                int corEscolhida;
                for (corEscolhida = 0; corEscolhida < getN(); corEscolhida++)
                {
                    if (disponivel[corEscolhida])
                    {
                        break;
                    }
                }

                corVertice[u] = corEscolhida;

                getVertice(u).setCor(paletaCores[corEscolhida % paletaCores.Length]);
                this.Refresh();
                Thread.Sleep(300);
            }

            int maxCor = -1;
            for (int i = 0; i < getN(); i++)
            {
                if (corVertice[i] > maxCor)
                {
                    maxCor = corVertice[i];
                }
            }
            int numeroCromatico = maxCor + 1;

            MessageBox.Show($"O numero cromatico estimado para este grafo e: {numeroCromatico}",
                            "Resultado da Coloração", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public String ParesOrdenados()
        {
            string conj = "";
            for (int i = 0; i < this.getN(); i++)
            {
                for (int j = 0; j < this.getN(); j++)
                {
                    if (this.getAresta(i, j) != null)
                    {
                        conj += $"({this.getVertice(i).getRotulo()},{this.getVertice(j).getRotulo()}); ";
                    }
                }
            }
            conj = conj.Remove(conj.LastIndexOf(';'), 1);

            return "E={ " + conj + " }";
        }
        public void ProfundidadeToolStrip()
        {
            this.visitado = new bool[getN()];
            if (vertices.Count > 1)
            {
                Vertice vertice = getVertice(0);
                if (this.getVerticeMarcado() != null)
                {
                    vertice = this.getVerticeMarcado();
                }

                this.setCorPadrao();
                Profundidade(vertice.getNum());
            }
        }
        public void Profundidade(int v)
        {
            this.visitado[v] = true;
            this.getVertice(v).setCor(Color.Gold);

            for (int i = 0; i < getN(); i++)
            {
                Aresta aresta = this.getAresta(v, i);
                if (aresta != null && !this.visitado[i])
                {
                    aresta.setCor(Color.Gold);
                    Thread.Sleep(500);
                    Profundidade(i);
                }
            }
        }

        public bool IsArvoeToolStrip()
        {
            this.visitado = new bool[getN()];
            if (vertices.Count == 0)
                return false;
            Vertice vertice = getVertice(0);
            if (this.getVerticeMarcado() != null)
            {
                vertice = this.getVerticeMarcado();
            }

            return this.IsArvore(0);
        }

        public bool IsArvore(int v)
        {
            Fila fila = new Fila(this.getN());
            this.visitado = new bool[this.getN()];
            this.visitado[v] = true;
            int visitas = 0;
            fila.enfileirar(v);

            if (this.getN() == 1 && this.getQtdeArestas() == 0)
                return true;

            if (this.getQtdeArestas() != this.getN() - 1)
                return false;

            while (!fila.vazia())
            {
                v = fila.desenfileirar();
                visitas++;
                for (int i = 0; i < getN(); i++)
                {
                    if (this.getAresta(v, i) != null && !visitado[i])
                    {
                        visitado[i] = true;
                        fila.enfileirar(i);
                    }
                }
            }
            return visitas == getN();
        }
    }
}
