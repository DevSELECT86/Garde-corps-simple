using System;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;

namespace Garde_corps_simples
{
    public partial class Form1 : Form
    {
        private TextBox[] champsNumeriques;

        public Form1()
        {
            InitializeComponent();
            AcceptButton = ACTION;

            // Regroupe les TextBox à vérifier
            champsNumeriques = new[] { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox8 };

            foreach (var tb in champsNumeriques)
                tb.TextChanged += (s, e) => VerifierChampsNumeriques();

            VerifierChampsNumeriques(); // Initialisation
        }

        private void VerifierChampsNumeriques()
        {
            ACTION.Enabled = champsNumeriques.All(tb => int.TryParse(tb.Text, out _));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Parser une fois les champs ; quitter tôt si invalide
            if (!int.TryParse(textBox1.Text, out int TB1) ||
                !int.TryParse(textBox2.Text, out int TB2) ||
                !int.TryParse(textBox3.Text, out int TB3) ||
                !int.TryParse(textBox4.Text, out int TB4) ||
                !int.TryParse(textBox5.Text, out int TB5) ||
                !int.TryParse(textBox6.Text, out int TB6) ||
                !int.TryParse(textBox8.Text, out int TB8))
            {
                MessageBox.Show("Veuillez entrer des valeurs numériques valides dans tous les champs.");
                return;
            }

            double meilleurEA = double.NaN;
            int meilleurNombre = -1;
            double ecartMin = double.MaxValue;

            for (int nombre = 4; nombre <= 100; nombre++)
            {
                double EA = (TB6 - TB1 - TB5 - TB3 * TB4 - nombre * TB2) / (nombre + TB4 + 1.0);

                if (EA > 0 && EA < TB8)
                {
                    double ecart = Math.Abs(EA - TB8);
                    if (ecart < ecartMin)
                    {
                        ecartMin = ecart;
                        meilleurEA = EA;
                        meilleurNombre = nombre;
                    }
                }
            }

            if (meilleurNombre != -1)
            {
                if (textBox4.Text != "0")
                {
                    string eaStr = meilleurEA.ToString("F2", CultureInfo.CurrentCulture);

                    var labelsEA = new[] { label8, label9, label10, label11, label12, label13, label14 };
                    foreach (var lbl in labelsEA)
                        lbl.Text = eaStr;

                    label1.Text = (meilleurEA + TB1 + TB2 / 2.0).ToString("F2", CultureInfo.CurrentCulture);
                    label2.Text = label5.Text = label6.Text = (meilleurEA + TB2).ToString("F2", CultureInfo.CurrentCulture);
                    label3.Text = label4.Text = (meilleurEA + TB3 / 2.0 + TB2 / 2.0).ToString("F2", CultureInfo.CurrentCulture);
                    label7.Text = (meilleurEA + TB5 + TB2 / 2.0).ToString("F2", CultureInfo.CurrentCulture);
                    label17.Text = meilleurNombre.ToString();
                }
                if (textBox4.Text == "0")
                {
                    string eaStr = meilleurEA.ToString("F2", CultureInfo.CurrentCulture);

                    var labelsEA = new[] { label8, label9, label10, label11, label12, label13, label14 };
                    foreach (var lbl in labelsEA)
                        lbl.Text = eaStr;

                    label1.Text = (meilleurEA + TB1 + TB2 / 2.0).ToString("F2", CultureInfo.CurrentCulture);
                    label2.Text = label5.Text = label6.Text = (meilleurEA + TB2).ToString("F2", CultureInfo.CurrentCulture);
                    label3.Text = label4.Text = (meilleurEA + TB2).ToString("F2", CultureInfo.CurrentCulture);
                    label7.Text = (meilleurEA + TB5 + TB2 / 2.0).ToString("F2", CultureInfo.CurrentCulture);
                    label17.Text = meilleurNombre.ToString();
                }

            }
            else
            {
                MessageBox.Show($"Aucune valeur entre barreau (jusqu'à {TB8}) valide trouvée dans l'intervalle spécifié.\r\nVérifie les données en cases blanches... pov'nul...", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
