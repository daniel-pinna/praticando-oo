ProdutoFisico item1 = new ProdutoFisico("Teclado", "Teclado compacto e silencioso perfeito para produtividade diaria", 80.00m, "Imagem");

Console.WriteLine(@$"Dados do item 1:
Nome: {item1.Nome}
Descrição: {item1.Descricao}
Preço: {item1.Preco}
Estoque: {item1.Estoque}
"); 

item1.Avaliar(10, "Excelente!");

Console.WriteLine(@$"Dados do item 1:
Nome: {item1.Nome}
Descrição: {item1.Descricao}
Preço: {item1.Preco}
Estoque: {item1.Estoque}
Nota: {item1.Avaliacao.Nota}
Comentário: {item1.Avaliacao.Comentario}
"); 

Console.WriteLine($"Imagem: {item1.Imagem}");
item1.Imagem = "Nova imagem";
Console.WriteLine($"Imagem: {item1.Imagem}");

ProdutoDigital item2 = new ProdutoDigital("Curso", "OO em C#", 100.00m, "Imagem ilustrativa", "Link");

Console.WriteLine(@$"Dados do item 2:
Nome: {item2.Nome}
Descrição: {item2.Descricao}
Preço: {item2.Preco}
Link: {item2.LinkDownload}
Está expirado: {item2.EstaExpirado()} 
"); 