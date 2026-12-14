Aluno aluno1 = new Aluno();

aluno1.Nome = "Ryan";
aluno1.Nota = 10;

Aluno aluno2 = new Aluno();

aluno2 = aluno1;
aluno2.Nome = "Pedro";

Console.WriteLine(aluno1.Nome);
Console.WriteLine(aluno2.Nome);