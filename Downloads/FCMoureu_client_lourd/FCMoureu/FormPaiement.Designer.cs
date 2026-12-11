#nullable disable
namespace FCMoureu
{
    partial class FormPaiement
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblMontant = new System.Windows.Forms.Label();
            this.lblTitulaire = new System.Windows.Forms.Label();
            this.txtTitulaire = new System.Windows.Forms.TextBox();
            this.lblNumero = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.lblExpiration = new System.Windows.Forms.Label();
            this.txtExpiration = new System.Windows.Forms.TextBox();
            this.lblCvv = new System.Windows.Forms.Label();
            this.txtCvv = new System.Windows.Forms.TextBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnPayer = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitre.Text = "Paiement par carte";
            this.lblTitre.Location = new System.Drawing.Point(20, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(360, 30);
            this.lblTitre.TabIndex = 0;
            // 
            // lblMontant
            // 
            this.lblMontant.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblMontant.Text = "Montant à payer : 0,00 €";
            this.lblMontant.Location = new System.Drawing.Point(20, 50);
            this.lblMontant.Name = "lblMontant";
            this.lblMontant.Size = new System.Drawing.Size(360, 25);
            this.lblMontant.TabIndex = 1;
            // 
            // lblTitulaire
            // 
            this.lblTitulaire.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblTitulaire.Text = "Titulaire de la carte";
            this.lblTitulaire.Location = new System.Drawing.Point(20, 90);
            this.lblTitulaire.Name = "lblTitulaire";
            this.lblTitulaire.Size = new System.Drawing.Size(360, 20);
            this.lblTitulaire.TabIndex = 2;
            // 
            // txtTitulaire
            // 
            this.txtTitulaire.MaxLength = 50;
            this.txtTitulaire.Location = new System.Drawing.Point(20, 110);
            this.txtTitulaire.Name = "txtTitulaire";
            this.txtTitulaire.Size = new System.Drawing.Size(360, 25);
            this.txtTitulaire.TabIndex = 3;
            // 
            // lblNumero
            // 
            this.lblNumero.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblNumero.Text = "Numéro de carte";
            this.lblNumero.Location = new System.Drawing.Point(20, 145);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(360, 20);
            this.lblNumero.TabIndex = 4;
            // 
            // txtNumero
            // 
            this.txtNumero.MaxLength = 23;
            this.txtNumero.Location = new System.Drawing.Point(20, 165);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(360, 25);
            this.txtNumero.TabIndex = 5;
            // 
            // lblExpiration
            // 
            this.lblExpiration.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblExpiration.Text = "Expiration (MM/AA)";
            this.lblExpiration.Location = new System.Drawing.Point(20, 200);
            this.lblExpiration.Name = "lblExpiration";
            this.lblExpiration.Size = new System.Drawing.Size(170, 20);
            this.lblExpiration.TabIndex = 6;
            // 
            // txtExpiration
            // 
            this.txtExpiration.MaxLength = 5;
            this.txtExpiration.Location = new System.Drawing.Point(20, 220);
            this.txtExpiration.Name = "txtExpiration";
            this.txtExpiration.Size = new System.Drawing.Size(100, 25);
            this.txtExpiration.TabIndex = 7;
            // 
            // lblCvv
            // 
            this.lblCvv.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblCvv.Text = "CVV";
            this.lblCvv.Location = new System.Drawing.Point(210, 200);
            this.lblCvv.Name = "lblCvv";
            this.lblCvv.Size = new System.Drawing.Size(80, 20);
            this.lblCvv.TabIndex = 8;
            // 
            // txtCvv
            // 
            this.txtCvv.MaxLength = 3;
            this.txtCvv.PasswordChar = '*';
            this.txtCvv.Location = new System.Drawing.Point(210, 220);
            this.txtCvv.Name = "txtCvv";
            this.txtCvv.Size = new System.Drawing.Size(80, 25);
            this.txtCvv.TabIndex = 9;
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Italic);
            this.lblInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Text = "Paiement simulé : aucune donnée bancaire n'est enregistrée.";
            this.lblInfo.Location = new System.Drawing.Point(20, 255);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(360, 20);
            this.lblInfo.TabIndex = 10;
            // 
            // btnPayer
            // 
            this.btnPayer.BackColor = System.Drawing.Color.DarkGreen;
            this.btnPayer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayer.ForeColor = System.Drawing.Color.White;
            this.btnPayer.Text = "Payer";
            this.btnPayer.UseVisualStyleBackColor = false;
            this.btnPayer.Location = new System.Drawing.Point(20, 285);
            this.btnPayer.Name = "btnPayer";
            this.btnPayer.Size = new System.Drawing.Size(170, 38);
            this.btnPayer.TabIndex = 11;
            this.btnPayer.Click += new System.EventHandler(this.BtnPayer_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BackColor = System.Drawing.Color.Gray;
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.ForeColor = System.Drawing.Color.White;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = false;
            this.btnAnnuler.Location = new System.Drawing.Point(210, 285);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(170, 38);
            this.btnAnnuler.TabIndex = 12;
            this.btnAnnuler.Click += new System.EventHandler(this.BtnAnnuler_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.lblMessage.Text = "";
            this.lblMessage.Location = new System.Drawing.Point(20, 330);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(360, 35);
            this.lblMessage.TabIndex = 13;
            // 
            // FormPaiement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnPayer;
            this.CancelButton = this.btnAnnuler;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(404, 381);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnPayer);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.txtCvv);
            this.Controls.Add(this.lblCvv);
            this.Controls.Add(this.txtExpiration);
            this.Controls.Add(this.lblExpiration);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.lblNumero);
            this.Controls.Add(this.txtTitulaire);
            this.Controls.Add(this.lblTitulaire);
            this.Controls.Add(this.lblMontant);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormPaiement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FC Moureu - Paiement";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblMontant;
        private System.Windows.Forms.Label lblTitulaire;
        private System.Windows.Forms.TextBox txtTitulaire;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Label lblExpiration;
        private System.Windows.Forms.TextBox txtExpiration;
        private System.Windows.Forms.Label lblCvv;
        private System.Windows.Forms.TextBox txtCvv;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnPayer;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Label lblMessage;
    }
}
