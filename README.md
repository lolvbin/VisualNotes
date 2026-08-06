# 📋 VisualNotes

> Uma aplicação Full-Stack C# moderna, responsiva e leve para criação e gerenciamento de notas visuais estilo post-it.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Blazor](https://img.shields.io/badge/Blazor-Interactive--Server-512BD4?logo=blazor)
![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?logo=sqlite)
![License](https://img.shields.io/badge/License-MIT-green)

---

<img width="1366" height="717" alt="Aplha UI" src="https://github.com/user-attachments/assets/51de7d02-ca69-4f91-8131-0f6766b1ed18" />


---

## ✨ Funcionalidades Atuais

- 🎨 **Interface SaaS Moderna:** Design limpo com fundo neutro, cards em tons pastel e elementos visuais de alto contraste.
- 🏷️ **Categorias Relacionais & Cores Dinâmicas:** Gerenciamento completo de categorias customizadas com seletor de cores (Hex) refletido em tempo real nos cards de notas.
- 🛡️ **Exclusão Inteligente de Categorias:** Sistema de integridade de dados — ao excluir uma categoria vinculada a notas, o usuário escolhe entre transferir as notas para outra categoria ou mantê-las sem vínculo.
- 📌 **Notas Fixadas Inteligentes:** Pinos dinâmicos que mantêm as notas importantes sempre visíveis no topo, sem interferir na paginação.
- ⭐ **Favoritos & Organização:** Marque notas como favoritas para acesso rápido e visualização dedicada.
- 🔍 **Busca & Filtros em Tempo Real:** Pesquisa por palavras-chave e filtragem por categorias relacionais ativas.
- 🕒 **Paginação e Mídia Recente:** Exibição organizada em grid responsivo com limite de itens por página.
- 🗑️ **Lixeira (Soft-Delete):** Controle de notas excluídas (`DeletedAt`), com opções de restauração rápida ou remoção permanente.

## 🛠️ Tecnologias Utilizadas

- **Frontend:** Blazor Interactive Server (Bootstrap 5 + CSS Customizado)
- **Backend:** ASP.NET Core Web API
- **Banco de Dados:** SQLite com Entity Framework Core (Mapeamento Relacional e Migrações)
- **Arquitetura:** Injeção de Dependências, DTOs Compartilhados e Comunicação REST

---

## 🏗️ Estrutura da Solução

```text
VisualNotes/
├── src/
│   ├── VisualNotes.API/      # Web API em ASP.NET Core + EF Core + SQLite
│   ├── VisualNotes.Web/      # Interface Frontend em Blazor Interactive Server
│   └── VisualNotes.Shared/   # DTOs e contratos compartilhados

```

---

## 💻 Como Executar o Projeto Localmente

### Pré-requisitos

* [.NET 10 SDK](https://dotnet.microsoft.com/download) instalado em sua máquina.

### Passo a Passo

1. **Clonar o repositório:**

```bash
git clone [https://github.com/lolvbin/VisualNotes.git](https://github.com/lolvbin/VisualNotes.git)
cd VisualNotes

```

2. **Executar a API (Backend):**

```bash
dotnet run --project src/VisualNotes.API

```

3. **Executar a Aplicação Blazor (Frontend):**
*(Em uma nova janela de terminal)*

```bash
dotnet run --project src/VisualNotes.Web

```

4. Abra o navegador e acesse a URL exibida no terminal do Blazor (exemplo: `http://localhost:5102`).
