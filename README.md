# Conference Scheduler

Solução em C#/.NET para o teste técnico **Sistema de Gerenciamento de Conferências**.

## Requisitos atendidos

- Múltiplas trilhas.
- Sessão matutina das 09:00 às 12:00.
- Almoço às 12:00.
- Sessão vespertina a partir das 13:00.
- Networking Event iniciando entre 16:00 e 17:00.
- Palestras com duração em minutos ou `relâmpago` com 5 minutos.
- Tratamento de entrada inválida.
- Testes unitários com xUnit.

## Como executar

Requisitos:

- .NET SDK 8 ou superior.

Executar usando arquivo de entrada:

```bash
dotnet run --project src/ConferenceScheduler -- sample-input.txt
```

Executar informando a entrada pelo terminal:

```bash
dotnet run --project src/ConferenceScheduler
```

Depois cole as palestras e finalize a entrada com EOF:

- Windows PowerShell: `Ctrl+Z` e depois `Enter`.
- Linux/macOS/Git Bash: `Ctrl+D`.

## Como executar os testes

```bash
dotnet test
```

## Estratégia do algoritmo

A solução usa backtracking com poda simples:

1. Ordena as palestras por duração decrescente para reduzir tentativas desnecessárias.
2. Calcula a quantidade mínima de trilhas considerando o limite máximo diário de uma trilha.
3. Para cada trilha, tenta preencher a manhã com exatamente 180 minutos.
4. Depois divide as palestras restantes em sessões vespertinas entre 180 e 240 minutos.
5. O Networking Event inicia no fim da tarde ou às 16:00, caso a sessão termine antes das 16:00.

O resultado não precisa ser idêntico ao exemplo, porque existem várias agendas válidas. O importante é respeitar todas as regras de horário.
