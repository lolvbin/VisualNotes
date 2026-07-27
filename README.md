# 📋 VisualNotes

> Uma aplicação Full-Stack C# moderna, responsiva e leve para criação e gerenciamento de notas visuais estilo post-it.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Blazor](https://img.shields.io/badge/Blazor-Interactive--Server-512BD4?logo=blazor)
![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?logo=sqlite)
![License](https://img.shields.io/badge/License-MIT-green)

---

<img width="1600" height="841" alt="new UI" src="https://github.com/user-attachments/assets/2c9ffd77-1c38-4239-b35e-5da5212c5069" />

---

## ✨ Funcionalidades Atuais

- 🎨 **Interface SaaS Moderna:** Design limpo com fundo neutro, cards em tons pastel e elementos visuais de alto contraste.
- 📌 **Notas Fixadas Inteligentes:** Pinos dinâmicos que mantêm as notas importantes sempre visíveis, sem interferir na paginação.
- 🕒 **Paginação e Mídia Recente:** Exibição organizada em grid de 5 colunas com limite dinâmico de 5 itens por página.
- 🔍 **Busca & Filtros Avançados:** Filtre em tempo real por palavras-chave, categorias (*General, Work, Study, Personal*) ou paletas de cores.
- 🗑️ **Lixeira (Soft-Delete):** Registro de data/hora de remoção (`DeletedAt`), com opções de restauração rápida ou exclusão permanente do banco.

## 🛠️ Tecnologias Utilizadas

- **Frontend:** Blazor Interactive Server / WebAssembly (Bootstrap 5 + CSS Customizado)
- **Backend:** ASP.NET Core Web API
- **Banco de Dados:** Entity Framework Core / SQL Server (ou SQLite)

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
