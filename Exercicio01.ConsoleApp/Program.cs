using System;
namespace Exercicios.Exercicio1
{
    class TesteCaixaRetangular
    {
        static void Main(string[] args)
        {
            CaixaRetangular caixa = new CaixaRetangular();
            caixa.comprimento = 10;
            caixa.largura = 10;
            caixa.altura = 10;
            Console.WriteLine("O volume da caixa é: {0}",
            caixa.ObtemVolume());
        }
    }
}