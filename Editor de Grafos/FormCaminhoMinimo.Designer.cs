using System.Windows.Forms;

namespace Editor_de_Grafos
{
    partial class FormCaminhoMinimo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelInicio = new System.Windows.Forms.Label();
            this.comboBoxInicio = new System.Windows.Forms.ComboBox();
            this.labelFim = new System.Windows.Forms.Label();
            this.comboBoxFim = new System.Windows.Forms.ComboBox();
            this.BtOk = new System.Windows.Forms.Button();
            this.BtCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelInicio
            // 
            this.labelInicio.AutoSize = true;
            this.labelInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInicio.Location = new System.Drawing.Point(20, 20);
            this.labelInicio.Name = "labelInicio";
            this.labelInicio.Size = new System.Drawing.Size(52, 17);
            this.labelInicio.TabIndex = 0;
            this.labelInicio.Text = "Início:";
            // 
            // comboBoxInicio
            // 
            this.comboBoxInicio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxInicio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxInicio.FormattingEnabled = true;
            this.comboBoxInicio.Location = new System.Drawing.Point(80, 17);
            this.comboBoxInicio.Name = "comboBoxInicio";
            this.comboBoxInicio.Size = new System.Drawing.Size(200, 24);
            this.comboBoxInicio.TabIndex = 1;
            this.comboBoxInicio.SelectedIndexChanged += new System.EventHandler(this.ComboBoxInicio_SelectedIndexChanged);
            // 
            // labelFim
            // 
            this.labelFim.AutoSize = true;
            this.labelFim.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFim.Location = new System.Drawing.Point(20, 65);
            this.labelFim.Name = "labelFim";
            this.labelFim.Size = new System.Drawing.Size(40, 17);
            this.labelFim.TabIndex = 2;
            this.labelFim.Text = "Fim:";
            // 
            // comboBoxFim
            // 
            this.comboBoxFim.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxFim.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxFim.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxFim.FormattingEnabled = true;
            this.comboBoxFim.Location = new System.Drawing.Point(80, 62);
            this.comboBoxFim.Name = "comboBoxFim";
            this.comboBoxFim.Size = new System.Drawing.Size(200, 24);
            this.comboBoxFim.TabIndex = 3;
            this.comboBoxFim.SelectedIndexChanged += new System.EventHandler(this.ComboBoxFim_SelectedIndexChanged);
            // 
            // BtOk
            // 
            this.BtOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtOk.Location = new System.Drawing.Point(80, 110);
            this.BtOk.Name = "BtOk";
            this.BtOk.Size = new System.Drawing.Size(90, 30);
            this.BtOk.TabIndex = 4;
            this.BtOk.Text = "OK";
            this.BtOk.UseVisualStyleBackColor = true;
            this.BtOk.Click += new System.EventHandler(this.BtOk_Click);
            // 
            // BtCancelar
            // 
            this.BtCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtCancelar.Location = new System.Drawing.Point(190, 110);
            this.BtCancelar.Name = "BtCancelar";
            this.BtCancelar.Size = new System.Drawing.Size(90, 30);
            this.BtCancelar.TabIndex = 5;
            this.BtCancelar.Text = "Cancelar";
            this.BtCancelar.UseVisualStyleBackColor = true;
            this.BtCancelar.Click += new System.EventHandler(this.BtCancelar_Click);
            // 
            // FormCaminhoMinimo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(310, 160);
            this.Controls.Add(this.labelInicio);
            this.Controls.Add(this.comboBoxInicio);
            this.Controls.Add(this.labelFim);
            this.Controls.Add(this.comboBoxFim);
            this.Controls.Add(this.BtOk);
            this.Controls.Add(this.BtCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCaminhoMinimo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Caminho Mínimo - Selecionar Vértices";
            this.Load += new System.EventHandler(this.FormCaminhoMinimo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelInicio;
        private System.Windows.Forms.ComboBox comboBoxInicio;
        private System.Windows.Forms.Label labelFim;
        private System.Windows.Forms.ComboBox comboBoxFim;
        private System.Windows.Forms.Button BtOk;
        private System.Windows.Forms.Button BtCancelar;
    }
}
