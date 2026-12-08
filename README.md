# Affinity Launcher

O **Affinity Launcher** é um utilitário para Windows que permite iniciar um aplicativo usando apenas os núcleos de CPU selecionados. Ele adiciona uma opção ao menu de contexto de arquivos executáveis e atalhos.

## Funcionalidades

- Integração com o menu de contexto do Windows
- Seleção dos núcleos lógicos disponíveis antes de iniciar um aplicativo
- Instalação e remoção da integração pelo próprio programa

## Tecnologias

- C#
- Windows Forms
- .NET Framework 4.7.2
- Registro do Windows, por meio de `Microsoft.Win32.Registry`

## Requisitos

- Windows
- Para compilar: Visual Studio 2022 com a carga de trabalho **Desenvolvimento para desktop com .NET** e o pacote de desenvolvedor do **.NET Framework 4.7.2**

## Instalação e uso

Quando uma versão executável estiver publicada, ela será disponibilizada na seção [Releases](https://github.com/LukajDev/AffinityLauncher/releases). No momento, ainda não há releases publicados; para usar o aplicativo, compile-o seguindo as instruções abaixo.

1. Execute o programa como administrador para instalar a opção no menu de contexto.
2. Clique com o botão direito em um arquivo `.exe` ou atalho e escolha **Abrir com Afinidade de CPU**.
3. Selecione os núcleos que o aplicativo poderá usar e clique em **Iniciar**.

Para remover a integração, abra novamente o programa como administrador e escolha **Remover Menu de Contexto**.

## Compilar

Clone o repositório:

```bash
git clone https://github.com/LukajDev/AffinityLauncher.git
cd AffinityLauncher
```

Abra `AffinityLauncher.sln` no Visual Studio e compile a solução na configuração desejada. Com o MSBuild disponível no terminal:

```powershell
msbuild .\AffinityLauncher.sln /p:Configuration=Release
```
