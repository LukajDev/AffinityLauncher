# 🖥️ Affinity Launcher

O **Affinity Launcher** é uma ferramenta de produtividade para Windows que simplifica o processo de iniciar aplicativos com uma afinidade de CPU específica.  
Esqueça a navegação manual pelo Gerenciador de Tarefas!  
Com este utilitário, você pode definir em quais núcleos de processador um programa deve rodar com apenas dois cliques, diretamente do **menu de contexto**.

---

## 📑 Sumário
- [Sobre o Projeto](#-sobre-o-projeto)
- [Funcionalidades](#-funcionalidades)
- [Tecnologias Utilizadas](#-tecnologias-utilizadas)
- [Como Usar](#-como-usar)
  - [Instalação](#-instalação)
  - [Uso Diário](#-uso-diário)
  - [Desinstalação](#-desinstalação)
- [Para Desenvolvedores (Compilando o Projeto)](#-para-desenvolvedores-compilando-o-projeto)
  - [Pré-requisitos](#-pré-requisitos)
  - [Passos para Compilação](#-passos-para-compilação)
- [Licença](#-licença)

---

## 📖 Sobre o Projeto
Este projeto nasceu da necessidade de otimizar a execução de softwares pesados, como **jogos**, softwares de **renderização** ou **emuladores**, que podem se beneficiar ao serem restritos a núcleos de CPU específicos, liberando outros núcleos para o sistema operacional e demais tarefas.

O processo padrão para definir a afinidade de CPU é repetitivo e temporário:

1. Abrir o Gerenciador de Tarefas.  
2. Encontrar o processo na aba **Detalhes**.  
3. Clicar com o botão direito > **Definir Afinidade**.  
4. Selecionar os núcleos desejados.  

O **Affinity Launcher** automatiza tudo isso, integrando a funcionalidade diretamente no **menu de atalho** de qualquer executável ou atalho do Windows.

> _(Aqui seria um ótimo lugar para colocar um GIF demonstrando o uso do aplicativo!)_

---

## ⚙️ Funcionalidades
- **Integração com o Menu de Contexto**: adiciona a opção *Abrir com Afinidade de CPU* ao clicar com o botão direito em qualquer arquivo `.exe` ou atalho `.lnk`.  
- **Detecção Dinâmica de CPUs**: a interface exibe automaticamente a quantidade correta de núcleos lógicos disponíveis no seu processador.  
- **Interface Simples e Direta**: uma janela clara permite que você selecione os núcleos desejados antes de iniciar o aplicativo.  
- **Instalador Autônomo**: o próprio executável gerencia a instalação e remoção da opção no menu de contexto, sem a necessidade de instaladores externos.  

---

## 🛠 Tecnologias Utilizadas
- **C# (.NET Framework / .NET 8)** – linguagem principal.  
- **Windows Forms (WinForms)** – interface gráfica de seleção de núcleos.  
- **Registro do Windows** – manipulação para integração com o menu de contexto (`Microsoft.Win32.Registry`).  

---

## 🚀 Como Usar

### 🔹 Instalação
1. Vá para a seção **Releases** deste repositório.  
2. Baixe a versão mais recente do `AffinityLauncher.exe`.  
3. Execute o `AffinityLauncher.exe` como **Administrador**.  
4. Na janela que aparecer, clique no botão **Instalar Menu de Contexto**.  
5. Pronto! A integração está ativa.  

### 🔹 Uso Diário
1. Encontre qualquer aplicativo ou atalho no seu computador (por exemplo, `photoshop.exe` ou um atalho para um jogo).  
2. Clique com o **botão direito** sobre ele.  
3. Selecione a opção **Abrir com Afinidade de CPU**.  
4. Uma janela aparecerá com todos os seus núcleos de CPU.  
   - Desmarque aqueles que você **não** quer que o aplicativo use.  
5. Clique em **Iniciar**.  
6. O aplicativo será executado apenas nos núcleos selecionados.  

### 🔹 Desinstalação
1. Execute novamente o `AffinityLauncher.exe` como **Administrador**.  
2. Clique no botão **Remover Menu de Contexto**.  
3. A opção desaparecerá instantaneamente do menu de atalhos.  

---

## 👨‍💻 Para Desenvolvedores (Compilando o Projeto)

### ✅ Pré-requisitos
- **Visual Studio 2022** (ou superior).  
- **SDK do .NET** (ex.: .NET Framework 4.8 ou .NET 8).  
- Carga de trabalho **“Desenvolvimento para área de trabalho com .NET”** instalada no Visual Studio Installer.  

### ⚡ Passos para Compilação
```bash
git clone https://github.com/SEU-USUARIO/AffinityLauncher.git


---

## 👨‍💻 Para Desenvolvedores (Compilando o Projeto)

### ✅ Pré-requisitos
- **Visual Studio 2022** (ou superior).  
- **SDK do .NET** (ex.: .NET F
