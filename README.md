## 🚀 Sobre o Projeto
Explique que é uma API para um e-commerce, focada em performance e escalabilidade.

## 🛠 Tecnologias Utilizadas
C# e .NET 9/10

ASP.NET Core (Minimal APIs)

Entity Framework Core (ORM)

SQLite (Banco de dados)

## Como Rodar o Projeto
Para executar esta API localmente, siga os passos abaixo:

Pré-requisitos
Possuir o SDK do .NET 8 (ou superior) instalado.

(Opcional) Ferramenta dotnet-ef instalada para gerenciar o banco de dados.

## Passo a Passo

#1. Clonar o repositório:
```
  git clone https://github.com/seu-usuario/seu-repositorio.git
  cd seu-repositorio
```

#2. Restaurar as dependências:
```
  dotnet restore
```

#3. Preparar o Banco de Dados (SQLite):
  Execute as migrações para criar o arquivo loja.db localmente:
```
  dotnet ef database update
```

#4. Executar a aplicação:
    Para rodar com o recurso de Hot Reload (o servidor reinicia automaticamente ao salvar alterações), utilize:
```
  dotnet watch
```
