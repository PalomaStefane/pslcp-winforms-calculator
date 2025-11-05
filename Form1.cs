namespace Exemplo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public void onButtonClick(object sender, EventArgs e)
        {
            int valorX = int.Parse(inputTextX.Text);
            int valorY = int.Parse(inputTextY.Text);

            int operacao = valorX + valorY;

            string saida = "Resultado da operação entre" + valorX + "e " +
                valorY + "foi igual á:" + operacao;

            labelOutput.Visible = true;
            labelOutput.Text = saida;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }
    }
}
