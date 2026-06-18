namespace Exercicios.Exercicio1

{
    public class CaixaRetangular
    {
        public int altura;
        public int largura;
        public int comprimento;
        public double ObtemVolume()
        {
            double volume = altura * largura * comprimento;
            return volume;
        }

    }

}