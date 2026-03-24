using System;
using System.Linq;
//Para poder dar run no programa, por favor inicie pela instalação do NuGet Spectre.Console
//(alguns IDE's podem ter a parte dos packages acessada pelas teclas de atalho Alt+7)
using Spectre.Console;
using Spectre.Console.Rendering;

// ═══════════════════════════════════════════════════════════════════════════════
//  JOGO DO GALO — Trabalho de C#
//  
//  Funcionalidades implementadas:
//    ✓ Cada jogador escolhe nome, símbolo e cor personalizados
//    ✓ Contabilização automática de vitórias e empates
//    ✓ Modo de batalhas (melhor de 3, 5 ou personalizado)
//    ✓ Jogar contra o computador com IA inteligente
//    ✓ Desistência em qualquer momento (tecla ESC)
//    ✓ Regra: quem perde começa o próximo jogo
// ═══════════════════════════════════════════════════════════════════════════════

namespace JogoDoGalo
{
    // ╔═══════════════════════════════════════════════════════════════════════╗
    // ║ ESTRUTURA DE DADOS: JOGADOR                                           ║
    // ╚═══════════════════════════════════════════════════════════════════════╝
    
    /// <summary>
    /// Estrutura que armazena todos os dados de um jogador.
    /// </summary>
    struct Jogador
    {
        public string Nome;        // Nome do jogador (ex: "João", "Maria")
        public char   Simbolo;     // Símbolo no tabuleiro (ex: X, O, *, #)
        public string Cor;         // Cor (ex: "red", "cyan")
        public int    Vitorias;    // Número de vitórias acumuladas
        public bool   EComputador; // true = IA, false = humano
    }
    
    // ╔═══════════════════════════════════════════════════════════════════════╗
    // ║ CONFIGURAÇÃO GLOBAL DO JOGO                                           ║
    // ╚═══════════════════════════════════════════════════════════════════════╝
    
    /// <summary>
    /// Estrutura que armazena configurações globais do jogo.
    /// </summary>
    struct ConfiguracaoJogo
    {
        public char TeclaDesistencia;  // Tecla escolhida pelos jogadores para desistir
    }

    // ╔═══════════════════════════════════════════════════════════════════════╗
    // ║ CLASSE PRINCIPAL DO PROGRAMA                                          ║
    // ╚═══════════════════════════════════════════════════════════════════════╝
    
    class Programa
    {
        // ═══════════════════════════════════════════════════════════════════
        //  CONSTANTES E VARIÁVEIS GLOBAIS
        // ═══════════════════════════════════════════════════════════════════
        
        const int LINHAS  = 3;  // Número de linhas do tabuleiro (sempre 3x3)
        const int COLUNAS = 3;  // Número de colunas do tabuleiro
        
        static int totalEmpates = 0;  // Contador global de empates
        static int totalJogos   = 0;  // Contador global de jogos disputados
        
        static Jogador jogador1;         // Dados do jogador 1
        static Jogador jogador2;         // Dados do jogador 2
        static ConfiguracaoJogo config;  // Configurações globais do jogo
        
        // Cores disponíveis para os jogadores escolherem
        static  string[] CoresDisponiveis = {
            "red", "cyan", "green", "yellow", "blue", "magenta", "white", "orange1"
        };
        
        // Arte ASCII para o título do jogo
        static string[] ArteDoTitulo = {
            " ██████╗  █████╗ ██╗      ██████╗ ",
            "██╔════╝ ██╔══██╗██║     ██╔═══██╗",
            "██║  ███╗███████║██║     ██║   ██║",
            "██║   ██║██╔══██║██║     ██║   ██║",
            "╚██████╔╝██║  ██║███████╗╚██████╔╝",
            " ╚═════╝ ╚═╝  ╚═╝╚══════╝ ╚═════╝ "
        };

        // ═══════════════════════════════════════════════════════════════════
        //  MÉTODOS AUXILIARES PARA CONVERSÕES E VALIDAÇÕES
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Converte uma posição (1-9) em coordenadas de linha e coluna (0-2).
        /// Exemplo: posição 5 → linha 1, coluna 1 (centro do tabuleiro)
        /// </summary>
        static (int linha, int coluna) PosicaoParaCoordenadas(int posicao)
        {
            int linha  = (posicao - 1) / 3;  // Linha: 1-3→0, 4-6→1, 7-9→2
            int coluna = (posicao - 1) % 3;  // Coluna: 1,4,7→0, 2,5,8→1, 3,6,9→2
            return (linha, coluna);
        }
        
        /// <summary>
        /// Verifica se uma célula do tabuleiro está livre (não ocupada por nenhum jogador).
        /// </summary>
        static bool EstaLivre(char[,] tabuleiro, int linha, int coluna)
        {
            char celula = tabuleiro[linha, coluna];
            // A célula está livre so se não conter o símbolo de nenhum dos jogadores
            return celula != jogador1.Simbolo && celula != jogador2.Simbolo;
        }
        
        /// <summary>
        /// Converte o código de uma cor para o nome em português.
        /// </summary>
        static string NomeCor(string cor) => cor switch
        {
            "red"      => "Vermelho",  //red do spectre converte para o vermelho em forma de string para o utilizador ler
            "cyan"     => "Ciano",
            "green"    => "Verde",
            "yellow"   => "Amarelo",
            "blue"     => "Azul",
            "magenta"  => "Magenta",
            "white"    => "Branco",
            "orange1"  => "Laranja",
            _          => cor
        };

        // ═══════════════════════════════════════════════════════════════════
        //  INTERFACE GRÁFICA: PAINÉIS
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Mostra um painel genérico com borda grossa e cabeçalho amarelo.
        /// Usado para menus e informações gerais.
        /// </summary>
        static void MostrarPainel(string cabecalho, string conteudo, bool aguardarTecla = false)
        {
            var painel = new Panel(new Markup(conteudo))
            {
                Header  = new PanelHeader($"[bold yellow] ◈  {cabecalho}  ◈ [/]"),
                Border  = BoxBorder.Heavy,
                Padding = new Padding(2, 1)
            };
            painel.Expand();
            AnsiConsole.Write(painel);
            
            if (aguardarTecla) 
                Console.ReadKey(intercept: true);
        }
        
        /// <summary>
        /// Mostra um painel para conteúdo complexo (como o tabuleiro) com borda arredondada.
        /// </summary>
        static void MostrarPainelConteudo(string cabecalho, IRenderable conteudo, bool aguardarTecla = false)
        {
            var painel = new Panel(conteudo)
            {
                Header  = new PanelHeader($"[bold cyan] ⬡  {cabecalho}  ⬡ [/]"),
                Border  = BoxBorder.Rounded,
                Padding = new Padding(1, 1)
            };
            painel.Expand();
            AnsiConsole.Write(painel);
            
            if (aguardarTecla) 
                Console.ReadKey(intercept: true);
        }
        
        /// <summary>
        /// Mostra um painel de aviso/erro com borda ASCII e cabeçalho vermelho.
        /// </summary>
        static void MostrarAviso(string mensagem)
        {
            var painel = new Panel(new Markup(mensagem))
            {
                Header  = new PanelHeader("[bold red] ⚠  AVISO  ⚠ [/]"),
                Border  = BoxBorder.Ascii,
                Padding = new Padding(2, 0)
            };
            painel.Expand();
            AnsiConsole.Write(painel);
        }
        
        /// <summary>
        /// Mostra um painel de resultado (vitória/empate) com borda dupla.
        /// A cor do cabeçalho pode ser personalizada.
        /// </summary>
        static void MostrarResultado(string cabecalho, string mensagem, string corDestaque = "yellow", bool aguardarTecla = true)
        {
            var painel = new Panel(new Markup(mensagem))
            {
                Header  = new PanelHeader($"[bold {corDestaque}] ★  {cabecalho}  ★ [/]"),
                Border  = BoxBorder.Double,
                Padding = new Padding(3, 1)
            };
            painel.Expand();
            AnsiConsole.Write(painel);
            
            if (aguardarTecla)
                Console.ReadKey(intercept: true); // intercept true para não mostrar a tecla pressionada no console, apenas aguardar a ação do utilizador
        }
        
        /// <summary>
        /// Mostra um painel de entrada de dados com borda quadrada e cabeçalho cinzento.
        /// </summary>
        static void MostrarPainelEntrada(string cabecalho, string instrucao)
        {
            var painel = new Panel(new Markup(instrucao))
            {
                Header  = new PanelHeader($"[grey] »  {cabecalho}  « [/]"),
                Border  = BoxBorder.Square,
                Padding = new Padding(2, 0)
            };
            painel.Expand();
            AnsiConsole.Write(painel);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  CONFIGURAÇÃO DOS JOGADORES
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Pergunta ao utilizador se o jogador é humano ou computador.
        /// Retorna true se for computador (IA), false se for humano.
        /// </summary>
        static bool PedirTipoJogador(int numeroJogador)
        {
            Console.Clear();
            MostrarPainel($"JOGADOR {numeroJogador}",
                $"[white]O Jogador {numeroJogador} é controlado por:[/]\n\n" +
                "[bold yellow]1[/]  [white]Humano[/]\n" +
                "[bold yellow]2[/]  [white]Computador (IA)[/]");
            
            MostrarPainelEntrada("OPÇÃO", "[grey]Escolha:[/]");
            AnsiConsole.Markup("[cyan]  ›  [/]");
            
            string opcao = Console.ReadLine() ?? "1";
            return opcao.Trim() == "2";  // Retorna true se escolheu opção 2 (computador) trim remove espaços em branco no começo e no fim da string
        }
        
        /// <summary>
        /// Pede ao utilizador que introduza o nome do jogador.
        /// Limita o nome a 20 caracteres e retorna um nome padrão(jogador1/2) se deixar em branco.
        /// </summary>
        static string PedirNome(int numeroJogador, string corPadrao)
        {
            Console.Clear();
            MostrarPainel($"JOGADOR {numeroJogador} — NOME",
                $"[white]Introduza o nome do Jogador {numeroJogador}:[/]\n" +
                "[grey](máximo 20 caracteres)[/]");
            
            MostrarPainelEntrada("NOME", "[grey]Nome:[/]");
            AnsiConsole.Markup("[cyan]  ›  [/]");
            
            string nome = Console.ReadLine() ?? $"Jogador {numeroJogador}";
            
            // Se o nome estiver vazio, usa o padrão; senão, limita a 20 caracteres
            if (string.IsNullOrWhiteSpace(nome))
                return $"Jogador {numeroJogador}";
            
            return nome.Trim()[..Math.Min(nome.Trim().Length, 20)]; //Remove espaços em branco e limita a 20 caracteres usando
                                                                    //tipo um substring (..20) para pegar os primeiros 20 caracteres do nome,
                                                                    //se for mais longo que isso
        }
        
        /// <summary>
        /// Pede ao jogador que escolha um símbolo único (um caracter).
        /// Valida: não permite espaços, dígitos, nem símbolos já usados.
        /// </summary>
        static char PedirSimbolo(int numeroJogador, string nomeJogador, string corPadrao, char simboloPadrao)
        {
            Console.Clear();
            MostrarPainel($"JOGADOR {numeroJogador} — SÍMBOLO",
                $"[white]Escolha o símbolo de [{corPadrao}]{nomeJogador}[/] no tabuleiro:[/]\n" +
                "[grey](um único caractere, ex: X O * # @ ...)[/]");
            
            MostrarPainelEntrada("SÍMBOLO", "[grey]Símbolo:[/]");
            
            char simbolo = simboloPadrao;
            bool simboloValido = false;
            
            while (!simboloValido)
            {
                AnsiConsole.Markup("[cyan]  ›  [/]");
                ConsoleKeyInfo tecla = Console.ReadKey(intercept: false);
                Console.WriteLine();
                char c = tecla.KeyChar;
                
                // Validação: não pode ser espaço nem dígito
                if (c == ' ' || char.IsDigit(c)) //IsDigit: se ser um digito
                    MostrarAviso("[red]Símbolo inválido — não use espaços nem dígitos.[/]");
                // Se for o jogador 2, não pode usar o símbolo do jogador 1
                else if (numeroJogador == 2 && c == jogador1.Simbolo)
                    MostrarAviso($"[red]Esse símbolo já pertence a {jogador1.Nome}. Escolha outro.[/]");
                else
                {
                    simbolo = c;
                    simboloValido = true;
                }
            }
            
            return simbolo;
        }
        
        /// <summary>
        /// Pede ao jogador que escolha uma cor da lista disponível.
        /// Valida o número e impede que o jogador 2 escolha a mesma cor do jogador 1.
        /// </summary>
        static string PedirCor(int numeroJogador, string nomeJogador, string corPadrao)
        {
            Console.Clear();
            
            // Constrói a lista de cores disponíveis
            string listaCores = "";
            for (int i = 0; i < CoresDisponiveis.Length; i++)
                listaCores += $"[bold yellow]{i + 1}[/]  [{CoresDisponiveis[i]}]{NomeCor(CoresDisponiveis[i])}[/]\n";
            
            MostrarPainel($"JOGADOR {numeroJogador} — COR",
                $"[white]Escolha a cor de [{corPadrao}]{nomeJogador}[/] no jogo:[/]\n\n" + listaCores);
            
            MostrarPainelEntrada("COR", "[grey]Número da cor:[/]");
            
            string corEscolhida = corPadrao;
            bool corValida = false;
            
            while (!corValida)
            {
                AnsiConsole.Markup("[cyan]  ›  [/]");
                string entrada = Console.ReadLine() ?? "1";
                
                // Tenta converter para número e verifica se está no intervalo válido
                if (int.TryParse(entrada.Trim(), out int indiceCor) &&
                    indiceCor >= 1 && indiceCor <= CoresDisponiveis.Length)
                {
                    corEscolhida = CoresDisponiveis[indiceCor - 1];
                    
                    // Se for o jogador 2, não pode escolher a mesma cor do jogador 1
                    if (numeroJogador == 2 && corEscolhida == jogador1.Cor)
                        MostrarAviso($"[red]Essa cor já pertence a {jogador1.Nome}. Escolha outra.[/]");
                    else
                        corValida = true;
                }
                else
                    MostrarAviso($"[red]Número inválido. Escolha entre 1 e {CoresDisponiveis.Length}.[/]");
            }
            
            return corEscolhida;
        }
        
        /// <summary>
        /// Configura um jogador completo: pergunta tipo (humano/IA), nome, símbolo e cor.
        /// Se for computador, usa valores padrão automaticamente.
        /// </summary>
        static Jogador ConfigurarJogador(int numeroJogador, char simboloPadrao, string corPadrao, bool podeSerComputador = false)
        {
            Jogador j = new Jogador();
            
            // Pergunta se é humano ou computador (apenas para o jogador 2)
            if (podeSerComputador)
                j.EComputador = PedirTipoJogador(numeroJogador);
            
            // Se for computador, configura automaticamente e retorna
            if (j.EComputador)
            {
                j.Nome     = "Computador";
                j.Simbolo  = simboloPadrao;
                j.Cor      = corPadrao;
                j.Vitorias = 0;
                return j;
            }
            
            // Se for humano, pede os dados personalizados
            j.Nome     = PedirNome(numeroJogador, corPadrao);
            j.Simbolo  = PedirSimbolo(numeroJogador, j.Nome, corPadrao, simboloPadrao);
            j.Cor      = PedirCor(numeroJogador, j.Nome, corPadrao);
            j.Vitorias = 0;
            
            return j;
        }
        
        /// <summary>
        /// Pede aos jogadores que escolham uma tecla para desistir do jogo.
        /// Esta tecla pode ser pressionada durante qualquer jogada para abandonar.
        /// </summary>
        static char EscolherTeclaDesistencia()
        {
            Console.Clear();
            MostrarPainel("TECLA DE DESISTÊNCIA",
                "[white]Os jogadores podem desistir a qualquer momento durante o jogo.[/]\n\n" +
                "[grey]Escolha uma tecla que, ao ser pressionada, faz o jogador atual desistir[/]\n" +
                "[grey]e dá a vitória automática ao adversário.[/]\n\n" +
                "[yellow]Exemplos:[/] [grey]Q, Esc, F1, D, etc.[/]");
            
            MostrarPainelEntrada("TECLA DE DESISTÊNCIA", "[grey]Pressione a tecla escolhida:[/]");
            AnsiConsole.Markup("[cyan]  ›  [/]");
            
            ConsoleKeyInfo tecla = Console.ReadKey(intercept: false);
            Console.WriteLine();
            
            // Mostra confirmação da tecla escolhida
            string nomeTecla;
            if (tecla.Key == ConsoleKey.Escape)
                nomeTecla = "ESC";
            else if (tecla.Key == ConsoleKey.F1)
                nomeTecla = "F1";
            else if (tecla.Key == ConsoleKey.F2)
                nomeTecla = "F2";
            else
                nomeTecla = tecla.KeyChar.ToString().ToUpper();
            
            Console.Clear();
            MostrarPainel("CONFIRMAÇÃO",
                $"[white]Tecla de desistência escolhida:[/] [bold yellow]{nomeTecla}[/]\n\n" +
                "[grey]Durante o jogo, se qualquer jogador pressionar esta tecla,[/]\n" +
                "[grey]desistirá automaticamente e o adversário vencerá.[/]\n\n" +
                "[grey]Pressione qualquer tecla para continuar...[/]",
                aguardarTecla: true);
            
            return tecla.KeyChar;
        }
        
        /// <summary>
        /// Executa o processo de configuração para ambos os jogadores.
        /// Mostra uma mensagem inicial e final de confirmação.
        /// </summary>
        static void ConfigurarJogadores()
        {
            Console.Clear();
            MostrarPainel("CONFIGURAÇÃO",
                "[white]Antes de começar, cada jogador configura o seu perfil.[/]\n\n" +
                "[grey]Serão pedidos: nome, símbolo, cor e tecla de desistência.[/]\n\n" +
                "[grey]Pressione qualquer tecla para continuar...[/]",
                aguardarTecla: true);
            
            // Configura os dois jogadores com valores padrão diferentes
            jogador1 = ConfigurarJogador(1, 'X', "red",  podeSerComputador: false);
            jogador2 = ConfigurarJogador(2, 'O', "cyan", podeSerComputador: true);
            
            // Pede aos jogadores que escolham a tecla de desistência
            config.TeclaDesistencia = EscolherTeclaDesistencia();
            
            // Mostra resumo da configuração
            Console.Clear();
            MostrarResultado("PRONTOS",
                $"[bold {jogador1.Cor}]{jogador1.Nome}[/]  [{jogador1.Cor}]{jogador1.Simbolo}[/]   vs   " +
                $"[bold {jogador2.Cor}]{jogador2.Nome}[/]  [{jogador2.Cor}]{jogador2.Simbolo}[/]\n\n" +
                "[grey]Que vença o melhor! Pressione qualquer tecla...[/]",
                corDestaque: "yellow");
        }

        // ═══════════════════════════════════════════════════════════════════
        //  PLACAR E ESTATÍSTICAS
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Mostra o placar global com vitórias de cada jogador, empates e total de jogos.
        /// </summary>
        static void MostrarPlacar()
        {
            Console.Clear();
            
            // Cria uma grelha com duas colunas: jogador e vitórias
            var grelha = new Grid();
            grelha.AddColumn(new GridColumn().NoWrap().PadRight(2));//criterios do spectre console.
            grelha.AddColumn(new GridColumn().NoWrap());
            
            // Adiciona as linhas com os dados dos jogadores
            grelha.AddRow(
                $"[bold {jogador1.Cor}] {jogador1.Simbolo}  {jogador1.Nome}[/]",
                $"[bold white]{jogador1.Vitorias} vitória(s)[/]");
            grelha.AddRow(
                $"[bold {jogador2.Cor}] {jogador2.Simbolo}  {jogador2.Nome}[/]",
                $"[bold white]{jogador2.Vitorias} vitória(s)[/]");
            grelha.AddRow("[grey]   Empates[/]",        $"[grey]{totalEmpates}[/]");
            grelha.AddRow("", "");
            grelha.AddRow("[grey]   Total de jogos[/]", $"[grey]{totalJogos}[/]");
            
            // Mostra a grelha dentro de um painel
            var painel = new Panel(Align.Center(grelha))
            {
                Header  = new PanelHeader("[bold yellow] ◈  PLACAR GLOBAL  ◈ [/]"),
                Border  = BoxBorder.Heavy,
                Padding = new Padding(4, 2)
            };
            painel.Expand();
            AnsiConsole.Write(painel);
            
            MostrarPainelEntrada("CONTINUAR", "[grey]Pressione qualquer tecla para voltar ao menu...[/]");
            Console.ReadKey(intercept: true);
        }

        // ═══════════════════════════════════════════════════════════════════
        //  TABULEIRO: VISUALIZAÇÃO E INICIALIZAÇÃO
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Formata uma célula do tabuleiro com a cor apropriada.
        /// Se a célula contém um símbolo de jogador, usa a cor desse jogador.
        /// Se está vazia, mostra o número da posição em cinzento.
        /// </summary>
        static string FormatarCelula(char celula)
        {
            if (celula == jogador1.Simbolo)
                return $"[bold {jogador1.Cor}] {celula} [/]";
            
            if (celula == jogador2.Simbolo)
                return $"[bold {jogador2.Cor}] {celula} [/]";
            
            // Posição livre: mostra o número em cinzento
            return $"[grey] {celula} [/]";
        }
        
        /// <summary>
        /// Mostra o tabuleiro 3x3 numa tabela formatada dentro de um painel.
        /// Opcionalmente mostra informação adicional abaixo do tabuleiro (ex: vez de quem é).
        /// </summary>
        static void MostrarTabuleiro(char[,] tabuleiro, string infoTurno = "")
        {
            // Cria uma tabela com borda grossa e sem cabeçalhos
            var tabela = new Table();
            tabela.Border(TableBorder.Heavy);
            tabela.HideHeaders();
            tabela.ShowRowSeparators();
            
            // Adiciona 3 colunas centradas
            tabela.AddColumn(new TableColumn(" ").Centered());
            tabela.AddColumn(new TableColumn(" ").Centered());
            tabela.AddColumn(new TableColumn(" ").Centered());
            
            // Adiciona as 3 linhas do tabuleiro
            for (int i = 0; i < LINHAS; i++)
            {
                tabela.AddRow(
                    FormatarCelula(tabuleiro[i, 0]),
                    FormatarCelula(tabuleiro[i, 1]),
                    FormatarCelula(tabuleiro[i, 2]));
            }
            
            // Se há informação de turno, adiciona abaixo do tabuleiro
            IRenderable corpo = string.IsNullOrEmpty(infoTurno) //Coisas precisas para o Spectre como o "IRenderable"
                ? (IRenderable)Align.Center(tabela)
                : (IRenderable)new Rows(Align.Center(tabela), new Markup("\n" + infoTurno));
            
            MostrarPainelConteudo("JOGO DO GALO", corpo);
        }
        
        /// <summary>
        /// Inicializa o tabuleiro com números de 1 a 9.
        /// Estes números representam as posições disponíveis para jogar.
        /// </summary>
        static void InicializarTabuleiro(char[,] tabuleiro)
        {
            int numero = 1;
            for (int i = 0; i < LINHAS; i++)
            {
                for (int j = 0; j < COLUNAS; j++)
                {
                    // Converte o número para caractere: 1→'1', 2→'2', etc.
                    tabuleiro[i, j] = (char)('0' + numero);
                    numero++;
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════════
        //  LÓGICA DE VITÓRIA
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Verifica se o jogador com o símbolo dado venceu o jogo.
        /// Verifica todas as linhas, colunas e as duas diagonais.
        /// </summary>
        static bool VerificarVitoria(char[,] tabuleiro, char simbolo)
        {
            // Verifica as 3 linhas horizontais
            for (int i = 0; i < 3; i++)
            {
                if (tabuleiro[i, 0] == simbolo && 
                    tabuleiro[i, 1] == simbolo && 
                    tabuleiro[i, 2] == simbolo)
                    return true;
            }
            
            // Verifica as 3 colunas verticais
            for (int j = 0; j < 3; j++)
            {
                if (tabuleiro[0, j] == simbolo && 
                    tabuleiro[1, j] == simbolo && 
                    tabuleiro[2, j] == simbolo)
                    return true;
            }
            
            // Verifica a diagonal principal (↘): posições (0,0), (1,1), (2,2)
            if (tabuleiro[0, 0] == simbolo && 
                tabuleiro[1, 1] == simbolo && 
                tabuleiro[2, 2] == simbolo)
                return true;
            
            // Verifica a diagonal secundária (↙): posições (0,2), (1,1), (2,0)
            if (tabuleiro[0, 2] == simbolo && 
                tabuleiro[1, 1] == simbolo && 
                tabuleiro[2, 0] == simbolo)
                return true;
            
            // Se nenhuma condição de vitória foi encontrada, retorna false
            return false;
        }

        // ═══════════════════════════════════════════════════════════════════
        //  INTELIGÊNCIA ARTIFICIAL (COMPUTADOR)
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Procura uma jogada que complete 3 em linha para o símbolo dado.
        /// Testa cada posição livre simulando uma jogada.
        /// Retorna a posição (1-9) que resulta em vitória, ou -1 se não existir.
        /// </summary>
        static int EncontrarJogadaVitoria(char[,] tabuleiro, char simbolo)
        {
            // Testa cada uma das 9 posições do tabuleiro
            for (int pos = 1; pos <= 9; pos++)
            {
                var (linha, coluna) = PosicaoParaCoordenadas(pos);
                
                // Se a posição já está ocupada, passa para a próxima
                if (!EstaLivre(tabuleiro, linha, coluna))
                    continue;
                
                // Simula uma jogada nesta posição
                char valorOriginal = tabuleiro[linha, coluna];
                tabuleiro[linha, coluna] = simbolo;
                
                // Verifica se essa jogada resulta em vitória
                bool ganha = VerificarVitoria(tabuleiro, simbolo);
                
                // Desfaz a simulação (restaura o valor original)
                tabuleiro[linha, coluna] = valorOriginal;
                
                // Se a simulação resultou em vitória, retorna esta posição
                if (ganha) 
                    return pos;
            }
            
            // Nenhuma jogada de vitória foi encontrada
            return -1;
        }
        
        /// <summary>
        /// IA com estratégia em 5 níveis de prioridade:
        ///   1. Ganhar imediatamente (se possível)
        ///   2. Bloquear vitória do adversário
        ///   3. Jogar no centro (posição 5)
        ///   4. Jogar num canto (posições 1, 3, 7, 9)
        ///   5. Jogar em qualquer posição livre
        /// </summary>
        static int EscolherJogadaIA(char[,] tabuleiro, char simboloIA, char simboloAdversario)
        {
            // PRIORIDADE 1: Tenta ganhar o jogo imediatamente
            int jogada = EncontrarJogadaVitoria(tabuleiro, simboloIA);
            if (jogada != -1) 
                return jogada;
            
            // PRIORIDADE 2: Bloqueia o adversário (impede vitória dele)
            jogada = EncontrarJogadaVitoria(tabuleiro, simboloAdversario);
            if (jogada != -1) 
                return jogada;
            
            // PRIORIDADE 3: Joga no centro se estiver livre
            // Posição 5 = linha 1, coluna 1 (centro do tabuleiro 3x3)
            if (EstaLivre(tabuleiro, 1, 1))
                return 5;
            
            // PRIORIDADE 4: Joga num dos cantos se estiver livre
            // Cantos são as posições estratégicas: 1, 3, 7, 9
            int[] cantos = { 1, 3, 7, 9 };
            foreach (int canto in cantos)
            {
                var (linha, coluna) = PosicaoParaCoordenadas(canto);
                if (EstaLivre(tabuleiro, linha, coluna))
                    return canto;
            }
            
            // PRIORIDADE 5: Joga em qualquer posição livre restante
            for (int i = 1; i <= 9; i++)
            {
                var (linha, coluna) = PosicaoParaCoordenadas(i);
                if (EstaLivre(tabuleiro, linha, coluna))
                    return i;
            }
            
            // Não deveria chegar aqui (tabuleiro cheio)
            return -1;
        }

        // ═══════════════════════════════════════════════════════════════════
        //  EXECUÇÃO DE JOGADAS (HUMANO E COMPUTADOR)
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Executa a jogada de um jogador (humano ou computador).
        /// Se for humano, pede input do utilizador e valida.
        /// Se for computador, calcula a melhor jogada com IA.
        /// Retorna true se o jogador desistiu (pressionou a tecla configurada), false caso contrário.
        /// </summary>
        static bool EfetuarJogada(char[,] tabuleiro, Jogador jogadorAtual, Jogador adversario)
        {
            // ─────────────────────────────────────────────────────────────
            // CASO 1: JOGADOR É COMPUTADOR (IA)
            // ─────────────────────────────────────────────────────────────
            if (jogadorAtual.EComputador)
            {
                MostrarPainelEntrada("COMPUTADOR A JOGAR",
                    $"[{jogadorAtual.Cor}]{jogadorAtual.Nome}[/] [white]está a calcular a jogada...[/]");
                
                // Pequena pausa para criar suspense (900ms)
                System.Threading.Thread.Sleep(900);
                
                // Calcula a melhor jogada usando IA
                int posicao = EscolherJogadaIA(tabuleiro, jogadorAtual.Simbolo, adversario.Simbolo);
                var (linha, coluna) = PosicaoParaCoordenadas(posicao);
                
                // Coloca o símbolo no tabuleiro
                tabuleiro[linha, coluna] = jogadorAtual.Simbolo;
                
                return false;  // Computador não pode desistir
            }
            
            // ─────────────────────────────────────────────────────────────
            // CASO 2: JOGADOR É HUMANO
            // ─────────────────────────────────────────────────────────────
            
            // Obtém o nome da tecla de desistência para mostrar na mensagem
            string nomeTeclaDesistencia = config.TeclaDesistencia.ToString().ToUpper();
            if (config.TeclaDesistencia == 27 || config.TeclaDesistencia == '\u001b')  // ESC
                nomeTeclaDesistencia = "ESC";
            
            int posicaoEscolhida = 0;
            int lin = 0, col = 0;  // Inicializa as variáveis para evitar erro de compilação
            
            do
            {
                MostrarPainelEntrada("JOGADA",
                    $"[bold {jogadorAtual.Cor}]{jogadorAtual.Nome}[/] [white]— escolha uma posição (1-9)[/]\n" +
                    $"[grey]Pressione [[{nomeTeclaDesistencia}]] para desistir.[/]");
                AnsiConsole.Markup("[cyan]  ›  [/]");
                
                ConsoleKeyInfo tecla = Console.ReadKey(intercept: false);
                Console.WriteLine();
                
                // Verifica se o jogador pressionou a tecla de desistência configurada
                // Compara tanto o KeyChar quanto certas teclas especiais (ESC, F1, etc.)
                bool desistiu = false;
                
                if (config.TeclaDesistencia == 27 || config.TeclaDesistencia == '\u001b') //27 e o codigo decimal do caracter ESC
                {
                    // Tecla ESC foi configurada
                    if (tecla.Key == ConsoleKey.Escape)
                        desistiu = true;
                }
                else
                {
                    // Compara o caractere (case-insensitive para letras)
                    if (char.ToUpper(tecla.KeyChar) == char.ToUpper(config.TeclaDesistencia))
                        desistiu = true;
                }
                
                if (desistiu) 
                    return true;
                
                // Tenta converter a tecla para número (1-9)
                try
                {
                    posicaoEscolhida = int.Parse(tecla.KeyChar.ToString());
                }
                catch
                {
                    MostrarAviso("[red]Entrada inválida. Use um número entre 1 e 9.[/]");
                    continue;
                }
                
                // Valida se está no intervalo permitido
                if (posicaoEscolhida < 1 || posicaoEscolhida > 9)
                {
                    MostrarAviso("[red]Número inválido. Escolha entre 1 e 9.[/]");
                    continue;
                }
                
                // Converte para coordenadas do tabuleiro
                (lin, col) = PosicaoParaCoordenadas(posicaoEscolhida);
                
                // Verifica se a posição está ocupada
                if (!EstaLivre(tabuleiro, lin, col))
                {
                    MostrarAviso("[red]Esta posição já está ocupada — escolha outra.[/]");
                }
                
            } while (!EstaLivre(tabuleiro, lin, col));  // Repete enquanto a posição estiver ocupada
            
            // Coloca o símbolo do jogador na posição escolhida
            tabuleiro[lin, col] = jogadorAtual.Simbolo;
            
            return false;  // Jogada executada com sucesso (não desistiu)
        }

        // ═══════════════════════════════════════════════════════════════════
        //  CICLO PRINCIPAL DE UM JOGO
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Executa um jogo completo de Jogo do Galo entre dois jogadores.
        /// Os jogadores alternam turnos até haver um vencedor ou empate.
        /// Retorna o Jogador vencedor, ou um Jogador vazio (símbolo ' ') em caso de empate.
        /// </summary>
        static Jogador Jogo(Jogador quemComeca, Jogador outroJogador)
        {
            // Inicializa o estado do jogo
            char[,] tabuleiro        = new char[LINHAS, COLUNAS];
            int     jogadasEfetuadas = 0;
            Jogador atual            = quemComeca;
            Jogador adversario       = outroJogador;
            
            Console.Clear();
            
            // Preenche o tabuleiro com os números 1-9
            InicializarTabuleiro(tabuleiro);
            
            // Mostra o tabuleiro inicial
            string infoTurno = $"[bold {atual.Cor}]{atual.Nome}  [{atual.Cor}]{atual.Simbolo}[/]  começa![/]";
            MostrarTabuleiro(tabuleiro, infoTurno);
            
            // ───────────────────────────────────────────────────────────
            // CICLO PRINCIPAL: Alterna entre os jogadores até terminar
            // ───────────────────────────────────────────────────────────
            do
            {
                // Executa a jogada do jogador atual
                bool desistiu = EfetuarJogada(tabuleiro, atual, adversario);
                
                // Se o jogador desistiu, o adversário vence automaticamente
                if (desistiu)
                {
                    MostrarResultado("DESISTÊNCIA",
                        $"[{atual.Cor}]{atual.Nome}[/] abandonou o jogo.\n\n" +
                        $"[bold {adversario.Cor}]🏆  {adversario.Nome} vence por desistência![/]",
                        corDestaque: adversario.Cor);
                    return adversario;
                }
                
                Console.Clear();
                
                // Verifica se o jogador atual fez 3 em linha (vitória)
                if (VerificarVitoria(tabuleiro, atual.Simbolo))
                {
                    MostrarTabuleiro(tabuleiro);
                    return atual;  // Retorna o vencedor
                }
                
                jogadasEfetuadas++;
                
                // Alterna o turno: troca atual ↔ adversario
                Jogador temp = atual;
                atual = adversario;
                adversario   = temp;
                
                // Mostra o tabuleiro atualizado com a informação de quem joga
                string turno = $"[bold {atual.Cor}] {atual.Simbolo}  Vez de {atual.Nome}[/]";
                MostrarTabuleiro(tabuleiro, turno);
                
            } while (jogadasEfetuadas < 9);  // Máximo de 9 jogadas (tabuleiro 3x3)
            
            // Se chegou aqui, o tabuleiro está cheio sem vencedor = EMPATE
            MostrarTabuleiro(tabuleiro);
            return new Jogador { Nome = "", Simbolo = ' ' };  // Retorna jogador vazio para indicar empate
        }

        // ═══════════════════════════════════════════════════════════════════
        //  MODO BATALHA (MELHOR DE N)
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Atualiza as estatísticas após um jogo e retorna quem começa o próximo.
        /// Regra: o perdedor começa o próximo jogo; em caso de empate, quem começou continua.
        /// </summary>
        static (int vitorias1, int vitorias2, int empates, Jogador proximoComeca, Jogador proximoOutro, string historico) 
            ProcessarResultadoJogo(Jogador vencedor, int numJogo, int vit1, int vit2, int emp, Jogador quemComecou, Jogador outro)
        {
            // CASO 1: EMPATE (símbolo vazio indica empate)
            if (vencedor.Simbolo == ' ')
            {
                MostrarResultado("EMPATE",
                    "[yellow]Empate! Nenhum ponto atribuído neste jogo.[/]\n\n" +
                    "[grey]Pressione qualquer tecla para continuar...[/]",
                    "yellow");
                
                emp++;
                totalEmpates++;
                
                // Em caso de empate, quem começou continua a começar
                return (vit1, vit2, emp, quemComecou, outro, $"Jogo {numJogo}: [yellow]Empate[/]");
            }
            
            // CASO 2: JOGADOR 1 VENCEU
            if (vencedor.Simbolo == jogador1.Simbolo)
            {
                MostrarResultado("VITÓRIA",
                    $"[bold {jogador1.Cor}] {jogador1.Simbolo}  {jogador1.Nome} venceu este jogo![/]\n\n" +
                    "[grey]Pressione qualquer tecla para continuar...[/]",
                    jogador1.Cor);
                
                vit1++;
                
                // O perdedor (jogador2) começa o próximo jogo
                return (vit1, vit2, emp, jogador2, jogador1, $"Jogo {numJogo}: [{jogador1.Cor}]{jogador1.Nome}[/] venceu");
            }
            
            // CASO 3: JOGADOR 2 VENCEU
            else
            {
                MostrarResultado("VITÓRIA",
                    $"[bold {jogador2.Cor}] {jogador2.Simbolo}  {jogador2.Nome} venceu este jogo![/]\n\n" +
                    "[grey]Pressione qualquer tecla para continuar...[/]",
                    jogador2.Cor);
                
                vit2++;
                
                // O perdedor (jogador1) começa o próximo jogo
                return (vit1, vit2, emp, jogador1, jogador2, $"Jogo {numJogo}: [{jogador2.Cor}]{jogador2.Nome}[/] venceu");
            }
        }
        
        /// <summary>
        /// Mostra o resumo estatístico completo de uma série de batalhas.
        /// Inclui vitórias, empates, taxas de vitória e histórico de jogos.
        /// </summary>
        static void MostrarEstatisticasSerie(int jogosSerie, int vitorias1, int vitorias2, int empatesSerie, string[] historicoJogos)
        {
            Console.Clear();
            
            // Cria grelha com estatísticas com Spectre.Console
            var grelha = new Grid();
            grelha.AddColumn(new GridColumn().NoWrap().PadRight(2));
            grelha.AddColumn(new GridColumn().NoWrap());
            
            grelha.AddRow("[grey]Jogos disputados[/]",  $"[white]{jogosSerie}[/]");
            grelha.AddRow($"[{jogador1.Cor}]Vitórias {jogador1.Nome}[/]", $"[bold white]{vitorias1}[/]");
            grelha.AddRow($"[{jogador2.Cor}]Vitórias {jogador2.Nome}[/]", $"[bold white]{vitorias2}[/]");
            grelha.AddRow("[grey]Empates[/]",            $"[grey]{empatesSerie}[/]");
            grelha.AddRow("", "");
            
            // Calcula taxas de vitória em percentagem
            double taxaJ1;
            double taxaJ2;
            if (jogosSerie > 0)
            {
                taxaJ1 = Math.Round(vitorias1 * 100.0 / jogosSerie, 1);
                taxaJ2 = Math.Round(vitorias2 * 100.0 / jogosSerie, 1);
            }
            else
            {
                taxaJ1 = 0;
                taxaJ2 = 0;
            }
            grelha.AddRow($"[{jogador1.Cor}]Taxa vitória {jogador1.Nome}[/]", $"[white]{taxaJ1}%[/]");
            grelha.AddRow($"[{jogador2.Cor}]Taxa vitória {jogador2.Nome}[/]", $"[white]{taxaJ2}%[/]");
            
            // Mostra painel com estatísticas e histórico
            var painel = new Panel(
                new Rows(
                    Align.Center(grelha),
                    new Markup("\n[grey]— Histórico —[/]\n"),
                    new Markup(string.Join("\n", historicoJogos))
                ))
            {
                Header  = new PanelHeader("[bold yellow] ◈  RESUMO ESTATÍSTICO  ◈ [/]"),
                Border  = BoxBorder.Heavy,
                Padding = new Padding(4, 1)
            };
            painel.Expand();
            AnsiConsole.Write(painel);
            
            MostrarPainelEntrada("CONTINUAR", "[grey]Pressione qualquer tecla para voltar ao menu...[/]");
            Console.ReadKey(intercept: true);
        }
        
        /// <summary>
        /// Executa uma série de batalhas no formato "melhor de N".
        /// O primeiro jogador a atingir 'vitoriasPara' vitórias vence a série.
        /// Aplica a regra: o perdedor começa o próximo jogo.
        /// </summary>
        static void SerieDeBatalhas(int vitoriasPara = 2)
        {
            // Inicializa contadores da série
            int vitorias1    = 0;
            int vitorias2    = 0;
            int empatesSerie = 0;
            int jogosSerie   = 0;
            
            // Define quem começa a série
            Jogador quemComeca   = jogador1;
            Jogador outroJogador = jogador2;
            
            // Array para guardar o histórico de cada jogo
            string[] historicoJogos = new string[vitoriasPara * 2];
            int indiceHist = 0;
            
            // ───────────────────────────────────────────────────────────
            // CICLO: Joga até alguém atingir o número de vitórias necessário
            // ───────────────────────────────────────────────────────────
            while (vitorias1 < vitoriasPara && vitorias2 < vitoriasPara)
            {
                Console.Clear();
                
                // Mostra mini-placar antes de cada jogo
                var grelhaMini = new Grid();
                grelhaMini.AddColumn(new GridColumn().NoWrap().PadRight(4));
                grelhaMini.AddColumn(new GridColumn().NoWrap());
                grelhaMini.AddRow(
                    $"[bold {jogador1.Cor}] {jogador1.Simbolo}  {jogador1.Nome}[/]",
                    $"[bold white]{vitorias1}[/]");
                grelhaMini.AddRow(
                    $"[bold {jogador2.Cor}] {jogador2.Simbolo}  {jogador2.Nome}[/]",
                    $"[bold white]{vitorias2}[/]");
                
                // Painel informativo da série
                var painelSerie = new Panel(
                    new Rows(
                        Align.Center(grelhaMini),
                        new Markup($"\n[grey]Precisam de [white]{vitoriasPara}[/] vitória(s) para ganhar a série[/]"),
                        new Markup($"\n[grey]Começa: [bold {quemComeca.Cor}]{quemComeca.Nome}[/][/]"),
                        new Markup("\n[grey]Pressione qualquer tecla para iniciar...[/]")
                    ))
                {
                    Header  = new PanelHeader($"[bold yellow] ◈  MELHOR DE {vitoriasPara * 2 - 1}  ◈ [/]"),
                    Border  = BoxBorder.Heavy,
                    Padding = new Padding(4, 1)
                };
                painelSerie.Expand();
                AnsiConsole.Write(painelSerie);
                Console.ReadKey(intercept: true);
                
                // Executa um jogo
                Jogador vencedor = Jogo(quemComeca, outroJogador);
                jogosSerie++;
                totalJogos++;
                Console.Clear();
                
                // Processa o resultado e atualiza quem começa o próximo
                var resultado = ProcessarResultadoJogo(vencedor, jogosSerie, vitorias1, vitorias2, 
                                                       empatesSerie, quemComeca, outroJogador);
                vitorias1    = resultado.vitorias1;
                vitorias2    = resultado.vitorias2;
                empatesSerie = resultado.empates;
                quemComeca   = resultado.proximoComeca;
                outroJogador = resultado.proximoOutro;
                
                historicoJogos[indiceHist++] = resultado.historico;
            }
            
            // ───────────────────────────────────────────────────────────
            // FIM DA SÉRIE: Determina o vencedor e atualiza placar global
            // ───────────────────────────────────────────────────────────
            Console.Clear();
            
            bool j1VenceuSerie = vitorias1 >= vitoriasPara;
            Jogador vencedorSerie = j1VenceuSerie ? jogador1 : jogador2;
            
            // Incrementa o contador de séries vencidas
            if (j1VenceuSerie) 
                jogador1.Vitorias++;
            else 
                jogador2.Vitorias++;
            
            // Mostra o vencedor da série
            MostrarResultado("SÉRIE TERMINADA",
                $"[bold {vencedorSerie.Cor}]🏆  {vencedorSerie.Nome} venceu a série!\n\n" +
                $"     Resultado:  {jogador1.Nome} {vitorias1} — {vitorias2} {jogador2.Nome}[/]",
                corDestaque: vencedorSerie.Cor);
            
            // Mostra estatísticas detalhadas da série
            MostrarEstatisticasSerie(jogosSerie, vitorias1, vitorias2, empatesSerie, 
                                     historicoJogos[..indiceHist]);
            
            Console.Clear();
        }

        // ═══════════════════════════════════════════════════════════════════
        //  MENUS
        // ═══════════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Mostra o sub-menu de batalhas e retorna a opção escolhida (1-4).
        /// </summary>
        static char SubMenuBatalhas()
        {
            Console.Clear();
            
            var painel = new Panel(new Markup(
                $"[bold yellow]1[/]  [white]Melhor de 3[/]   [grey](primeiros 2 de {jogador1.Nome} ou {jogador2.Nome})[/]\n" +
                $"[bold yellow]2[/]  [white]Melhor de 5[/]   [grey](primeiros 3)[/]\n" +
                "[bold yellow]3[/]  [white]Personalizar[/]  [grey](escolha o nº de vitórias)[/]\n\n" +
                "[bold red]4[/]  [grey]Voltar ao menu principal[/]"))
            {
                Header  = new PanelHeader("[bold yellow] ◈  BATALHAS  ◈ [/]"),
                Border  = BoxBorder.Heavy,
                Padding = new Padding(4, 1)
            };
            painel.Expand();
            AnsiConsole.Write(painel);
            
            MostrarPainelEntrada("OPÇÃO", "[grey]Escolha uma opção:[/]");
            AnsiConsole.Markup("[cyan]  ›  [/]");
            
            string linha = Console.ReadLine() ?? "4";
            return linha.Length > 0 ? linha[0] : '4';
        }
        
        /// <summary>
        /// Mostra o menu principal do jogo e retorna a opção escolhida (1-5).
        /// </summary>
        static char MenuPrincipal()
        {
            Console.Clear();
            
            // Painel com o título em arte ASCII
            var painelTitulo = new Panel(
                Align.Center(new Markup(
                    string.Join("\n", Array.ConvertAll(ArteDoTitulo, l => $"[bold yellow]{l}[/]")) +
                    "\n\n[grey]  ——  Jogo do Galo para dois jogadores  ——[/]"
                )))
            {
                Border  = BoxBorder.Double,
                Padding = new Padding(2, 1)
            };
            painelTitulo.Expand();
            AnsiConsole.Write(painelTitulo);
            
            // Painel com as opções do menu
            var painelMenu = new Panel(new Markup(
                "[bold yellow]1[/]  [white]Jogar[/]            [grey]— partida rápida entre os jogadores[/]\n" +
                "[bold yellow]2[/]  [white]Ver Placar[/]       [grey]— histórico de vitórias[/]\n" +
                "[bold yellow]3[/]  [white]Batalhas[/]         [grey]— série melhor de N jogos[/]\n" +
                "[bold yellow]4[/]  [white]Reconfigurar[/]     [grey]— alterar nomes, símbolos e cores[/]\n\n" +
                "[bold red]5[/]  [grey]Sair[/]"))
            {
                Header  = new PanelHeader("[bold yellow] ◈  MENU PRINCIPAL  ◈ [/]"),
                Border  = BoxBorder.Heavy,
                Padding = new Padding(4, 1)
            };
            painelMenu.Expand();
            AnsiConsole.Write(painelMenu);
            
            MostrarPainelEntrada("OPÇÃO", "[grey]Escolha uma opção:[/]");
            AnsiConsole.Markup("[cyan]  ›  [/]");
            
            string linha = Console.ReadLine() ?? "5";
            return linha.Length > 0 ? linha[0] : '5';
        }

        // ═══════════════════════════════════════════════════════════════════
        //  PONTO DE ENTRADA DA APLICAÇÃO
        // ═══════════════════════════════════════════════════════════════════
        
        static void Main(string[] args)
        {
            // Define encoding UTF-8 para suportar caracteres especiais
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Inicializa a configuração do jogo com valores padrão
            config = new ConfiguracaoJogo { TeclaDesistencia = '\u001b' };  // ESC por padrão
            
            // Configuração inicial dos jogadores (definição dos nomes, símbolos, cores, tecla de desistencia, etc...)
            ConfigurarJogadores();
            
            // Sorteia quem começa o primeiro jogo
            Random rng = new Random();
            bool j1Comeca = rng.Next(2) == 0;
            Jogador quemComeca = j1Comeca ? jogador1 : jogador2;
            Jogador outroJogador = j1Comeca ? jogador2 : jogador1;
            
            // ───────────────────────────────────────────────────────────
            // CICLO PRINCIPAL: Menu e processamento de opções
            // ───────────────────────────────────────────────────────────
            char opcao = ' ';
            do
            {
                opcao = MenuPrincipal();
                
                switch (opcao)
                {
                    // ═══════════════════════════════════════════════════
                    // OPÇÃO 1: JOGAR
                    // ═══════════════════════════════════════════════════
                    case '1':
                        Jogador vencedor = Jogo(quemComeca, outroJogador);
                        Console.Clear();
                        totalJogos++;
                        
                        // Processa resultado: empate ou vitória
                        if (vencedor.Simbolo == ' ')
                        {
                            // EMPATE
                            MostrarResultado("EMPATE",
                                "[yellow]Nenhum jogador venceu — empate![/]\n\n" +
                                "[grey]Pressione qualquer tecla para continuar...[/]",
                                "yellow");
                            totalEmpates++;
                            // Quem começou continua a começar
                        }
                        else
                        {
                            // VITÓRIA
                            MostrarResultado("VITÓRIA",
                                $"[bold {vencedor.Cor}]🏆  {vencedor.Nome} venceu!\n\n" +
                                $"     [{vencedor.Cor}]{vencedor.Simbolo}[/][/]\n\n" +
                                "[grey]Pressione qualquer tecla para continuar...[/]",
                                corDestaque: vencedor.Cor);
                            
                            // Atualiza contador de vitórias
                            if (vencedor.Simbolo == jogador1.Simbolo) 
                                jogador1.Vitorias++;
                            else 
                                jogador2.Vitorias++;
                            
                            // Regra: O perdedor começa o próximo jogo
                            bool venceu1     = vencedor.Simbolo == jogador1.Simbolo;
                            quemComeca   = venceu1 ? jogador2 : jogador1;
                            outroJogador = venceu1 ? jogador1 : jogador2;
                        }
                        
                        Console.Clear();
                        break;
                    
                    // ═══════════════════════════════════════════════════
                    // OPÇÃO 2: VER PLACAR
                    // ═══════════════════════════════════════════════════
                    case '2':
                        MostrarPlacar();
                        Console.Clear();
                        break;
                    
                    // ═══════════════════════════════════════════════════
                    // OPÇÃO 3: BATALHAS (melhor de N)
                    // ═══════════════════════════════════════════════════
                    case '3':
                        char opcaoBatalha = ' ';
                        do
                        {
                            opcaoBatalha = SubMenuBatalhas();
                            
                            switch (opcaoBatalha)
                            {
                                case '1': // Melhor de 3
                                    SerieDeBatalhas(2);
                                    break;
                                
                                case '2': // Melhor de 5
                                    SerieDeBatalhas(3);
                                    break;
                                
                                case '3': // Personalizar
                                    Console.Clear();
                                    MostrarPainel("PERSONALIZAR",
                                        "[white]Quantas vitórias para ganhar a série?[/]\n" +
                                        "[grey]Introduza um número ≥ 1 e pressione Enter:[/]");
                                    AnsiConsole.Markup("[cyan]  ›  [/]");
                                    
                                    if (int.TryParse(Console.ReadLine(), out int vit) && vit >= 1)
                                    {
                                        SerieDeBatalhas(vit);
                                    }
                                    else
                                    {
                                        MostrarAviso("[red]Valor inválido — introduza um número inteiro ≥ 1.[/]");
                                        MostrarPainelEntrada("CONTINUAR", "[grey]Pressione qualquer tecla...[/]");
                                        Console.ReadKey(intercept: true);
                                    }
                                    break;
                                
                                case '4': // Voltar
                                    Console.Clear();
                                    break;
                                
                                default:
                                    MostrarAviso("[red]Opção inválida![/]");
                                    MostrarPainelEntrada("CONTINUAR", "[grey]Pressione qualquer tecla...[/]");
                                    Console.ReadKey(intercept: true);
                                    break;
                            }
                        } while (opcaoBatalha != '4');
                        break;
                    
                    // ═══════════════════════════════════════════════════
                    // OPÇÃO 4: RECONFIGURAR JOGADORES
                    // ═══════════════════════════════════════════════════
                    case '4':
                        ConfigurarJogadores();
                        // Reseta quem começa
                        quemComeca   = jogador1;
                        outroJogador = jogador2;
                        break;
                    
                    // ═══════════════════════════════════════════════════
                    // OPÇÃO 5: SAIR
                    // ═══════════════════════════════════════════════════
                    case '5':
                        Console.Clear();
                        MostrarResultado("ATÉ À PRÓXIMA",
                            $"[grey]Sessão terminada.[/]\n\n" +
                            $"[bold {jogador1.Cor}]{jogador1.Nome}[/]: [white]{jogador1.Vitorias}[/] vitória(s)\n" +
                            $"[bold {jogador2.Cor}]{jogador2.Nome}[/]: [white]{jogador2.Vitorias}[/] vitória(s)\n\n" +
                            "[grey]Pressione qualquer tecla para fechar.[/]\n\n[slowblink]Trabalho realizado no âmbito escolar por:" +
                            " Daniel Matseiko n.3 e Ranya Beatriz n.17 da turma do 10H" +
                            "da Escola Secundária Adolfo Portela\n\nObrigada por utilizar...até a próxima! ^^[/]",
                            corDestaque: "yellow");
                        break;
                    
                    // ═══════════════════════════════════════════════════
                    // OPÇÃO INVÁLIDA
                    // ═══════════════════════════════════════════════════
                    default:
                        MostrarAviso("[red]Opção inválida![/]");
                        MostrarPainelEntrada("CONTINUAR", "[grey]Pressione qualquer tecla...[/]");
                        Console.ReadKey(intercept: true);
                        Console.Clear();
                        break;
                }
                
            } while (opcao != '5');
        }
    }
}
