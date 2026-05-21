// 1
using Avaliação.models;
using Avaliação.models.Q2;
using Avaliação.models.Q3;
using Avaliação.models.Q4;
using Avaliação.models.Q5;

// Pessoas pessoas = new Pessoas();
// Aluno aluno = new Aluno();
// Diretor diretor = new Diretor();
// Professor professor = new Professor();

// Console.WriteLine("Qual seu nome ?");
// pessoas.Nome = Console.ReadLine()!;

// Console.WriteLine("Qual sua idade ?");
// pessoas.Idade = int.Parse(Console.ReadLine()!);

// Console.WriteLine("Voçê é professor ?");
// string Resposta = Console.ReadLine()!;

// if (Resposta == "sim")
// {
//     professor.Apresentar();
// }
// else
// {
//     Console.WriteLine("ok ...");
// }

// Console.WriteLine("Voçê é Diretor ?");
// Resposta = Console.ReadLine()!;

// if (Resposta == "sim")
// {
//     diretor.Apresentar();
// }
// else
// {
//     Console.WriteLine("ok ...");
// }

// Console.WriteLine("Voçê é aluno ?");
// Resposta = Console.ReadLine()!;

// if (Resposta == "sim")
// {
//     Console.WriteLine("Qual foi a sua nota da media ?");
//     aluno.Nota = double.Parse(Console.ReadLine()!);
//     aluno.Apresentar();
// }
// else
// {
//     Console.WriteLine("ok ...");
// }

// 2
//
// Desenvolvedor dev = new Desenvolvedor();
// Estagiario estagiario = new Estagiario();
// Funcionarios funcionarios = new Funcionarios();
// Gerente gerente = new Gerente();
//
// Console.WriteLine("Qual é o seu nome ?");
// funcionarios.Nome = Console.ReadLine()!;
// funcionarios.Apresentar();
//
// Console.WriteLine("Voçê é gerente ?");
// string R = Console.ReadLine()!;
// if (R == "sim")
// {
// Console.WriteLine("digite o salario do gerente :");
// gerente.Salario = double.Parse(Console.ReadLine()!);
// gerente.Apresentar();
// }
// else
// {
// Console.WriteLine("Continuando para estagiario...");
// }
//
// Console.WriteLine("Voçê é estagiario ?");
// R = Console.ReadLine()!;
// if (R == "sim")
// {
// Console.WriteLine("digite o salario do estagiario :");
// estagiario.Salario = double.Parse(Console.ReadLine()!);
// estagiario.Apresentar();
// }
// else
// {
// Console.WriteLine("Continuando para desenvolvedor...");
// }
//
// Console.WriteLine("Voçê é Desenvolvedor  ?");
// R = Console.ReadLine()!;
// if (R == "sim")
// {
// Console.WriteLine("digite o salario do Desenvolvedor :");
// dev.Salario = double.Parse(Console.ReadLine()!);
// dev.Apresentar();
// }
// else
// {
// Console.WriteLine("Saindo do sistema...");
// }
//

// //3
// Conta conta = new Conta();
// ContaCorrente contaCorrente = new ContaCorrente();
// ContaPoupanca contapoupanca = new ContaPoupanca();

// Console.WriteLine("Qual o titular da conta :");
// conta.Titular = Console.ReadLine()!;

// Console.WriteLine("Qual o titular da conta :");
// conta.Numero = int.Parse(Console.ReadLine()!);

// Console.WriteLine("Gostaria de sacar ? ");
// string R = Console.ReadLine()!;
// if (R != "nao")
// {
//     Console.WriteLine("quanto ? ");
//     conta.Valor = double.Parse(Console.ReadLine()!);
//     conta.Sacar();
// }
// Console.WriteLine(
//     "Na conta corente  para sacar tem uma tava de 5% .\n e na conta poupança toda vez que passarem 30 dias havera um rendimento de 50%.\n"
// );

//4

// Arqueiro arqueiro = new Arqueiro();
// Guerreiros guerreiros = new Guerreiros();
// Mago mago = new Mago();
// Personagens personagens = new Personagens();

// Console.WriteLine("Voçê é Arqueiro ? ");
// string Resposta = Console.ReadLine()!;
// if (Resposta == "sim")
// {
//     Console.WriteLine("QUal seu nome arqueiro ?");
//     arqueiro.Nome = Console.ReadLine()!;

//     Console.WriteLine("Voçê tem um arco ?");
//     Resposta = Console.ReadLine()!;
//     if (Resposta == "sim")
//     {
//         arqueiro.Arco = true;
//     }
//     arqueiro.TentarAtaque();
// }
// else
// {
//     Console.WriteLine("Continuando para mago ...");
// }
// Console.WriteLine("Voçê é um mago ? ");
// Resposta = Console.ReadLine()!;
// if (Resposta == "sim")
// {
//     Console.WriteLine("qual seu nome mago ?");
//     mago.Nome = Console.ReadLine()!;

//     Console.WriteLine("quanto de mana voçê tem ? ");
//     mago.Mana = int.Parse(Console.ReadLine()!);
//     mago.TentarAtaque();
// }
// else
// {
//     Console.WriteLine("Indo para guerreiro..");
// }

// Console.WriteLine("VoçÊ é um Guerreiro ?");
// Resposta = Console.ReadLine()!;
// if (Resposta == "sim")
// {
//     Console.WriteLine("Qual seu nome guerreiro ?");
//     guerreiros.Nome = Console.ReadLine()!;

//     guerreiros.TentarAtaque();
// }

// //5
// Cliente cliente = new Cliente();
// SistemaDelivery sistemaDelivery = new SistemaDelivery();

// Console.WriteLine("Qual o seu nome ? ");
// cliente.Nome = Console.ReadLine()!;
// Console.WriteLine("Qual o valor do pedido ? ");
// sistemaDelivery.ValorPedido = double.Parse(Console.ReadLine()!);
// sistemaDelivery.CalcularEntrega();
// cliente.Agradeçimento();