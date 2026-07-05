namespace CIFRADO
{
    public partial class Form1 : Form
    {
        public List<string> abecedario;
        public List<string> caracteres;
        public Form1()
        {
            InitializeComponent();

            abecedario = ["A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "Ñ", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "ñ", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z", " "];
            caracteres = ["!", "0", "#", "¨", "$", "%", "-", "&", "/", "(", ")", "=", "?", "¡", "|", "°", "´", "+", "{", ".", "*", "3", "}", "]", "¿", "5", "<", "7", ">", "@", ":", "6", "é", "ä", "ƒ", "½", "©", "±", "4", "8", "~", "_", ";", "1", "^", "¬", "«", "2", "»", "Ø", " ", "­­9", "↓", "Å", "®"];
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCifrar_Click(object sender, EventArgs e)
        {
            //txtValor.Text.Length; 
            txtRcifrado.Text = "";
            int encontre = -1;
            string resultado = "";

            for (int i = 0; i < txtValor.Text.Length; i++)
            {
                //lblCifrado.Text += "----" + txtValor.Text[i];


                for (int c = 0; c < abecedario.Count; c++)
                {
                    // i tiene el caracter que ingresamos
                    //c tiene la posicion del arreglo 

                    string variable = "" + txtValor.Text[i];

                    if (variable.CompareTo(abecedario[c]) == 0)
                    {
                        encontre = c;
                        resultado += caracteres[encontre];
                    }

                }
            }

            txtRcifrado.Text = resultado;
        }






        private void lblCifrado_Click(object sender, EventArgs e)
        {

        }

        private void btndecifrar_Click(object sender, EventArgs e)
        {

            txtRdecifrado.Text = "";
            
            string resultado2 = "";

            for (int c = 0; c < txtValor2.Text.Length; c++)
            {
                //lblCifrado.Text += "----" + txtValor.Text[i];
                int encontre2 = -1;

                for (int i = 0; (i < caracteres.Count) && (encontre2 == -1); i++)
                {
                    // i tiene el caracter que ingresamos
                    //c tiene la posicion del arreglo 

                    string variable = "" + txtValor2.Text[c];

                    if (variable.CompareTo(caracteres[i]) == 0)
                    {
                        encontre2 = i;
                        resultado2 += abecedario[encontre2];
                    }

                }
            }

            txtRdecifrado.Text = resultado2;
        }
    }
}
