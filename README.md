🎮 Jogo do Galo em C# (Console)

Jogo do Galo desenvolvido em C# com interface interativa no terminal utilizando Spectre.Console.
Permite partidas entre dois jogadores ou contra o computador com IA inteligente, incluindo sistema de batalhas, placar global e personalização completa dos jogadores.

⚡ Funcionalidades
👤 Personalização completa dos jogadores:
Nome
Símbolo (X, O, etc.)
Cor no terminal
🤖 Modo contra o computador com IA inteligente
🧠 IA com estratégia:
Tenta ganhar
Bloqueia adversário
Prioriza centro e cantos
🏆 Sistema de placar global:
Vitórias
Empates
Total de jogos
⚔️ Modo Batalhas (melhor de N):
Melhor de 3
Melhor de 5
Personalizado
🔁 Regra dinâmica:
Quem perde começa o próximo jogo
❌ Sistema de desistência:
Tecla configurável (ex: ESC)
🎨 Interface avançada no terminal:
Painéis estilizados
Tabelas e cores dinâmicas
🧠 Inteligência Artificial

A IA segue uma estratégia em níveis:

Ganhar imediatamente (se possível)
Bloquear o adversário
Jogar no centro
Jogar nos cantos
Jogar em qualquer posição livre
🖥️ Interface

O jogo utiliza a biblioteca Spectre.Console para criar:

Painéis informativos
Menus interativos
Tabuleiro estilizado
Feedback visual colorido
🛠️ Tecnologias
C# (.NET)
Spectre.Console
Programação estruturada (sem uso de classes complexas)
🚀 Como usar
1. Instalar dependência

Antes de executar, instala o pacote Spectre.Console:

dotnet add package Spectre.Console
2. Executar o programa
dotnet run
3. Fluxo do jogo
Configurar jogadores:
Nome
Símbolo
Cor
Escolher tecla de desistência
Aceder ao menu principal:
Jogar
Ver placar
Batalhas
Reconfigurar
Jogar normalmente no tabuleiro (1–9)
🎮 Controles
1–9 → Escolher posição no tabuleiro
Tecla definida (ex: ESC) → Desistir da partida
📊 Modos de Jogo
🎯 Partida Rápida

Jogo único entre dois jogadores ou contra IA.

⚔️ Batalhas

Série de jogos onde vence quem atingir primeiro o número de vitórias:

Melhor de 3
Melhor de 5
Personalizado

Inclui:

Histórico de partidas
Estatísticas detalhadas
Taxa de vitória
📁 Estrutura do Código
Jogador → Estrutura com dados do jogador
ConfiguracaoJogo → Configurações globais
Programa → Lógica principal do jogo

Principais módulos:

Interface (painéis e menus)
Lógica do jogo
Inteligência Artificial
Sistema de estatísticas
📌 Observações
O jogo roda totalmente em console
Não utiliza base de dados nem ficheiros externos
Código altamente comentado para fins educativos
