# 🏙️ CityBreaks.Web

Plataforma web para gerenciamento de reservas de viagens curtas (city breaks), desenvolvida como projeto acadêmico do curso de Análise e Desenvolvimento de Sistemas.

## 👤 Autor

- **Murilo Augusto Garmatter Gonsalves**

---

## 🛠️ Tecnologias

- **Linguagem:** C# (.NET 8)
- **Framework:** ASP.NET Core Razor Pages
- **Banco de Dados:** SQLite via Entity Framework Core (`Microsoft.EntityFrameworkCore.Sqlite` 8.0.0)
- **Migrations:** EF Core Code-First (pasta `/Migrations`)

---

## 📐 Sobre o Projeto

O sistema permite consultar cidades e propriedades disponíveis para reserva, com a lógica de negócio organizada em uma camada de serviços dedicada (`ICityService`/`CityService` e `IPropertyService`/`PropertyService`), separada das páginas Razor.

### Estrutura Principal

- `/Models`: Entidades do domínio.
- `/Pages`: Interfaces Razor Pages.
- `/Services`: Camada de serviços (regras de negócio, acesso a dados via EF Core).
- `/Data`: Contexto do Entity Framework Core (`CityBreaksContext`).
- `/Migrations`: Histórico de migrations do banco SQLite.

---

## 🗃️ Nota sobre o banco de dados

Os arquivos `citybreaks.db`, `citybreaks.db-shm` e `citybreaks.db-wal` estão incluídos neste repositório **intencionalmente**, para facilitar a correção do trabalho pelo professor, permitindo rodar o projeto já com dados de exemplo, sem precisar recriar o banco do zero. Em um projeto de produção, esses arquivos ficariam no `.gitignore`.

---

## 💻 Como Rodar

1. Clone o repositório:
   ```
   git clone https://github.com/MuriloGarmatter/CityBreaks.Web.git
   ```
2. Acesse a pasta do projeto:
   ```
   cd CityBreaks.Web
   ```
3. Restaure as dependências:
   ```
   dotnet restore
   ```
4. Execute a aplicação:
   ```
   dotnet run
   ```
5. Abra o navegador no endereço exibido no terminal (`https://localhost:xxxx`).
