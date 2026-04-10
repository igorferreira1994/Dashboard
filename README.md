# 🚀 Task Management & SLA Dashboard API

Esta API foi desenvolvida em **.NET 8** para o gerenciamento técnico de tarefas, focada em métricas de produtividade e análise de SLA. O projeto aplica princípios de **Clean Architecture** e **Test-Driven Development (TDD)**.

## 🛠️ Tecnologias e Arquitetura

* **Framework:** .NET 8 (ASP.NET Core)
* **Persistência:** Entity Framework Core (SQL Server)
* **Testes:** xUnit e Moq (Suite com 18 testes automatizados)
* **Visualização:** Power BI Desktop

O projeto está estruturado em quatro camadas principais:
1. **API:** Endpoints e configurações de injeção de dependência.
2. **Application:** Lógica de serviço, DTOs (Request/Response) e interfaces.
3. **Domain:** Entidades de negócio (TodoTask) e enumeradores (Priority, TaskStatus).
4. **Infrastructure:** Implementação de repositórios e contexto de banco de dados.
5. **Test:** Testes Unitarios na aplicação.

## 📂 Como Configurar e Executar

### 1. Requisitos
* SDK do .NET 8 instalado.
* SQL Server LocalDB ou Instância ativa.

### 2. Configuração do Banco de Dados
Ajuste a `ConnectionStrings` no arquivo `appsettings.json` dentro da pasta `Dashboard.Api`.

### 3. Migrations e Scripts
Para aplicar o banco de dados via terminal:
```bash
dotnet ef database update --project Dashboard.Infrastructure --startup-project Dashboard.Api