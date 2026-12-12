# Algoritmo do Banqueiro em C#

Implementação do **Algoritmo do Banqueiro** (Banker's Algorithm) para gerenciamento de recursos em ambiente **multithreaded**, desenvolvida em **C#** como trabalho prático da disciplina de Sistemas Operacionais.

O algoritmo, proposto por Dijkstra, previne **deadlocks** verificando, antes de conceder recursos a um processo, se o sistema permanece em um **estado seguro** — ou seja, se existe uma ordem de execução em que todos os processos conseguem terminar.

## Conceitos trabalhados

- Alocação e liberação de recursos compartilhados
- Verificação de estado seguro antes da concessão
- Concorrência com threads em C#
- Prevenção de deadlock

## Como compilar e executar

Pré-requisito: **SDK do .NET** instalado.

```bash
git clone https://github.com/Jjoaobeco/Algoritmo-Banqueiro.git
cd Algoritmo-Banqueiro
dotnet build
dotnet run
```

> Observação: o projeto é um único arquivo `Program.cs`. Se o `dotnet run` pedir um arquivo de projeto, crie um com `dotnet new console` na pasta e substitua o `Program.cs` gerado pelo deste repositório.
