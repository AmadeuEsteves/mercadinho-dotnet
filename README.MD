#  Mercadinho

![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-8-512BD4?logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white)

Sistema de gestão para pequeno comércio — controle de vendas, fluxo de caixa e contas a pagar/receber.

## Sobre o Projeto
Este projeto faz parte do meu portfólio de estudos em .NET. Ele é uma reescrita moderna (Web) de um sistema legado desktop que desenvolvi em PowerBuilder, aplicando padrões arquiteturais atuais.

## Arquitetura
O projeto utiliza uma arquitetura de **Monolito Modular** dividida em camadas para separar responsabilidades:
- **`Mercadinho.Domain`**: Entidades, enums e regras de negócio puras (sem dependências externas).
- **`Mercadinho.Data`**: Configurações do Entity Framework Core, DbContext e Migrations.
- **`Mercadinho.Web`**: Interface com o usuário (ASP.NET Core MVC), Controllers e Views.

##  Como executar
Pré-requisitos: .NET 8 SDK.

```bash
# Clone o repositório
git clone https://github.com/AmadeuEsteves/mercadinho-dotnet.git

# Acesse a pasta
cd mercadinho-dotnet

# Restaure os pacotes e rode a aplicação
dotnet restore
dotnet run --project src/Mercadinho.Web