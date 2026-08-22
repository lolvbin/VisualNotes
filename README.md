# 📋 VisualNotes

> O **VisualNotes** é um sistema Full-Stack C# responsivo e moderno, criado para facilitar o gerenciamento de anotações e a estruturação de mapas mentais em um quadro interativo.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Blazor](https://img.shields.io/badge/Blazor-Interactive--Server-512BD4?logo=blazor)
![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?logo=sqlite)
![License](https://img.shields.io/badge/License-MIT-green)

---

<!-- Sugestão: Substitua esta imagem por um GIF mostrando o drag and drop e as conexões no canvas! -->
<img width="1920" height="894" alt="Gif final" src="https://github.com/user-attachments/assets/c92160e8-ff45-40ce-b4a2-7bad3a7b32d4" />

---

## ✨ Funcionalidades

### 🗺️ Quadros Visuais & Mapas Mentais
* **Canvas Interativo:** Organize suas ideias em um espaço 2D infinito. Navegue arrastando a tela e use o scroll para aplicar zoom.
* **Mapeamento e Conexões:** Crie links visuais entre diferentes cards utilizando linhas renderizadas em SVG para construir fluxos lógicos.
* **Layout Automático:** Ferramenta inteligente que reorganiza suas notas na tela baseando-se nas dimensões de cada card para evitar sobreposições.
* **Busca Integrada:** Localize conteúdos rapidamente. Os resultados ganham destaque visual no quadro sem alterar a posição original dos elementos.

### 🎨 Design & Experiência
* **Modo Escuro (Dark Mode):** Interface adaptável com suporte a temas claros e escuros, garantindo conforto visual em modais, menus e no próprio canvas.
* **Visual Moderno:** Elementos SaaS bem definidos, contrastes suaves e responsividade para diferentes tamanhos de tela.

### 🏷️ Organização Inteligente
* **Categorias Customizadas:** Agrupe suas anotações e aplique cores Hex personalizadas que refletem instantaneamente no design dos cards.
* **Pinos e Favoritos:** Fixe anotações importantes no topo ou marque-as como favoritas para acesso instantâneo.
* **Lixeira Segura:** Sistema de exclusão lógica (Soft-Delete) que permite a recuperação de notas deletadas acidentalmente.
* **Migração de Dados:** Ao excluir uma categoria, o sistema oferece a opção de transferir as notas existentes para outra pasta, mantendo a integridade.

---

## 🛠️ Tecnologias Utilizadas

* **Frontend:** Blazor Interactive Server, Bootstrap 5, CSS Customizado e JS Interop.
* **Backend:** ASP.NET Core Web API.
* **Banco de Dados:** SQLite com Entity Framework Core (Migrations e Relacionamentos).
* **Arquitetura:** Padrão DTO, Injeção de Dependências e rotas RESTful.

---

## 🏗️ Estrutura da Solução

```text
VisualNotes/
├── src/
│   ├── VisualNotes.API/      # Web API (Controladores, Domínio e EF Core)
│   ├── VisualNotes.Web/      # Interface Blazor (Componentes, JS Interop)
│   └── VisualNotes.Shared/   # Contratos de Dados (DTOs)

```

---

## 💻 Como Executar o Projeto Localmente

### Pré-requisitos

Certifique-se de ter o [.NET 10 SDK](https://dotnet.microsoft.com/download) instalado.

### Passo a Passo

**1. Clone o repositório:**

```bash
git clone https://github.com/lolvbin/VisualNotes.git
cd VisualNotes

```

**2. Inicie a API (Backend):**

```bash
dotnet run --project src/VisualNotes.API

```

**3. Inicie o Frontend (Blazor):**
Abra uma nova janela de terminal na mesma pasta raiz e execute:

```bash
dotnet run --project src/VisualNotes.Web

```

**4. Acesse a aplicação:**
Abra seu navegador e acesse a URL local gerada no terminal do Blazor (ex: `http://localhost:5102`).
