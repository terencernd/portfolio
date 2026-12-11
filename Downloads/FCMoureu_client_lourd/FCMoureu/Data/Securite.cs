using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace FCMoureu.Data
{
    /// <summary>
    /// Hachage des mots de passe (PBKDF2 + sel aléatoire) et contrôles de saisie.
    /// Le mot de passe n'est jamais stocké en clair : on enregistre "sel:hash" en Base64.
    /// </summary>
    public static class Securite
    {
        private const int TailleSel = 16;
        private const int TailleHash = 32;
        private const int Iterations = 100000;

        public static string HacherMotDePasse(string motDePasse)
        {
            byte[] sel = RandomNumberGenerator.GetBytes(TailleSel);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, TailleHash);
            return Convert.ToBase64String(sel) + ":" + Convert.ToBase64String(hash);
        }

        public static bool VerifierMotDePasse(string motDePasse, string valeurStockee)
        {
            string[] parties = valeurStockee.Split(':');
            if (parties.Length != 2)
            {
                return false;
            }

            byte[] sel;
            byte[] hashAttendu;
            try
            {
                sel = Convert.FromBase64String(parties[0]);
                hashAttendu = Convert.FromBase64String(parties[1]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, hashAttendu.Length);

            // Comparaison en temps constant
            return CryptographicOperations.FixedTimeEquals(hash, hashAttendu);
        }

        public static bool EmailValide(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        /// <summary>
        /// Vérifie un numéro de carte bancaire avec l'algorithme de Luhn
        /// (le même contrôle que celui des terminaux de paiement).
        /// </summary>
        public static bool NumeroCarteValide(string numero)
        {
            string chiffres = numero.Replace(" ", "");
            if (chiffres.Length < 13 || chiffres.Length > 19 || !Regex.IsMatch(chiffres, "^[0-9]+$"))
            {
                return false;
            }

            int somme = 0;
            bool doubler = false;

            // On parcourt les chiffres de droite à gauche en doublant un chiffre sur deux
            for (int i = chiffres.Length - 1; i >= 0; i--)
            {
                int chiffre = chiffres[i] - '0';
                if (doubler)
                {
                    chiffre *= 2;
                    if (chiffre > 9)
                    {
                        chiffre -= 9;
                    }
                }
                somme += chiffre;
                doubler = !doubler;
            }

            return somme % 10 == 0;
        }

        /// <summary>Format MM/AA, et la carte ne doit pas être expirée.</summary>
        public static bool DateExpirationValide(string date)
        {
            Match m = Regex.Match(date, @"^(0[1-9]|1[0-2])/([0-9]{2})$");
            if (!m.Success)
            {
                return false;
            }

            int mois = int.Parse(m.Groups[1].Value);
            int annee = 2000 + int.Parse(m.Groups[2].Value);

            // Une carte est valable jusqu'au dernier jour de son mois d'expiration
            DateTime finValidite = new DateTime(annee, mois, 1).AddMonths(1);
            return finValidite > DateTime.Today;
        }

        public static bool CvvValide(string cvv)
        {
            return Regex.IsMatch(cvv, "^[0-9]{3}$");
        }

        /// <summary>Au moins 8 caractères, une lettre et un chiffre.</summary>
        public static bool MotDePasseValide(string motDePasse)
        {
            return motDePasse.Length >= 8
                && Regex.IsMatch(motDePasse, "[A-Za-z]")
                && Regex.IsMatch(motDePasse, "[0-9]");
        }
    }
}
