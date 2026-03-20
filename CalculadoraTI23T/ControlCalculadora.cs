using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraTI23T
{
    class ControlCalculadora
    {
        //Variáveis Globais
        ModelCalculadora model;//Começando a conectar a control e a model

        //Construtor vazio da classe ModelCalculadora
        public ControlCalculadora()
        {
            this.model = new ModelCalculadora();//Efetivando a ligação com a Model
        }//fim do construtor vazio

        public ControlCalculadora(double num1, double num2)
        {
            this.model = new ModelCalculadora(num1, num2);
        }//fim do construtor com parâmetros

        //Método de Menu
        public string mostrarMenu()
        {
            return "--------- Menu --------\n\n" +
                   "Escolha uma das opções abaixo: \n" +
                   "0. Sair\n" +
                   "1. Somar\n" +
                   "2. Subtrair\n" +
                   "3. Multiplicar\n" +
                   "4. Dividir\n" +
                   "5. Potência\n" +
                   "6. Raiz Primeiro Número\n" +
                   "7. Raiz Segundo Número\n" +
                   "8. Tabuada\n"             +
                   "9. Bissexto\n";
        }//fim do método

        public void realizarOperacao()
        {
            int opcao = 0;//Declarar do lado de fora do do...while()
            do
            {
                Console.WriteLine(this.mostrarMenu());//Chamar o menu
                opcao = Convert.ToInt32(Console.ReadLine());//Leia 
                
                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Obrigado!");
                        break;
                    case 1:
                        this.coletar();//Pegar o que o usuário está digitando
                        Console.WriteLine("A soma é: " + this.model.somar());
                        break;
                    case 2:
                        this.coletar();
                        Console.WriteLine("A subtração é: " + this.model.subtrair());
                        break;
                    case 3:
                        this.coletar();
                        Console.WriteLine("A multiplicação é: " + this.model.multiplicar());
                        break;
                    case 4:
                        this.coletar();
                        if (this.model.dividir() == -1)
                        {
                            Console.WriteLine("Impossível dividir por zero!");
                        }
                        else
                        {
                            Console.WriteLine("A divisão é: " + this.model.dividir());
                        }
                        break;
                    case 5:
                        this.coletar();
                        Console.WriteLine("A potência é: " + this.model.potencia());
                        break;
                    case 6:
                        Console.WriteLine("Informe um número: ");
                        this.model.setNum1(Convert.ToInt32(Console.ReadLine()));

                        Console.WriteLine("A raiz do primeiro número é: " + this.model.raizPrimeiroNumero());
                        break;
                    case 7:
                        Console.WriteLine("Informe um número: ");
                        this.model.setNum2(Convert.ToInt32(Console.ReadLine()));

                        Console.WriteLine("A raiz do segundo número é: " + this.model.raizSegundoNumero());
                        break;
                    case 8:
                        Console.WriteLine("Informe um número: ");
                        int num = Convert.ToInt32(Console.ReadLine());
                        //Para chamar a tabuada
                        Console.WriteLine(this.model.tabuada(num));
                        break;
                    case 9:
                        Console.WriteLine("Informe um ano: ");
                        int ano = Convert.ToInt32(Console.ReadLine());
                        //Chamar o método do bissexto
                        Console.WriteLine(this.model.bissexto(ano));
                        break;
                    default:
                        Console.WriteLine("Informe um valor correto!");
                        break;
                }//fim do escolha
            } while (opcao != 0);
        }//fim do método

        public void coletar()
        {
            Console.Write("\nInforme o primeiro número: ");
            this.model.setNum1(Convert.ToDouble(Console.ReadLine()));//Peguei o primeiro número
            
            Console.Write("Informe o segundo número: ");
            this.model.setNum2(Convert.ToDouble(Console.ReadLine()));//Peguei o segundo número
        }//fim do coletar

    }//fim da classe
}//fim do projeto
