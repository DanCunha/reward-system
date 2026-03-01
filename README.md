# Child Reward System 🌟

Um sistema completo de gerenciamento de atividades e recompensas infantis. Permite cadastrar crianças, adicionar atividades realizadas por elas (que somam pontos) e resgatar recompensas (que consomem pontos), mantendo um histórico transacional completo.

## 🏗️ Arquitetura e Tecnologias

O projeto é dividido em duas partes principais:

### Backend (.NET 8 + MongoDB)
Construído utilizando os princípios de **Clean Architecture** (separação em Core, Application, Infrastructure e API):
- **C# / .NET 8 Web API**
- **MongoDB** (Persistência NoSQL)
- **Swagger** (Documentação da API)
- DTOs, Injeção de Dependências e Padrão Repository.

### Frontend (Angular + Material)
Construído com componentes reativos e interface amigável:
- **Angular 16+**
- **Angular Material** (UI Components: Cards, SnackBar, Toolbar, Forms)
- Comunicação via `HttpClient` com forte tipagem de dados.

## 🚀 Como Executar o Projeto

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (versão 18+) e Angular CLI (`npm install -g @angular/cli`)
- [MongoDB](https://www.mongodb.com/try/download/community) rodando na máquina ou em rede local.

### 1. Backend (API)
Abra um terminal na pasta raiz do projeto (`reward-system`) e execute:
```bash
# Navegar para a API
cd RewardSystem.API

# Opcional: Ajustar a string de conexão no appsettings.json
# Exemplo: "ConnectionString": "mongodb://localhost:27017"

# Executar a API
dotnet run
```
A API iniciará na porta `5256` (ou porta configurada via terminal). Você pode acessar a documentação interativa abrindo o `http://localhost:<porta>/swagger` no seu navegador.

### 2. Frontend (Angular)
Abra um **novo terminal** na pasta `angular-app` do projeto e execute:
```bash
# Instalar dependências (caso seja a primeira vez)
npm install

# Rodar a aplicação Angular
ng serve
```
O servidor de desenvolvimento frontend subirá. Abra seu navegador em `http://localhost:4200/`.

## 📜 Regras de Negócio Implementadas

1. **Saldo e Pontuação:** Cada criança começa com saldo 0. Não é permitido saldo negativo.
2. **Atividades:** Ao concluir uma atividade (`POST /api/activities/{id}/complete`), o valor em pontos é somado ao saldo da criança.
3. **Recompensas:** Resgatar uma recompensa deduz os pontos da criança, mas apenas se a criança tiver saldo suficiente (`POST /api/rewards/redeem`).
4. **Histórico (PointsHistory):** Módulo gerador de relatórios contendo histórico do tipo `Earned` ou `Spent` sempre que uma transação de pontos ocorrer.

---

*Desenvolvido como demonstração de Clean Architecture e integração Angular > .NET 8.*
