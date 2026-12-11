using System;
using System.Drawing;
using System.Windows.Forms;
using FCMoureu.Data;

namespace FCMoureu
{
    /// <summary>
    /// Paiement par carte simulé : la saisie est contrôlée (algorithme de Luhn, date, CVV)
    /// mais aucun paiement réel n'est effectué et aucune donnée bancaire n'est enregistrée.
    /// </summary>
    public partial class FormPaiement : Form
    {
        public FormPaiement(double montant)
        {
            InitializeComponent();
            lblMontant.Text = "Montant à payer : " + montant.ToString("0.00") + " €";
        }

        private void BtnPayer_Click(object? sender, EventArgs e)
        {
            string titulaire = txtTitulaire.Text.Trim();
            string numero = txtNumero.Text.Trim();
            string expiration = txtExpiration.Text.Trim();
            string cvv = txtCvv.Text.Trim();

            if (titulaire == "" || numero == "" || expiration == "" || cvv == "")
            {
                AfficherErreur("Veuillez remplir tous les champs.");
                return;
            }

            if (!Securite.NumeroCarteValide(numero))
            {
                AfficherErreur("Numéro de carte invalide.");
                txtNumero.Focus();
                return;
            }

            if (!Securite.DateExpirationValide(expiration))
            {
                AfficherErreur("Date d'expiration invalide ou carte expirée (format MM/AA).");
                txtExpiration.Focus();
                return;
            }

            if (!Securite.CvvValide(cvv))
            {
                AfficherErreur("Le CVV doit contenir 3 chiffres.");
                txtCvv.Focus();
                return;
            }

            // Paiement accepté (simulation). Les champs sont vidés : rien n'est conservé.
            txtNumero.Clear();
            txtCvv.Clear();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnAnnuler_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void AfficherErreur(string message)
        {
            lblMessage.ForeColor = Color.Red;
            lblMessage.Text = message;
        }
    }
}
