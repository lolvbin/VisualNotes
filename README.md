# 📋 VisualNotes

> Uma aplicação Full-Stack C# moderna, responsiva e leve para criação e gerenciamento de notas visuais estilo post-it.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Blazor](https://img.shields.io/badge/Blazor-Interactive--Server-512BD4?logo=blazor)
![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?logo=sqlite)
![License](https://img.shields.io/badge/License-MIT-green)

---

## 🚀 Funcionalidades

* 🎨 **Interface em Tons Pastel:** Layout responsivo e reativo construído com Blazor Interactive Server.
* ⚡ **Busca em Tempo Real:** Filtro instantâneo por título, conteúdo ou categoria diretamente no campo de pesquisa.
* 🗄️ **Persistência de Dados:** Banco de dados SQLite integrado com Entity Framework Core e Migrations.
* 🧩 **Arquitetura Compartilhada:** Biblioteca de classes reutilizável (`NoteDto`) compartilhada entre a API e o Frontend, sem duplicação de código.
* 📄 **Paginação Sincronizada:** Controle de paginação sincronizado entre cliente e servidor para melhor performance.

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
