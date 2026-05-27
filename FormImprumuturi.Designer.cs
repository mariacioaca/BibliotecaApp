namespace BibliotecaApp
{
    partial class FormImprumuturi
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnReturnare = new System.Windows.Forms.Button();
            this.listBoxImprumuturi = new System.Windows.Forms.ListBox();
            this.txtIdCititor = new System.Windows.Forms.TextBox();
            this.txtIdCarte = new System.Windows.Forms.TextBox();
            this.txtIdImprumut = new System.Windows.Forms.TextBox();
            this.dateTimePickerImprumut = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerScadenta = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(56, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Id Imprumut";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(85, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Id Carte";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(83, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Id Cititor";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(74, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Imprumut";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(73, 191);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Scadenta";
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(114, 293);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(135, 67);
            this.btnAdauga.TabIndex = 5;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);
            // 
            // btnReturnare
            // 
            this.btnReturnare.Location = new System.Drawing.Point(274, 293);
            this.btnReturnare.Name = "btnReturnare";
            this.btnReturnare.Size = new System.Drawing.Size(135, 67);
            this.btnReturnare.TabIndex = 6;
            this.btnReturnare.Text = "Returnare";
            this.btnReturnare.UseVisualStyleBackColor = true;
            this.btnReturnare.Click += new System.EventHandler(this.btnReturnare_Click);
            // 
            // listBoxImprumuturi
            // 
            this.listBoxImprumuturi.FormattingEnabled = true;
            this.listBoxImprumuturi.ItemHeight = 20;
            this.listBoxImprumuturi.Location = new System.Drawing.Point(588, 58);
            this.listBoxImprumuturi.Name = "listBoxImprumuturi";
            this.listBoxImprumuturi.Size = new System.Drawing.Size(267, 284);
            this.listBoxImprumuturi.TabIndex = 7;
            // 
            // txtIdCititor
            // 
            this.txtIdCititor.Location = new System.Drawing.Point(176, 111);
            this.txtIdCititor.Name = "txtIdCititor";
            this.txtIdCititor.Size = new System.Drawing.Size(206, 26);
            this.txtIdCititor.TabIndex = 8;
            // 
            // txtIdCarte
            // 
            this.txtIdCarte.Location = new System.Drawing.Point(176, 71);
            this.txtIdCarte.Name = "txtIdCarte";
            this.txtIdCarte.Size = new System.Drawing.Size(206, 26);
            this.txtIdCarte.TabIndex = 9;
            // 
            // txtIdImprumut
            // 
            this.txtIdImprumut.Location = new System.Drawing.Point(176, 31);
            this.txtIdImprumut.Name = "txtIdImprumut";
            this.txtIdImprumut.Size = new System.Drawing.Size(206, 26);
            this.txtIdImprumut.TabIndex = 10;
            // 
            // dateTimePickerImprumut
            // 
            this.dateTimePickerImprumut.Location = new System.Drawing.Point(176, 151);
            this.dateTimePickerImprumut.Name = "dateTimePickerImprumut";
            this.dateTimePickerImprumut.Size = new System.Drawing.Size(306, 26);
            this.dateTimePickerImprumut.TabIndex = 11;
            // 
            // dateTimePickerScadenta
            // 
            this.dateTimePickerScadenta.Location = new System.Drawing.Point(176, 191);
            this.dateTimePickerScadenta.Name = "dateTimePickerScadenta";
            this.dateTimePickerScadenta.Size = new System.Drawing.Size(306, 26);
            this.dateTimePickerScadenta.TabIndex = 12;
            // 
            // FormImprumuturi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(909, 544);
            this.Controls.Add(this.dateTimePickerScadenta);
            this.Controls.Add(this.dateTimePickerImprumut);
            this.Controls.Add(this.txtIdImprumut);
            this.Controls.Add(this.txtIdCarte);
            this.Controls.Add(this.txtIdCititor);
            this.Controls.Add(this.listBoxImprumuturi);
            this.Controls.Add(this.btnReturnare);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormImprumuturi";
            this.Text = "FormImprumuturi";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnReturnare;
        private System.Windows.Forms.ListBox listBoxImprumuturi;
        private System.Windows.Forms.TextBox txtIdCititor;
        private System.Windows.Forms.TextBox txtIdCarte;
        private System.Windows.Forms.TextBox txtIdImprumut;
        private System.Windows.Forms.DateTimePicker dateTimePickerImprumut;
        private System.Windows.Forms.DateTimePicker dateTimePickerScadenta;
    }
}