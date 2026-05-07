# Projeto Conta Bancária em C#

Sistema de conta bancária que desenvolvido em C# com aplicação console, utilizando Programação Orientada a Objetos, herança, interface, controller, validações, persistência em JSON, histórico de transações, extrato e testes unitários.

---

## Objetivo

O objetivo deste projeto era praticar os principais conceitos de C# e Orientação a Objetos por meio da construção de uma aplicação bancária simples.

---

## Tecnologias utilizadas

- C#
- .NET 10
- Aplicação Console
- Programação Orientada a Objetos
- System.Text.Json
- xUnit
- Git e GitHub

---

## Estrutura do projeto

```text
ProjetoContaBancaria/
├── ContaBancaria/
│   ├── Controller/
│   │   └── ContaController.cs
│   ├── Models/
│   │   ├── Conta.cs
│   │   ├── ContaCorrente.cs
│   │   ├── ContaPoupanca.cs
│   │   ├── TipoConta.cs
│   │   ├── TipoTransacao.cs
│   │   └── Transacao.cs
│   ├── Persistence/
│   │   ├── ContaDataStore.cs
│   │   └── ContaDto.cs
│   ├── Repository/
│   │   └── ContaRepository.cs
│   ├── Util/
│   │   └── Cores.cs
│   ├── Data/
│   │   └── contas.json
│   ├── Menu.cs
│   └── ContaBancaria.csproj
├── ContaBancaria.Tests/
│   ├── ContaControllerTests.cs
│   └── ContaBancaria.Tests.csproj
├── ProjetoContaBancaria.sln
└── README.md
```
---

## Funcionalidades

- Criar conta corrente
- Criar conta poupança
- Listar contas cadastradas
- Buscar conta por número
- Atualizar conta
- Apagar conta
- Sacar
- Depositar
- Transferir entre contas
- Ver extrato
- Salvar dados em JSON
- Carregar dados ao iniciar a aplicação
- Executar testes unitários


---

## Persistência

A persistência é feita em arquivo JSON.

O arquivo é criado automaticamente em:

```text
ContaBancaria/Data/contas.json
```

Sempre que acontece uma alteração nos dados, o sistema salva automaticamente o estado atualizado.

Ao iniciar a aplicação novamente, os dados são carregados do arquivo JSON.

---

## Histórico e extrato

O sistema registra transações para as principais operações bancárias:

- Depósito
- Saque
- Transferência enviada
- Transferência recebida

A opção:

```text
9 - Ver extrato
```

permite consultar o histórico de uma conta.

O extrato mostra informações como:

- ID da transação
- Data
- Tipo da transação
- Valor
- Conta de origem
- Conta de destino
- Descrição

---

## Como executar a aplicação

Na raiz do projeto, execute:

```bash
dotnet run 
```

---

## Como compilar o projeto

```bash
dotnet build
```

---

## Como executar os testes

```bash
dotnet test
```
---

## Testes implementados

O projeto possui testes unitários para validar:

- Cadastro de conta corrente
- Cadastro de conta poupança
- Validação de titular vazio
- Validação de saldo inicial negativo
- Busca de conta por número
- Atualização de conta existente
- Exclusão de conta existente
- Depósito válido
- Depósito inválido
- Saque com saldo suficiente
- Saque sem saldo suficiente
- Saque usando limite da conta corrente
- Transferência entre contas
- Bloqueio de transferência para a mesma conta
- Geração de extrato
- Persistência dos dados em JSON

---

## Melhorias implementadas

Além da estrutura básica do projeto, foram adicionadas as seguintes melhorias:

- Persistência em arquivo JSON
- Histórico de transações
- Extrato por conta
- Testes unitários com xUnit
- Validações de entrada
- Estorno defensivo em transferência
- Organização por camadas

