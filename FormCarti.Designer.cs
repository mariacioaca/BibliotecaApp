namespace BibliotecaApp
{
    partial class FormCarti
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtNrDisponibile = new System.Windows.Forms.TextBox();
            this.txtNrExemplare = new System.Windows.Forms.TextBox();
            this.txtISBN = new System.Windows.Forms.TextBox();
            this.txtTitlu = new System.Windows.Forms.TextBox();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnIncarca = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.listBoxCarti = new System.Windows.Forms.ListBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.stergeCarteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salveazaListaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.curataCampuriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listBoxFavorite = new System.Windows.Forms.ListBox();
            this.carteControl1 = new BibliotecaApp.CarteControl();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(184, 175);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "&Id";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(175, 214);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "&Titlu";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(171, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "&Autor";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(172, 288);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "&ISBN";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(145, 326);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "&Nr. exemplare:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(146, 366);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 20);
            this.label6.TabIndex = 5;
            this.label6.Text = "Nr. &disponibile";
            // 
            // txtNrDisponibile
            // 
            this.txtNrDisponibile.Location = new System.Drawing.Point(267, 366);
            this.txtNrDisponibile.Name = "txtNrDisponibile";
            this.txtNrDisponibile.Size = new System.Drawing.Size(210, 26);
            this.txtNrDisponibile.TabIndex = 6;
            // 
            // txtNrExemplare
            // 
            this.txtNrExemplare.Location = new System.Drawing.Point(267, 326);
            this.txtNrExemplare.Name = "txtNrExemplare";
            this.txtNrExemplare.Size = new System.Drawing.Size(210, 26);
            this.txtNrExemplare.TabIndex = 7;
            // 
            // txtISBN
            // 
            this.txtISBN.Location = new System.Drawing.Point(267, 288);
            this.txtISBN.Name = "txtISBN";
            this.txtISBN.Size = new System.Drawing.Size(210, 26);
            this.txtISBN.TabIndex = 8;
            // 
            // txtTitlu
            // 
            this.txtTitlu.Location = new System.Drawing.Point(267, 208);
            this.txtTitlu.Name = "txtTitlu";
            this.txtTitlu.Size = new System.Drawing.Size(210, 26);
            this.txtTitlu.TabIndex = 9;
            // 
            // txtAutor
            // 
            this.txtAutor.Location = new System.Drawing.Point(267, 245);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.Size = new System.Drawing.Size(210, 26);
            this.txtAutor.TabIndex = 10;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(267, 176);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(210, 26);
            this.txtId.TabIndex = 11;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(29, 427);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(161, 66);
            this.btnAdauga.TabIndex = 12;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(203, 427);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(161, 66);
            this.btnSalveaza.TabIndex = 13;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnIncarca
            // 
            this.btnIncarca.Location = new System.Drawing.Point(377, 427);
            this.btnIncarca.Name = "btnIncarca";
            this.btnIncarca.Size = new System.Drawing.Size(161, 66);
            this.btnIncarca.TabIndex = 14;
            this.btnIncarca.Text = "Incarca";
            this.btnIncarca.UseVisualStyleBackColor = true;
            this.btnIncarca.Click += new System.EventHandler(this.btnIncarca_Click);
            // 
            // btnSterge
            // 
            this.btnSterge.Location = new System.Drawing.Point(551, 427);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Size = new System.Drawing.Size(161, 66);
            this.btnSterge.TabIndex = 15;
            this.btnSterge.Text = "Sterge";
            this.btnSterge.UseVisualStyleBackColor = true;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);
            // 
            // listBoxCarti
            // 
            this.listBoxCarti.ContextMenuStrip = this.contextMenuStrip1;
            this.listBoxCarti.FormattingEnabled = true;
            this.listBoxCarti.ItemHeight = 20;
            this.listBoxCarti.Location = new System.Drawing.Point(614, 12);
            this.listBoxCarti.Name = "listBoxCarti";
            this.listBoxCarti.Size = new System.Drawing.Size(252, 244);
            this.listBoxCarti.TabIndex = 16;
            this.listBoxCarti.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBoxCarti_MouseDown);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stergeCarteToolStripMenuItem,
            this.salveazaListaToolStripMenuItem,
            this.curataCampuriToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(241, 133);
            // 
            // stergeCarteToolStripMenuItem
            // 
            this.stergeCarteToolStripMenuItem.Name = "stergeCarteToolStripMenuItem";
            this.stergeCarteToolStripMenuItem.Size = new System.Drawing.Size(240, 32);
            this.stergeCarteToolStripMenuItem.Text = "Sterge carte";
            this.stergeCarteToolStripMenuItem.Click += new System.EventHandler(this.stergeCarteToolStripMenuItem_Click);
            // 
            // salveazaListaToolStripMenuItem
            // 
            this.salveazaListaToolStripMenuItem.Name = "salveazaListaToolStripMenuItem";
            this.salveazaListaToolStripMenuItem.Size = new System.Drawing.Size(240, 32);
            this.salveazaListaToolStripMenuItem.Text = "Salveaza lista";
            this.salveazaListaToolStripMenuItem.Click += new System.EventHandler(this.salveazaListaToolStripMenuItem_Click);
            // 
            // curataCampuriToolStripMenuItem
            // 
            this.curataCampuriToolStripMenuItem.Name = "curataCampuriToolStripMenuItem";
            this.curataCampuriToolStripMenuItem.Size = new System.Drawing.Size(240, 32);
            this.curataCampuriToolStripMenuItem.Text = "Curata campuri";
            this.curataCampuriToolStripMenuItem.Click += new System.EventHandler(this.curataCampuriToolStripMenuItem_Click);
            // 
            // listBoxFavorite
            // 
            this.listBoxFavorite.AllowDrop = true;
            this.listBoxFavorite.FormattingEnabled = true;
            this.listBoxFavorite.ItemHeight = 20;
            this.listBoxFavorite.Location = new System.Drawing.Point(900, 12);
            this.listBoxFavorite.Name = "listBoxFavorite";
            this.listBoxFavorite.Size = new System.Drawing.Size(233, 244);
            this.listBoxFavorite.TabIndex = 18;
            this.listBoxFavorite.DragDrop += new System.Windows.Forms.DragEventHandler(this.listBoxFavorite_DragDrop);
            this.listBoxFavorite.DragEnter += new System.Windows.Forms.DragEventHandler(this.listBoxFavorite_DragEnter);
            this.listBoxFavorite.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listBoxFavorite_MouseDown);
            // 
            // carteControl1
            // 
            this.carteControl1.Location = new System.Drawing.Point(766, 310);
            this.carteControl1.Name = "carteControl1";
            this.carteControl1.Size = new System.Drawing.Size(228, 183);
            this.carteControl1.TabIndex = 19;
            // 
            // FormCarti
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1145, 567);
            this.Controls.Add(this.carteControl1);
            this.Controls.Add(this.listBoxFavorite);
            this.Controls.Add(this.listBoxCarti);
            this.Controls.Add(this.btnSterge);
            this.Controls.Add(this.btnIncarca);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.txtAutor);
            this.Controls.Add(this.txtTitlu);
            this.Controls.Add(this.txtISBN);
            this.Controls.Add(this.txtNrExemplare);
            this.Controls.Add(this.txtNrDisponibile);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.KeyPreview = true;
            this.Name = "FormCarti";
            this.Text = "FormCarti";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormCarti_KeyDown);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtNrDisponibile;
        private System.Windows.Forms.TextBox txtNrExemplare;
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.TextBox txtTitlu;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnIncarca;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.ListBox listBoxCarti;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem stergeCarteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salveazaListaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem curataCampuriToolStripMenuItem;
        private System.Windows.Forms.ListBox listBoxFavorite;
        private CarteControl carteControl1;
    }
}