// O pretinho em 3D: um esqueleto de poucas peças, desenhado na hora. É o mesmo de opcoes\gato3d.js: se um mudar, mude o outro.
// Eixos do gato: f para a frente, s para o lado, u para cima, com o chão em u = 0. Uns 88 de altura sentado.
// Mundo: X para a direita da tela, Y para quem olha, Z para cima. A câmera olha um pouco de cima.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

// O que ele veste. Vazio é nada; a cor vale para o conjunto.
public class Veste
{
    public string Pescoco = "", Cabeca = "", Corpo = "", Cor = "vermelho", Gato = "preto";
    // cheia, sombra e detalhe
    public static readonly Dictionary<string, Color[]> Cores = new Dictionary<string, Color[]> {
        { "vermelho", Tons(0xe0433e, 0xa92a2d, 0xffd9a0) }, { "rosa", Tons(0xf583b0, 0xc9558a, 0xffffff) }, { "azul", Tons(0x3f7fe0, 0x2857a8, 0xffe08a) },
        { "amarelo", Tons(0xf6b73c, 0xc48519, 0xfff6dc) }, { "verde", Tons(0x3fae7c, 0x28805a, 0xffffff) }, { "roxo", Tons(0x9268dd, 0x6844ad, 0xffd6f2) } };
    static Color[] Tons(params int[] c) { return Array.ConvertAll(c, x => Color.FromArgb(255, Color.FromArgb(x))); }
}

// Um gatinho da turma. Marca: listra ou mancha. Pe: a meia; PeLonge: a meia das patas do outro lado. Traco: a borda de fora. Risca: o fio que marca a cabeça dentro do corpo.
// A borda é branca, e escura só nos dois gatos claros. Cor vazia: não tem.
public class Pelo
{
    public Color Cor, Marca, Olho, Pe, PeLonge, Rabo, Mascara, Traco = Color.White, Risca, Fecha = Color.FromArgb(58, 35, 32), Risco = Color.FromArgb(28, 26, 32), Xis = Color.FromArgb(166, 63, 75);
    public bool Listras, Manchas, Tedio, Vesgo;
    static Color C(int x) { return Color.FromArgb(255, Color.FromArgb(x)); }
    public static readonly Dictionary<string, Pelo> Turma = new Dictionary<string, Pelo> {
        { "preto", new Pelo { Cor = C(0x111113), Olho = C(0xffd94a), Fecha = C(0xffd94a), Risco = C(0x55555d), Risca = C(0xffffff), Xis = C(0x8a8a94) } },
        { "branco", new Pelo { Cor = C(0xfff7ef), Marca = C(0xf6a02d), Olho = C(0xf2b01e), Traco = C(0x4a3a3a), Risca = C(0xd3bdad), Manchas = true } },
        { "cinza", new Pelo { Cor = C(0xa599a3), Marca = C(0x6c606a), Olho = C(0xffd94a), Risca = C(0xd2c9d0), Listras = true, Tedio = true } },
        { "laranja", new Pelo { Cor = C(0xfa9f2a), Marca = C(0xd3660f), Olho = C(0xffd94a), Risca = C(0xffd199), Listras = true } },
        { "siames", new Pelo { Cor = C(0xfdeac8), Olho = C(0x5fb9ea), Pe = C(0x864d42), PeLonge = C(0x6b3a31), Rabo = C(0x864d42), Mascara = C(0x864d42), Traco = C(0x4a3a3a), Risca = C(0xc9a680), Vesgo = true } } };
}

public enum Acao { Sentado, Andando, Correndo, Patada, Bocejo, Dormindo, Acordando, Tocaia, Bote, Tonto, Caixa, Arrasto, Coelho, Ronda, Mesa, Trama, Rodopio, Espia, Massa }

// O comportamento, sem janela: recebe o mouse e diz onde o gato está, para onde olha e em que pose.
public class Cerebro
{
    // Uma pose é uma lista de números. Misturar poses é misturar os números: por isso um movimento se liga no outro.
    // quadril f,u · peito f,u · cabeça a partir do peito f,u · quatro patas f,s,u · rabo: subida, curva, lado · abaixar a cabeça
    const int N = 23;
    static readonly double[]
        DePe = { -19,25, 13,26, 14,20, 15,7,0, 15,-7,0, -20,7,0, -20,-7,0, .9,.16,0, 0,0 },
        Senta = { -11,15, 3,32, 6,20, 10,6,0, 10,-6,0, 3,13,0, 3,-13,0, -.1,.24,.13, 0,0 },
        Deita = { -15,13, 10,12, 12,10, 25,8,0, 24,-8,0, -4,14,0, -6,-13,0, -.1,0,.33, .35,0 },
        Estica = { -17,29, 13,14, 13,11, 38,7,0, 38,-7,0, -20,8,0, -20,-8,0, 1.1,.14,0, -.25,0 },
        Agacha = { -17,25, 14,14, 14,12, 27,8,0, 23,-8,0, -13,10,0, -13,-10,0, .35,.08,0, -.15,0 },
        Voa = { -19,25, 15,29, 15,17, 37,7,24, 37,-7,27, -37,7,9, -37,-7,13, .3,.05,0, 0,0 },
        EmPe = { -6,28, 3,53, 7,18, 17,8,42, 17,-8,42, -3,9,0, -3,-9,0, -.95,.12,.05, .1,0 },
        Fazendo = { -13,14, 2,28, 7,19, 12,8,0, 12,-8,0, -1,13,0, -1,-13,0, 1.25,.09,0, 0,0 },
        Empurra = { -15,33, 12,17, 12,17, 43,6,1, 42,-6,0, -20,8,0, -20,-8,0, 1.2,.08,0, 0,0 },
        // A coelhadinha: deitado, com a barriga para cima. Ele abraça o mouse com as patas da frente e alterna chutinhos e arranhões.
        Deitadinho = { -19,14, 5,14, 22,4, 9,6,-23, 9,-6,-23, -11,7,-12, -11,-7,-12, 0,.02,.1, 0,0 },
        // O pãozinho: sentado baixo, ele aperta o chão com uma pata de cada vez. Espiar: em pé atrás da beira, com as patas em cima dela.
        Paozinho = { -15,15, 6,23, 9,16, 21,7,0, 21,-7,0, -3,13,0, -3,-13,0, -.1,.24,.13, .16,0 },
        Espiando = { -6,28, 3,51, 5,19, 14,23,57, 14,-23,57, -3,9,0, -3,-9,0, -.4,.1,.05, 0,0 },
        Puxa = { -19,14, 6,22, 4,21, 43,5,1, 42,-5,0, 2,11,0, 2,-11,0, .05,.13,0, -.15,0 };

    public double X, Y, Vel;           // a posição dos pés, em pixels da tela
    public Acao Acao = Acao.Sentado;
    public double T;                   // tempo na ação atual
    public bool Esquerda { get { return Math.Cos(Giro) < 0; } }
    // O que o desenho usa
    public double Giro = .95, CabecaGiro, CabecaSobe, Olho = 1, Pupila = .4, Boca, Pata, Tempo, Vesgo, Amor, Zonzo, Pulo, Escala = 1;
    public bool Calmo;                 // não ataca: para os testes que precisam de um passeio sempre igual
    public RectangleF Area;            // se não é vazia, ele não sai deste pedaço da tela
    public readonly double[] P = (double[])Senta.Clone();
    public Veste Veste = new Veste();
    public double Fase { get { return fase; } }
    public double Deitado { get { return pesos[4]; } }
    public double Peso(int i) { return Math.Min(1, pesos[i]); }
    // O mouse: a rapidez e o afago, para o carinho; quanto ele girou, para a tontura; e o ataque, uma vez por parada.
    double antX = double.NaN, antY, pontoX, pontoY, rumo = double.NaN, giros, rapidez, afago, espera = 4, deX, deY, ateX, ateY; bool amado, atacou;
    // Os tapas: quantos faltam, com que pata, se em pé, a altura e a duração de um. O laser: quanto falta da corrida e do descanso depois dela.
    public double MiraX = 46, MiraY = -38; public bool Mirando; int tapas, cliques; double dur = .46, clique = 9, laser, cansa; bool empe;
    public int Mao = 1; public double Alto = 1; public double EmPeso { get { return pesos[8]; } }
    public double Laser { get { return laser; } set { laser = value; } }
    // A caixinha: a etapa (0 vai, 1 cava, 2 faz, 3 cobre, 4 volta, 5 some), o tamanho dela, o lugar, o lado, o que ele fez, quanto está coberto e quanto falta para a próxima.
    public int Etapa, CaixaLado = 1; public double Caixa, CaixaX, Feito, Coberto, Boco; public bool Coco, Vai;
    // O arrasto: se ele está levando algo, se está puxando, onde o botão desceu, o rumo e a rapidez da seta, e quanto falta para trocar de lado.
    public bool Leva, Puxando; double descX, descY, ap, gp, mvx, mvy, dmx, dmy, amx = double.NaN, amy, troca; public double Troca { get { return troca; } set { troca = value; } }
    public RectangleF Tela;            // a tela onde ele está; vazia é sem limite. A caixinha tem de caber nela
    double origem, caixaMx, caixaMy, vontade;
    double vx, vy; bool freia;         // a velocidade tem direção: para inverter, ele freia, vira e arranca
    double giroV, fioX = double.NaN, fioY;   // a velocidade do giro; o ponto que ele segue
    bool noNariz; public double Nariz, Solta = 6;   // o mouse no nariz; de vez em quando, um deles põe a língua para fora, e outro abre a boca
    public double Avisar, Aviso;       // o balãozinho de versão nova: quantos segundos faltam e o quanto ele aparece
    public double LadoRabo = 1; double ladoAlvo = 1; public bool RaboNaFrente;   // o lado do rabo, de -1 a 1; de costas, ele fica na frente do corpo
    int sentido;                       // para que lado ele está dando a meia-volta; 0 é nenhuma
    double parado, fase, impulso, pisca = 3, envesga = 3, lado = 1;
    readonly double[] pesos = { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, alvo = new double[15];      // sentado, de pé, andando, correndo, deitado, esticado, agachado, voando, em pé nas duas patas, na caixinha, empurrando, puxando, na coelhadinha, no pãozinho, espiando
    readonly double[][] poses = { Senta, DePe, new double[N], new double[N], Deita, Estica, Agacha, Voa, EmPe, Fazendo, new double[N], new double[N], new double[N], new double[N], Espiando };
    readonly Random sorte = new Random(Guid.NewGuid().GetHashCode());     // sem isso, os criados no mesmo instante sorteiam igual
    public double Sentar { get { return Math.Min(1, pesos[0] + pesos[4] + pesos[9] + pesos[13]); } }

    public Cerebro(double x, double y) { X = x; Y = y; }
    static double Lim(double v, double a, double b) { return v < a ? a : v > b ? b : v; }
    public static double Suave(double x) { x = Lim(x, 0, 1); return x * x * (3 - 2 * x); }
    public static double Volta(double a) { return Math.Atan2(Math.Sin(a), Math.Cos(a)); }
    static double Perto(double dt, double k) { return 1 - Math.Exp(-dt * k); }
    void Mudar(Acao a) { if (a == Acao) return; Acao = a; T = 0; }

    double brinca, folga, quieto;      // há quanto tempo o mouse mexe perto das patas; o descanso até a próxima coelhadinha; há quanto tempo ele parou
    public double Rola;                // quanto ele está virado de barriga para cima
    // O rabo tem vida própria: subida, curva e ponta. A ponta é o quanto as últimas juntas se enrolam.
    // Na ordem: argolinha (duas chances), guarda-chuvinha (duas), esticado, virado para trás e baixo.
    static readonly double[][] Rabos = { new[] { 1.42, .02, .44 }, new[] { 1.42, .02, .44 }, new[] { 1.7, -.07, -.62 }, new[] { 1.7, -.07, -.62 }, new[] { 1.5, .01, 0 }, new[] { 1.75, -.02, -.4 }, new[] { .35, .03, .3 } };
    public double Ponta, Balanco; public int Jeito = -1; double rabS, rabC, rabP, rabT; bool andava;     // Jeito: -1 nenhum; 0 a 6 na lista; 7 só a pontinha
    // Ao começar a andar, às vezes ele escolhe um jeito, e larga depois de uns segundos. Parado, só a pontinha dá uma levantada de vez em quando.
    void VidaDoRabo(double dt, bool anda, double wa, double ws)
    {
        rabT -= dt; if (andava != anda) { andava = anda; rabT = 0; }
        if (rabT <= 0)
        {
            bool tinha = Jeito >= 0; Jeito = -1; rabT = 2 + sorte.NextDouble() * 3;
            if (anda) { if (!tinha && sorte.NextDouble() < .5) { Jeito = sorte.Next(7); rabT = 2.5 + sorte.NextDouble() * 2.5; } }
            else if (!tinha && sorte.NextDouble() < .6) { Jeito = 7; rabT = .5 + sorte.NextDouble() * .9; }
        }
        var j = Jeito >= 0 && Jeito < 7 ? Rabos[Jeito] : null; double k = Perto(dt, 3.2);
        rabS += ((j == null ? 0 : j[0] - .9) - rabS) * k; rabC += ((j == null ? 0 : j[1] - .16) - rabC) * k; rabP += ((j == null ? Jeito == 7 ? .24 : 0 : j[2]) - rabP) * k;
        P[18] += rabS * wa; P[19] += rabC * wa; Ponta = rabP * Math.Min(1, wa + ws); Balanco += dt * (1.9 + 1.1 * Math.Sin(Tempo * .43));
    }
    static bool Arranha(double z) { return z > .5 && (z - .5) % 3.4 > 2.2; }     // 2,2 s de chutinhos e 1,2 s de arranhões
    public bool Arranhando { get { return Acao == Acao.Coelho && Arranha(T) && Rola > .8; } }
    static void Coelhada(double[] p, double z)
    {
        // Cada parte começa e acaba aos poucos: assim, a pata não pula na troca.
        Array.Copy(Deitadinho, p, N); bool a = Arranha(z); double y = (z - .5) % 3.4, m = Suave((a ? y - 2.2 : y) / .12) * Suave(((a ? 3.4 : 2.2) - y) / .12);
        for (int l = 0; l < 2; l++)
            if (a) { double w = m * Math.Sin(z * 20 + l * Math.PI); p[6 + l * 3] += 5 * w; p[8 + l * 3] += 6 * w; }
            else if (z > .5) { double w = m * (.5 - .5 * Math.Cos((z - .5) * 24 + l * .7)); p[12 + l * 3] += 15 * w; p[14 + l * 3] -= 14 * w; }
    }

    // As voltinhas: agachado, ele dá uma volta e meia ou duas em torno do mouse, olhando para ele. Acaba de lado, pronto para o ataque.
    // A mesa: com o mouse parado há um tempo, ele sobe numa mesinha, olha para o usuário com cara de inocente e empurra a seta até ela cair.
    // Move diz que a seta tem de ir para PedeX, PedeY. Quem chama move a seta. Se a seta aparece em outro lugar, foi a mão do usuário: ele para na hora.
    const double Raio = 64, Toque = .62;     // o raio da volta; a duração de cada empurrãozinho
    public static double Rondas = .5; public double MesaT, MesaX, MesaY, PedeX, PedeY; public bool Move, PodeDerrubar;
    public double Malicia; double passada, baixo, imovel, usoX, usoY, descanso, rondaX, rondaY, rondaA, rondaR, rondaS, rondaFim, voltaX, voltaY, queda, quedaX, contente; bool quer, estreia = true, mexeu = true, tentou;     // mexeu: a mão do usuário mexeu o mouse depois da última queda; sem isso, ele não repete
    RectangleF Lugar { get { return Area.IsEmpty ? Tela.IsEmpty ? new RectangleF(-1e6f, -1e6f, 2e6f, 2e6f) : Tela : Area; } }
    bool CabeAqui(Acao a, double mx, double my, double e)
    {
        var q = Lugar; double l = Math.Abs(mx - X);
        if (a == Acao.Ronda) return mx - 100 * e > q.Left && mx + 100 * e < q.Right && my - 105 * e > q.Top && my + 45 * e < q.Bottom;
        if (a == Acao.Espia) return q.Bottom < 1e5 && q.Bottom - Y < 900 * e && Y < q.Bottom;
        return l > 14 * e && l < 75 * e && Y - my > -4 * e && Y - my < 80 * e && mx - 90 * e > q.Left && mx + 90 * e < q.Right && my - 100 * e > q.Top && my + 70 * e < q.Bottom;
    }
    public void Comecar(Acao a, double mx, double my, double e)
    {
        Acao = a; T = 0; lado = mx >= X ? 1 : -1; caixaMx = mx; caixaMy = my; freia = false; laser = 0;
        if (a == Acao.Ronda)
        {
            if (double.IsNaN(fioX)) { fioX = mx; fioY = my; }
            rondaX = fioX; rondaY = fioY + 12 * e; double x = (X - rondaX) / (Raio * e), y = (Y - rondaY) / (Raio * CS * e);
            rondaA = Math.Atan2(y, x); rondaR = Math.Sqrt(x * x + y * y); rondaS = sorte.Next(2) == 0 ? 1 : -1; rondaFim = Math.Round((rondaA + rondaS * 2 * Math.PI * (1.4 + sorte.NextDouble() * .7)) / Math.PI) * Math.PI;
        }
        else if (a == Acao.Rodopio) { viraRabo = sorte.Next(2) == 0 ? 1 : -1; atacou = true; }
        else if (a == Acao.Espia) { Beira = Lugar.Bottom; Etapa = 0; Vel = 0; sumico = 150; }
        else if (a == Acao.Trama) { double x = mx - lado * 32 * e - X, y = my + 32 * e - Y; quer = false; passada = Math.Max(14 * e, Math.Sqrt(x * x + y * y) / 1.4); }
        else
        {
            Etapa = 0; MesaT = 0; Move = false; PedeX = mx; PedeY = my; MesaX = mx - lado * 28 * e; MesaY = my + 22 * e; voltaX = deX = X; deY = Y; voltaY = Math.Max(Y, my + 38 * e); ateX = mx - lado * 38 * e; ateY = MesaY;
            queda = Math.Min(130 * e, Lugar.Bottom - my - 8); quer = estreia = false; descanso = 90; mexeu = false;
        }
    }
    void Rondar(double dt, double mx, double my, double e)
    {
        if ((mx - caixaMx) * (mx - caixaMx) + (my - caixaMy) * (my - caixaMy) > 4900 * e * e) { Mudar(Acao.Sentado); parado = 0; atacou = false; return; }
        double k = Perto(dt, 6), z = Math.Max(dt, .001), x = X, y = Y, w = 1.8 * Suave(T / .4); rondaX += (fioX - rondaX) * k; rondaY += (fioY + 12 * e - rondaY) * k;
        rondaR += (1 - rondaR) * Perto(dt, 2.5); rondaA += rondaS * w * dt; X = rondaX + Math.Cos(rondaA) * Raio * rondaR * e; Y = rondaY + Math.Sin(rondaA) * Raio * CS * rondaR * e;
        vx = (X - x) / z; vy = (Y - y) / z; Vel = w * Raio * rondaR * e;
        if ((rondaFim - rondaA) * rondaS <= 0) { Mudar(Acao.Tocaia); Vel = vx = vy = 0; lado = mx >= X ? 1 : -1; }
    }
    // Antes da mesa, ele trama: a cara fica quieta, e só os olhos contam o plano. Olha a seta, olha para o usuário, olha a seta de novo, levanta e chega de mansinho.
    void Tramar(double dt, double mx, double my, double e, bool mao)
    {
        double hx = mx - caixaMx, hy = my - caixaMy; Vel = vx = vy = 0;
        if (mao || !PodeDerrubar || hx * hx + hy * hy > 900 * e * e) { Mudar(Acao.Sentado); parado = 0; return; }
        if (T < 2.7) return;
        double x = caixaMx - lado * 32 * e - X, y = caixaMy + 32 * e - Y, d = Math.Sqrt(x * x + y * y), p = Math.Min(1, passada * dt / (d + .001));
        if (d > .5 * e) { X += x * p; Y += y * p; Vel = 32 * e; }
        if (T > 4.6) { if (CabeAqui(Acao.Mesa, mx, my, e)) Comecar(Acao.Mesa, mx, my, e); else { Mudar(Acao.Sentado); parado = 0; } }
    }
    // Atrás do rabo: ele corre em círculos apertados e acaba tonto.
    public static bool Manhas = true;      // desligado, ele não corre atrás do rabo, não espia nem amassa pãozinho sozinho: para os testes
    public double Beira = double.NaN; double gira, sumico, viraRabo; bool rodar;
    void Rodopiar(double dt, double mx, double my, double e)
    {
        double hx = mx - caixaMx, hy = my - caixaMy; if (hx * hx + hy * hy > 8100 * e * e) { Mudar(Acao.Sentado); parado = Vel = vx = vy = 0; return; }
        Vel = 120 * e; vx = Math.Cos(Giro) * Vel; vy = Math.Sin(Giro) * Vel * CS; X += vx * dt; Y += vy * dt; if (T > 2.3) { Mudar(Acao.Tonto); Vel = vx = vy = 0; }
    }
    // Espiar: ele desce até sumir na beira de baixo da tela, põe a cabeça e as patas para fora, olha para os lados, some, aparece de novo e volta.
    static readonly double[] Tempos = { 0, .9, 3, .9, 1.4 };
    void Espiar(double dt, double mx, double my, double e)
    {
        double hx = mx - caixaMx, hy = my - caixaMy, fundo = Beira + 96 * e; bool foge = hx * hx + hy * hy > 6400 * e * e; vx = vy = 0;
        if (Etapa == 0)
        {
            if (foge && Y < Beira - 10 * e) { Mudar(Acao.Sentado); parado = Vel = 0; return; }
            Vel = Math.Min(480 * e, Vel + 1000 * e * dt); Y += Vel * dt; if (Y >= fundo) { Y = fundo; Vel = 0; Passar(1); }
        }
        else if (Etapa == 5) { Vel = 380 * e; Y -= Vel * dt; if (Y <= Beira - 24 * e) { Mudar(Acao.Sentado); parado = Vel = 0; atacou = true; } }
        else
        {
            double u = Etapa == 2 ? 47 * Suave(T / .55) : Etapa == 3 ? 47 * (1 - Suave(T / .22)) : Etapa == 4 ? 55 * Suave(T / .2) : 0;
            Vel = 0; Y = fundo - u * e; if (foge) Passar(5); else if (T > Tempos[Etapa]) Passar(Etapa + 1);
        }
    }
    static void Amassar(double[] p, double z)
    {
        Array.Copy(Paozinho, p, N); p[3] += .9 * Math.Sin(z * 14);
        for (int l = 0; l < 2; l++) { double w = Suave(.5 + .7 * Math.Sin(z * 7 + l * Math.PI)); p[6 + l * 3] -= 3 * w; p[8 + l * 3] = 8 * w; }
    }
    void Pular(double ax, double ay, double bx, double by, double u) { X = ax + (bx - ax) * u; Y = ay + (by - ay) * u; }
    void Por(double x, double y) { var q = Lugar; Move = true; PedeX = Math.Round(Lim(x, q.Left + 4, q.Right - 4)); PedeY = Math.Round(y); }
    void Derrubar(double dt, double mx, double my, double e, bool mao)
    {
        double hx = mx - PedeX, hy = my - PedeY;
        if (Etapa < 4 && (mao || !PodeDerrubar || hx * hx + hy * hy > 6.25)) { contente = 0; deX = X; deY = Y; Move = false; Passar(4); }
        MesaT = Lim(MesaT + (Etapa == 4 && T > contente ? -dt : dt) / .25, 0, 1); Vel = vx = vy = 0;
        if (Etapa == 0) { Pular(deX, deY, ateX, ateY, Suave(T / .42)); if (T > .6) Passar(1); }
        else if (Etapa == 1) { if (T > 1.2) Passar(2); }
        else if (Etapa == 2)
        {
            // Dois toques levam a seta até a beira. O terceiro derruba.
            double n = Math.Floor(T / Toque), u = T - n * Toque; Por(caixaMx + lado * 5 * e * (n + Suave((u - .12) / .16)), caixaMy);
            if (n >= 2 && u > .28) { quedaX = PedeX; Passar(3); }
        }
        else if (Etapa == 3)
        {
            double g = 1600 * e, q = T - Math.Sqrt(2 * queda / g);
            if (q < .34) Por(quedaX + lado * 60 * e * T, caixaMy + (q < 0 ? .5 * g * T * T : queda - 16 * e * Math.Sin(Math.PI * Math.Min(1, q / .28)))); else Move = false;
            if (T > 1.15) { contente = .9; deX = X; deY = Y; Passar(4); }
        }
        else { double u = (T - contente) / .38; if (u > 0) Pular(deX, deY, voltaX, voltaY, Suave(u)); if (u > 1.05 && MesaT <= 0) { Mudar(Acao.Sentado); parado = 0; atacou = true; espera = 99; } }
    }

    // O andar do gato: trás esquerda, frente esquerda, trás direita, frente direita. A pata de trás pisa bem onde a da frente do mesmo lado pisou:
    // para isso, o corpo avança 40 por volta (S / D), e a distância entre as patas é 3/4 disso. As patas andam quase numa linha só.
    // Depressa, ele trota: as patas cruzadas vão juntas. O galope não aparece: parecia um cavalo.
    static readonly double[] FaseAnda = { .75, .25, 0, .5 }, FaseCorre = { .5, 0, 0, .5 };
    static void Passada(double[] p, double f, bool corre)
    {
        double S = corre ? 34 : 26, D = corre ? .42 : .65, alto = corre ? 6.5 : 4.5, a = 2 * Math.PI * f;
        Array.Copy(DePe, p, N);
        for (int i = 0; i < 4; i++)
        {
            // No chão, a pata vai para trás; no ar, ela volta para a frente.
            double q = (f + (corre ? FaseCorre : FaseAnda)[i]) % 1; int k = 6 + i * 3; p[k] = i < 2 ? 14 : -16; p[k + 1] = i % 2 == 1 ? -5.3 : 5.3;
            if (q < D) p[k] += S / 2 - S * q / D;
            else { double w = (q - D) / (1 - D); p[k] += -S / 2 + S * Suave(w); p[k + 2] = alto * Math.Sin(Math.PI * w); }
        }
        if (corre) { p[1] += 1.1 * Math.Sin(2 * a); p[3] += 1.1 * Math.Sin(2 * a); p[5] -= 2; p[18] = .5; p[19] = .07; p[20] = .06 * Math.Sin(a); }
        else
        {
            // Quadril e peito ficam mais altos quando o corpo passa por cima da pata que está no chão. A cabeça quase não sobe junto.
            double h = Math.Cos(2 * a - .94); p[1] += Math.Cos(2 * a - 4.08); p[3] += h; p[5] -= .7 * h; p[20] = -.09 * Math.Sin(a - .6);
        }
    }
    // De lado, a cabeça vira um pouco para quem olha: assim, os dois olhos aparecem. Só de costas ela mostra a nuca.
    public static double Mostra(double a)
    {
        a = Volta(a - Math.PI / 2); double b = Math.Abs(a); return Math.PI / 2 + Math.Sign(a) * (b < .5 ? b : b < 1.8 ? .5 + (b - .5) * .2 : b < 2.7 ? .76 + (b - 1.8) * 2.155 : b);
    }

    // Empurrar e puxar: o corpo fica na pose, e as patas de trás dão os passos de andar.
    void Esforco(double[] p, double[] b, double m) { for (int i = 0; i < N; i++) p[i] = b[i] + (i >= 12 && i < 18 || i == 1 || i == 3 ? (poses[2][i] - DePe[i]) * m : 0); }

    // O usuário segura o botão e arrasta algo: ele sobe na beira da coisa, com as patas em cima, e o corpo aponta para o rumo.
    // Se o rumo inverte, ele não dá a volta: passa a puxar, de ré. De tempos em tempos, ele troca de lado por conta própria.
    // ap: para onde o corpo tem de apontar; gp: o ângulo em que ele está agarrado, que segue o ap girando em volta das patas.
    const double Braco = 42; static readonly double CS = Math.Sin(.38), CC = Math.Cos(.38);
    bool CabeAoLado(double mx, double g, double e) { double x = mx - Braco * Math.Cos(g) * e; var a = Area.IsEmpty ? Tela : Area; return a.IsEmpty || x > a.Left + 40 * e && x < a.Right - 40 * e; }
    double EsperaTroca() { return Calmo ? 1e9 : 2.5 + sorte.NextDouble() * 2; }
    void Arrastar(double dt, double mx, double my, bool segura, double e)
    {
        if (double.IsNaN(amx)) { amx = descX = mx; amy = descY = my; }
        dmx = mx - amx; dmy = my - amy; amx = mx; amy = my;
        if (!segura) { Leva = false; descX = mx; descY = my; mvx = mvy = 0; return; }
        double k = Perto(dt, 10), z = Math.Max(dt, .001); mvx += (dmx / z - mvx) * k; mvy += (dmy / z - mvy) * k;
        double ax = mx - descX, ay = my - descY;
        if (!Leva && ax * ax + ay * ay > 256 * e * e && (Acao == Acao.Sentado || Acao == Acao.Andando || Acao == Acao.Correndo || Acao == Acao.Patada || Acao == Acao.Bocejo || Acao == Acao.Tocaia || Acao == Acao.Ronda || Acao == Acao.Trama))
        {
            Leva = true; Puxando = false; ap = gp = Math.Atan2(ay, ax); laser = cansa = 0; freia = Vai = false; troca = EsperaTroca();
        }
        if (!Leva) return;
        if (mvx * mvx + mvy * mvy > 2500 * e * e)
        {
            double rumoM = Math.Atan2(mvy, mvx); if (Math.Abs(Volta(rumoM + (Puxando ? Math.PI : 0) - ap)) > 2.1) Puxando = !Puxando;
            ap = Volta(rumoM + (Puxando ? Math.PI : 0)); if (Acao == Acao.Arrasto && mvx * mvx + mvy * mvy < 202500 * e * e) troca -= dt;
        }
        if (CabeAoLado(mx, ap + Math.PI, e) && (troca < 0 || !CabeAoLado(mx, ap, e))) { Puxando = !Puxando; ap = Volta(ap + Math.PI); troca = EsperaTroca(); if (Acao == Acao.Arrasto) Mudar(Acao.Andando); }
        gp = Acao == Acao.Arrasto ? Volta(gp + Lim(Volta(ap - gp), -7 * dt, 7 * dt)) : ap;
        if (Math.Abs(Math.Cos(gp)) > .15) lado = Math.Sign(Math.Cos(gp));
    }

    void Prender(ref double x, ref double y, double e)
    {
        if (Area.IsEmpty) return;
        x = Math.Max(Area.Left + 55 * e, Math.Min(Area.Right - 55 * e, x)); y = Math.Max(Area.Top + 100 * e, Math.Min(Area.Bottom - 16 * e, y));
    }
    // Ao aparecer, ele já nasce dentro da área, e não vem correndo por cima de outra janela.
    public void Entrar(double e) { Prender(ref X, ref Y, e); }

    double Longe(double mx, double my) { return Math.Sqrt((mx - X) * (mx - X) + (my - Y) * (my - Y)); }
    void Mouse(double dt, double mx, double my, double e)
    {
        if (double.IsNaN(antX)) { antX = pontoX = mx; antY = pontoY = my; }
        rapidez += (Math.Sqrt((mx - antX) * (mx - antX) + (my - antY) * (my - antY)) / e / Math.Max(dt, .001) - rapidez) * Perto(dt, 10); antX = mx; antY = my;
        double px = mx - pontoX, py = my - pontoY;
        if (px * px + py * py > 144 * e * e)
        {
            // Ida e volta em linha reta não conta como giro.
            double an = Math.Atan2(py, px), di = double.IsNaN(rumo) ? 0 : Volta(an - rumo); giros = Math.Abs(di) < 2.2 ? giros + di : giros * .5; rumo = an; pontoX = mx; pontoY = my;
        }
        giros *= Longe(mx, my) < 320 * e ? Math.Exp(-dt * .35) : 0;
        if (Math.Abs(giros) > 14.5 && !Leva && Acao != Acao.Tonto && Acao != Acao.Dormindo && Acao != Acao.Acordando && Acao != Acao.Bote && Acao != Acao.Caixa && Acao != Acao.Coelho && Acao != Acao.Mesa && Acao != Acao.Espia) { Mudar(Acao.Tonto); giros = laser = cansa = 0; }
        bool afaga = !noNariz && (Acao == Acao.Sentado || Acao == Acao.Bocejo || Acao == Acao.Dormindo) && Math.Abs(mx - X) < 34 * e && my > Y - 95 * e && my < Y - 30 * e && rapidez > 15 && rapidez < 450;
        afago = Lim(afago + (afaga ? dt : -dt * .9), 0, 1.6); amado = afago > (amado ? .15 : .8);
        if (amado) { parado = 0; if (Acao == Acao.Bocejo) Mudar(Acao.Sentado); }
    }

    // Começa uma série de tapas. O primeiro é com a pata do lado da seta. Mira: onde a seta está, contado a partir dos pés.
    void Bater(int n, bool emPe)
    {
        Acao = Acao.Patada; T = emPe ? -.16 : 0; tapas = n; empe = emPe; dur = n > 1 ? .19 : .46; Mao = MiraX > 0 ? 1 : 0; Mirando = true;
    }

    // A caixinha de areia aparece do lado de lá do mouse. Se não cabe na tela, vai para o outro lado; se não cabe em nenhum, fica para depois.
    const double Distancia = 60;
    bool Cabe(double s, double e) { double x = X + s * Distancia * e; var a = Area.IsEmpty ? Tela : Area; return a.IsEmpty || x > a.Left + 56 * e && x < a.Right - 56 * e; }
    void ChamarCaixa(double mx, double my, double e)
    {
        Vai = false; double s = Cabe(-lado, e) ? -lado : lado; if (!Cabe(s, e)) return;
        Acao = Acao.Caixa; T = Caixa = Feito = Coberto = 0; Etapa = 0; CaixaLado = (int)s; CaixaX = X + s * Distancia * e; origem = X; caixaMx = mx; caixaMy = my; Coco = sorte.NextDouble() >= .5; vontade = 300;
    }
    void Passar(int n) { Etapa = n; T = 0; }
    bool Ir(double x, double s, double dt, double e) { vx = s * 85 * e; X += vx * dt; if ((X - x) * s < 0) return false; X = x; vx = 0; return true; }
    void UsarCaixa(double dt, double mx, double my, double e)
    {
        vx = vy = 0; Caixa = Lim(Caixa + (Etapa == 5 ? -dt / .22 : dt / .3), 0, 1);
        // O mouse foi embora: ele larga tudo e vai atrás.
        if (Etapa < 5 && Math.Sqrt((mx - caixaMx) * (mx - caixaMx) + (my - caixaMy) * (my - caixaMy)) > 90 * e && Longe(mx, my) > 260 * e) Passar(5);
        if (Etapa == 0) { if (T > .5 && Ir(CaixaX, CaixaLado, dt, e)) Passar(1); }
        else if (Etapa == 1) { if (T > 1.3) Passar(2); }
        else if (Etapa == 2) { Feito = Lim((T - .6) / 1.9, 0, 1); if (T > 3.3) Passar(3); }
        else if (Etapa == 3) { Coberto = Suave((T - .4) / 1.2); if (T > 1.8) Passar(4); }
        else if (Etapa == 4) { if (Ir(origem, -CaixaLado, dt, e)) Passar(5); }
        else if (Caixa <= 0) { Mudar(Acao.Sentado); parado = 0; espera = 99; }
        Vel = Math.Abs(vx);
    }

    // e é a escala do desenho em pixels; dt em segundos.
    public void Passo(double dt, double mx, double my, bool clicou, double e, bool segura = false)
    {
        Tempo += dt; T += dt; Escala = e; vontade -= dt; descanso -= dt; sumico -= dt; if (Acao != Acao.Espia) Beira = double.NaN; if ((mx != usoX || my != usoY) && !Move) mexeu = true; imovel = mx == usoX && my == usoY ? imovel + dt : 0; usoX = mx; usoY = my;
        // Ele segue um ponto preso à seta por uma cordinha: a tremida da mão não passa para o corpo. A cabeça segue a seta de verdade.
        if (double.IsNaN(fioX)) { fioX = mx; fioY = my; }
        double tx = mx - fioX, ty = my - fioY, corda = Math.Sqrt(tx * tx + ty * ty); if (corda > 4 * e) { fioX += tx * (1 - 4 * e / corda); fioY += ty * (1 - 4 * e / corda); }
        Arrastar(dt, mx, my, segura, e);
        // Ele para ao lado do mouse, com a cabeça na altura da seta, sem cobrir o que está embaixo dela.
        bool mov = Acao == Acao.Andando || Acao == Acao.Correndo;
        // Se o mouse passa por cima dele, ele para primeiro. Só anda de novo se o mouse for para longe.
        // Com o mouse em cima, ele fica sentado e só a cabeça acompanha.
        bool sobre = !mov && Math.Abs(mx - X) < 60 * e && my > Y - 105 * e && my < Y + 25 * e;
        if (!Leva && Math.Abs(mx - X) > (sobre ? 40 : 14) * e) { double l = mx >= X ? 1 : -1; if (l != lado) { lado = l; freia = mov && !(laser > 0); } }
        // No laser, o alvo é a própria seta, na ponta das patas. Levando algo, as patas ficam na seta.
        bool luz = laser > 0 || Leva; double ax = Leva ? mx - Braco * Math.Cos(gp) * e : fioX - lado * (luz ? 34 : 50) * e, ay = Leva ? my - Braco * Math.Sin(gp) * CS * e + 8 * e : fioY + (luz ? 8 : 38) * e; Prender(ref ax, ref ay, e);
        double dx = ax - X, dy = ay - Y, d = Math.Sqrt(dx * dx + dy * dy);
        if (d > 44 * e && cansa <= 0 || !mov) freia = false;
        // O laser acaba sozinho. Aí ele freia, senta e descansa um pouco antes de voltar a seguir.
        if (luz && !Leva && (laser -= dt) <= 0) { laser = 0; cansa = 2; freia = mov; }
        if (Acao == Acao.Sentado) cansa = Math.Max(0, cansa - dt);
        bool caca = laser > 0, longe = cansa <= 0 && (caca ? d > (mov ? 12 : 26) * e : !sobre && d > (mov && !freia ? 2 : 44) * e) || mov && Vel > (caca ? 260 : 60) * e;
        Mouse(dt, mx, my, e);
        // O mouse mexe embaixo dele, perto das patas: ele se joga de barriga para cima e agarra.
        folga -= dt; bool isca = Math.Abs(mx - X) < 36 * e && my > Y - 30 * e && my < Y + 24 * e && rapidez > 50; brinca = Lim(brinca + (isca ? dt : -dt * .7), 0, 1);
        if (brinca > .25 && folga <= 0 && !luz && !Calmo && (Acao == Acao.Sentado || Acao == Acao.Patada)) { Mudar(Acao.Coelho); quieto = brinca = 0; }
        bool ocupado = Acao == Acao.Coelho || Acao == Acao.Ronda || Acao == Acao.Mesa || Acao == Acao.Trama || Acao == Acao.Rodopio || Acao == Acao.Espia || Acao == Acao.Tonto || Acao == Acao.Tocaia || Acao == Acao.Bote || Acao == Acao.Caixa || Leva;
        // Cada clique é um tapinha. Do terceiro clique seguido em diante, ele fica em pé e bate com as duas patas.
        clique += dt; if (clicou) { cliques = clique < .7 ? cliques + 1 : 1; clique = 0; }
        // Com a seta no chão, ele bate embaixo, sentado. Com ela acima da cabeça, ele fica em pé.
        bool baixa = my > Y - 16 * e, alta = my < Y - 66 * e;
        if (clicou && !mov && !ocupado && Acao != Acao.Acordando)
        {
            parado = 0;
            if (Acao == Acao.Dormindo) Mudar(Acao.Acordando);
            else if (Acao == Acao.Patada) { tapas = Math.Min(8, tapas + 1); empe |= cliques > 2 && !baixa; }
            else { bool varios = cliques > 2 || !Calmo && sorte.NextDouble() < .25; Bater(varios ? cliques > 2 ? 2 : 5 : 1, !baixa && (varios || alta)); }
        }
        if (Leva) { parado = 0; atacou = false; if (Acao == Acao.Arrasto ? d <= 70 * e : d <= 14 * e + .05 * Math.Sqrt(mvx * mvx + mvy * mvy)) Mudar(Acao.Arrasto); else Mudar(Vel > (Acao == Acao.Correndo ? 230 : 280) * e ? Acao.Correndo : Acao.Andando); }
        else if (Acao == Acao.Arrasto) { Mudar(Acao.Sentado); parado = 0; }
        else if (Acao == Acao.Coelho)
        {
            // Ele fica embaixo do mouse. Solta se o mouse foge, se fica parado, ou depois de 12 segundos.
            double qx = mx - (Esquerda ? -7 : 7) * e - X, qy = my + 42 * e - Y, qk = Perto(dt, 9), qd = Math.Sqrt(qx * qx + qy * qy), qm = Math.Min(1, 700 * e * dt / (qd * qk + .001)); quieto = rapidez < 25 ? quieto + dt : 0;
            if (qd > 150 * e || T > 12 || T > 4 && quieto > 2.5) { Mudar(Acao.Sentado); parado = brinca = 0; folga = 2.5; } else { X += qx * qk * qm; Y += qy * qk * qm; }
        }
        else if (Acao == Acao.Tonto) { if (T > 2.6) { Mudar(Acao.Sentado); parado = 0; } }
        else if (Acao == Acao.Tocaia)
        {
            // Ele recua um pouco, rebola e pula em cima do mouse. Se o mouse foge para longe, ele desiste e corre atrás.
            if (Longe(mx, my) > 420 * e) Mudar(Acao.Andando);
            else if (T > 1.3) { Mudar(Acao.Bote); atacou = true; lado = mx >= X ? 1 : -1; deX = X; deY = Y; ateX = mx - lado * 36 * e; ateY = my + 8 * e; Prender(ref ateX, ref ateY, e); }
            else if (T < .8) { X -= lado * 34 * e * dt; Prender(ref X, ref Y, e); }
        }
        else if (Acao == Acao.Bote)
        {
            double u = Lim(T / .38, 0, 1); X = deX + (ateX - deX) * u; Y = deY + (ateY - deY) * u;
            if (T > 1) { Mudar(Acao.Sentado); parado = 0; }
        }
        else if (Acao == Acao.Caixa) UsarCaixa(dt, mx, my, e);
        else if (Acao == Acao.Ronda) Rondar(dt, mx, my, e);
        else if (Acao == Acao.Rodopio) Rodopiar(dt, mx, my, e);
        else if (Acao == Acao.Espia) Espiar(dt, mx, my, e);
        else if (Acao == Acao.Trama) Tramar(dt, mx, my, e, clicou || segura);
        else if (Acao == Acao.Mesa) Derrubar(dt, mx, my, e, clicou || segura);
        // Uma vez por soneca, ele pode acordar para derrubar a seta.
        // Dormiu bastante: ele acorda com vontade de ir à caixinha. No máximo uma vez a cada 5 minutos.
        else if (Acao == Acao.Dormindo) { if (longe) Mudar(Acao.Acordando); else if (T > 15 && !tentou && PodeDerrubar && !Calmo && mexeu && descanso <= 0 && imovel > 12) { tentou = true; if (sorte.NextDouble() < .5) { Mudar(Acao.Acordando); quer = true; } } else if (T > 25 && vontade <= 0 && !Calmo) { Mudar(Acao.Acordando); Vai = true; } }
        else if (Acao == Acao.Acordando) { if (T > .95) { Mudar(Acao.Sentado); parado = 0; } }
        else if (Vai && Acao == Acao.Sentado) { if (longe) Vai = false; else ChamarCaixa(mx, my, e); }
        // Duas marcas de velocidade, para não trocar de nome toda hora no limite.
        else if (longe) { if (!mov && !luz && !Calmo && sorte.NextDouble() < .2) laser = 2.5 + sorte.NextDouble() * 2; if (!mov) { atacou = false; tentou = false; quer = PodeDerrubar && !Calmo && mexeu && (estreia || sorte.NextDouble() < .75); double z = sorte.NextDouble(); rodar = Manhas && z < .15; espera = z < .6 ? 3.5 + sorte.NextDouble() * 3 : 99; } Mudar(Vel > (Acao == Acao.Correndo ? 230 : 280) * e ? Acao.Correndo : Acao.Andando); parado = 0; }
        else if (mov && caca) Bater(2, false);     // pegou a luzinha: dois tapas rápidos no chão
        else if (Acao == Acao.Patada)
        {
            if (T > dur && tapas > 1) { tapas--; Mao = 1 - Mao; T = 0; dur = .19; }
            else if (T > dur + (empe ? .3 : .04)) Mudar(Acao.Sentado);
        }
        else if (Acao == Acao.Bocejo) { if (T > 1.7) Mudar(Manhas && !Calmo && sorte.NextDouble() < .7 ? Acao.Massa : Acao.Dormindo); }
        else if (Acao == Acao.Massa) { if (T > 3.6) Mudar(Acao.Dormindo); }     // amassa pãozinho antes de dormir
        else { Mudar(Acao.Sentado); parado += dt; if (parado > espera && !atacou && !Calmo && !luz && !noNariz) { if (rodar) Comecar(Acao.Rodopio, mx, my, e); else if (sorte.NextDouble() < Rondas && CabeAqui(Acao.Ronda, mx, my, e)) Comecar(Acao.Ronda, mx, my, e); else Mudar(Acao.Tocaia); }
            // A mesa espera 12 segundos com o mouse sem mexer nada. Enquanto isso, ele não dorme.
            else if (quer && parado > 2 && imovel > 12 && descanso <= 0) { if (CabeAqui(Acao.Mesa, mx, my, e)) Comecar(Acao.Trama, mx, my, e); else quer = false; }
            else if (parado > (quer ? 45 : 9)) { quer = false; parado = 0; if (Manhas && !Calmo && sumico <= 0 && sorte.NextDouble() < .25 && CabeAqui(Acao.Espia, mx, my, e)) Comecar(Acao.Espia, mx, my, e); else Mudar(Acao.Bocejo); } }
        bool ronda = Acao == Acao.Ronda, mesa = Acao == Acao.Mesa, trama = Acao == Acao.Trama, chega = trama && T > 2.7, rodopio = Acao == Acao.Rodopio, espia = Acao == Acao.Espia, corre = rodopio || espia && (Etapa == 0 || Etapa == 5); if (!mesa) Move = false;
        bool caixa = Acao == Acao.Caixa, cava = caixa && (Etapa == 1 || Etapa == 3), faz = caixa && Etapa == 2, passeia = caixa && (Etapa == 0 || Etapa == 4) && vx != 0;
        mov = Acao == Acao.Andando || Acao == Acao.Correndo || ronda || chega || corre; if (Acao != Acao.Patada) empe = false;

        // Para que lado o corpo aponta. Parado, ele fica de três quartos, virado para o lado do mouse.
        double alvoG = Giro;
        if (caixa) { bool dir = CaixaLado > 0 == Etapa < 3; double a = passeia ? .15 : .5; alvoG = dir ? a : Math.PI - a; }
        else if (Acao == Acao.Tocaia || Acao == Acao.Bote) alvoG = (lado > 0 ? .3 : Math.PI - .3) + (Acao == Acao.Tocaia && T > .5 ? .5 * Math.Sin(T * 22) : 0);
        else if (Acao == Acao.Arrasto) alvoG = gp;
        else if (ronda) alvoG = rondaA + rondaS * Math.PI / 2;
        else if (rodopio) alvoG = Giro + viraRabo * 1.5;
        else if (espia) alvoG = Etapa == 5 ? -Math.PI / 2 : Math.PI / 2;
        else if (chega) alvoG = lado > 0 ? .5 : Math.PI - .5;
        else if (mesa) alvoG = lado > 0 ? .4 : Math.PI - .4;
        else if (Acao == Acao.Coelho) alvoG = Esquerda ? Math.PI - .3 : .3;
        else if (Acao == Acao.Tonto) alvoG = Math.PI / 2 + .5 * Math.Sin(T * 5);
        else if (!mov) alvoG = lado > 0 ? .95 : Math.PI - .95; else if (d > 8 * e && !freia) alvoG = Math.Atan2(dy, dx);
        double vira = Volta(alvoG - Giro);
        // Meia-volta: pela frente, mostrando o rosto. O lado escolhido vale até o fim: escolher de novo a cada quadro fazia ele tremer com o mouse logo acima.
        if (Math.Abs(vira) < (sentido != 0 ? 2.1 : 2.4)) sentido = 0;
        else { int s = Math.Sign(vira); if (sentido == 0) sentido = Math.Sin(Giro + vira / 2) < 0 ? -s : s; if (s != sentido) vira += sentido * 2 * Math.PI; }
        // O giro ganha e perde velocidade aos poucos. Correndo muito, a curva é mais aberta.
        double maxW = mov ? Math.Min(luz ? 16 : 10, (luz ? 16000 : 6500) * e / Math.Max(Vel, 1)) : 10;
        giroV += (Lim(vira * (mov ? luz ? 18 : 12 : 8), -maxW, maxW) - giroV) * Perto(dt, luz || Acao == Acao.Tocaia ? 60 : 22); Giro = Volta(Giro + giroV * dt);

        // Freia antes de chegar: a velocidade cai com a distância que falta.
        double alvoV = mov && !freia ? luz ? Math.Min(1800 * e, Math.Sqrt(2 * 4200 * e * d) * .8 + 60 * e) : Math.Min(1300 * e, Math.Sqrt(2 * 1500 * e * d) * .8 + 12 * e) : 0;
        if (caixa || ronda || mesa || trama || rodopio || espia) { }
        else if (mov)
        {
            // Ele anda para onde o corpo aponta: a troca de direção vira uma curva, mais devagar no meio dela. Bem perto do alvo, vai direto até ele.
            double reto = Math.Atan2(dy, dx), falta = Volta(reto - Giro), curva = Suave((d - 8 * e) / (40 * e)), rumoV = freia ? Giro : reto - falta * curva, quer = alvoV * Math.Max(.3, Math.Cos(falta * curva));
            double ex = quer * Math.Cos(rumoV) + (Leva ? mvx : 0) - vx, ey = quer * Math.Sin(rumoV) + (Leva ? mvy : 0) - vy, dif = Math.Sqrt(ex * ex + ey * ey), forca = (quer > Vel ? luz ? 4200 : 1700 : luz ? 9000 : 5000) * e * dt, parte = dif > forca ? forca / dif : 1;
            vx += ex * parte; vy += ey * parte; Vel = Math.Sqrt(vx * vx + vy * vy);
        }
        else if (Acao == Acao.Arrasto)
        {
            // Agarrado: ele anda junto com a seta, e a diferença que falta some aos poucos.
            double kd = Perto(dt, 12), kv = Perto(dt, 15), z = Math.Max(dt, .001), ix = dmx + (dx - dmx) * kd, iy = dmy + (dy - dmy) * kd;
            X += ix; Y += iy; vx += (ix / z - vx) * kv; vy += (iy / z - vy) * kv; Vel = Math.Sqrt(vx * vx + vy * vy);
        }
        else { double f = Acao == Acao.Tonto ? Math.Exp(-dt * 6) : 0; vx *= f; vy *= f; Vel = Math.Sqrt(vx * vx + vy * vy); }   // tonto, ele escorrega até parar
        if (caixa || ronda || mesa || trama || rodopio || espia || Acao == Acao.Arrasto) { } else if (d > 0 && mov && Vel < 150 * e && Vel * dt >= d) { X += dx; Y += dy; } else { X += vx * dt; Y += vy * dt; }
        if (!espia) Prender(ref X, ref Y, e); Pulo = Acao == Acao.Bote ? Math.Sin(Math.PI * Lim(T / .38, 0, 1)) * 34 : mesa ? 24 * Math.Sin(Math.PI * Lim(Etapa == 0 ? T / .42 : Etapa == 4 ? (T - contente) / .38 : 0, 0, 1)) : 0;
        // Ele passa por cima da beira com um pulinho e fica no nível da areia.
        if (caixa) { double b = Math.Abs(X - CaixaX) / e; Pulo = b < 22 ? 5 : b < 60 ? 5 * (60 - b) / 38 + 12 * Math.Sin(Math.PI * (60 - b) / 38) : 0; mov = passeia; }

        // O peso de cada pose anda até o alvo. Correr e andar se misturam conforme a velocidade.
        double vr = Vel / e, r = Suave((vr - 170) / 200), m = Suave(vr / 45), soma = 0;
        // As patas só vão para a coisa quando ele já virou para ela.
        bool pega = Acao == Acao.Arrasto && Math.Abs(Volta(alvoG - Giro)) < .7; alvo[10] = pega && !Puxando ? 1 : 0; alvo[11] = pega && Puxando ? 1 : 0; alvo[12] = Acao == Acao.Coelho ? 1 : 0; alvo[13] = Acao == Acao.Massa ? 1 : 0; alvo[14] = espia && !corre ? 1 : 0;
        alvo[1] = mov ? 1 - m : cava || Acao == Acao.Arrasto && !pega ? 1 : 0; alvo[2] = mov ? m * (1 - r) : 0; alvo[3] = mov ? m * r : 0;
        alvo[4] = Acao == Acao.Dormindo ? 1 : 0; alvo[5] = Acao == Acao.Acordando && T < .62 || Acao == Acao.Bote && T >= .38 ? 1 : 0;
        alvo[6] = Acao == Acao.Tocaia ? 1 : 0; alvo[7] = Acao == Acao.Bote && T < .38 ? 1 : 0; alvo[8] = empe ? 1 : 0; alvo[9] = faz ? 1 : 0;
        alvo[0] = mov || alvo[1] + alvo[9] + alvo[4] + alvo[5] + alvo[6] + alvo[7] + alvo[8] + alvo[10] + alvo[11] + alvo[12] + alvo[13] + alvo[14] > 0 ? 0 : 1;
        double k = Perto(dt, Acao == Acao.Dormindo ? 5 : Acao == Acao.Bote ? 20 : 12);
        for (int i = 0; i < 15; i++) { pesos[i] += (alvo[i] - pesos[i]) * k; soma += pesos[i]; }
        // O passo acompanha o chão que ele anda.
        // Puxando, ele anda de ré.
        fase = (fase + (pega && Puxando ? -1 : 1) * dt * Math.Min(3.4, vr / (40 + 41 * r)) + 1) % 1;
        Passada(poses[2], fase, false); Passada(poses[3], fase, true); impulso += (m - impulso) * Perto(dt, 12); Esforco(poses[10], Empurra, impulso); Esforco(poses[11], Puxa, impulso); if (Acao == Acao.Coelho) Coelhada(poses[12], T); if (Acao == Acao.Massa) Amassar(poses[13], T); Rola = Suave(pesos[12] / soma);
        for (int j = 0; j < N; j++) { double v = 0; for (int i = 0; i < 15; i++) v += poses[i][j] * pesos[i]; P[j] = v / soma; }
        // Na ronda, ele anda abaixado, de caça.
        VidaDoRabo(dt, mov && r < .5, (pesos[1] + pesos[2]) / soma, pesos[0] / soma); Ponta *= 1 - gira;
        gira += ((rodopio ? 1 : 0) - gira) * Perto(dt, 8); P[18] += (.05 - P[18]) * gira; P[19] *= 1 - gira; P[20] += (.3 - P[20]) * gira;     // o rabo se enrola para perto do rosto
        Malicia += ((trama || mesa && Etapa == 0 ? 1 : ronda ? .5 : 0) - Malicia) * Perto(dt, 6); P[20] += .1 * Malicia * Math.Sin(Tempo * 6);
        baixo += ((ronda || chega ? 1 : 0) - baixo) * Perto(dt, 7); P[1] -= 3 * baixo; P[3] -= 6 * baixo; P[5] -= 3 * baixo;
        if (faz && T > .5 && T < 2.6) { double f = .45 * Math.Sin(T * 42); P[1] += f; }     // a força: só o quadril treme, o rosto fica parado

        // A cabeça segue o mouse, mesmo numa mexida pequena.
        double hx = mx - X, hz = Y - 48 * e - my, dorme = pesos[4] / soma, kc = Perto(dt, 11);
        double rumoC = Math.Atan2(80 * e, hx), sobe = Math.Atan2(hz, Math.Sqrt(hx * hx + 6400 * e * e)) * .75;
        if (Acao == Acao.Arrasto) { rumoC = Giro + 1 * Math.Cos(Giro); sobe = .05; }     // o rosto vira um pouco para quem olha
        if (Acao == Acao.Coelho) { rumoC = Math.PI / 2; sobe = .1 + .12 * Math.Sin(T * 9); }
        // Na caixinha: cavando, ele olha para a areia; fazendo, fica parado, olhando para cima, com cara de bocó.
        if (cava) { rumoC = Giro; sobe = -.55; } else if (faz) { rumoC = Math.PI / 2; sobe = .32; } else if (passeia) { rumoC = Giro; sobe = 0; }
        Boco += ((faz && T > .4 ? 1 : 0) - Boco) * Perto(dt, 10);
        // Na ronda, ele não tira o olho do mouse. Na mesa, ele olha para o usuário enquanto empurra, e depois vê a seta cair.
        if (rodopio) { rumoC = Giro + 1.2 * viraRabo; sobe = -.1; }
        if (espia) { rumoC = Math.PI / 2 + (Etapa == 2 && T > .7 && T < 2.4 ? T < 1.5 ? .8 : -.8 : 0); sobe = .05; }
        if (trama && T > .9 && T < 1.8) { rumoC = Math.PI / 2; sobe = 0; }
        if (ronda) { rumoC = Giro + 1.15 * rondaS; sobe = -.05; } else if (mesa && (Etapa == 1 && T > .5 || Etapa == 2 || Etapa == 4)) { rumoC = Math.PI / 2; sobe = .06; }
        // Tonto, a cabeça roda. Com carinho, ela sobe.
        if (Acao == Acao.Tonto) { rumoC = Giro + .5 * Math.Cos(T * 7); sobe = .3 * Math.Sin(T * 7); }
        Amor += ((amado ? 1 : 0) - Amor) * Perto(dt, 6); Zonzo += ((Acao == Acao.Tonto ? 1 : 0) - Zonzo) * Perto(dt, 12); sobe += (.35 + .1 * Math.Sin(Tempo * 5)) * Amor;
        double rel = Volta(rumoC - Giro) * (1 - dorme) * (mov && !ronda && !chega && !rodopio ? .45 : 1);
        CabecaGiro += (Lim(rel, -1.25, 1.25) - CabecaGiro) * kc; CabecaSobe += (sobe * (1 - dorme) - CabecaSobe) * kc;

        // Com o mouse bem no nariz, qualquer um fica vesguinho.
        double ny = Mostra(Giro + CabecaGiro), np = CabecaSobe - P[21], na = 20 * Math.Cos(np) + 6.5 * Math.Sin(np), nf = P[2] + P[4];
        double nx = X + (nf * Math.Cos(Giro) + Math.Cos(ny) * na) * e - mx, nz = Y + ((nf * Math.Sin(Giro) + Math.Sin(ny) * na) * CS - (P[3] + P[5] + 20 * Math.Sin(np) - 6.5 * Math.Cos(np)) * CC) * e - my, perto = (noNariz ? 13 : 9) * e;
        noNariz = Acao == Acao.Sentado && Math.Sin(ny) > .3 && nx * nx + nz * nz < perto * perto; Nariz += ((noNariz ? 1 : 0) - Nariz) * Perto(dt, 12);

        // O balãozinho só aparece com ele sentado. O tempo só conta enquanto o balãozinho está à vista.
        bool fala = Avisar > 0 && Acao == Acao.Sentado; if (fala) Avisar -= dt; Aviso += ((fala ? 1 : 0) - Aviso) * Perto(dt, 9);
        double boceja = Acao == Acao.Bocejo ? Suave(T / .45) * Suave((1.6 - T) / .4) : 0;
        double morde = Acao == Acao.Bote ? .6 * Suave(T / .12) * Suave((.62 - T) / .2) : 0;     // no bote, ele abre a boca para morder a seta
        Boca += (Math.Max(boceja, morde) - Boca) * Perto(dt, 16);
        double miraX = (mx - X) / e, miraY = (my - Y) / e;
        if (Acao == Acao.Patada) { double z = Perto(dt, 25); MiraX += (miraX - MiraX) * z; MiraY += (miraY - MiraY) * z; }
        else { if (cava || mesa) Mirando = false; if (Pata < .02) { MiraX = miraX; MiraY = miraY; } }
        if (cava) { double n = T / .17; Pata = T > .25 ? Math.Sin(Math.PI * (n % 1)) : 0; Mao = (int)n % 2; Alto = .22; }
        else if (mesa && (Etapa == 2 || Etapa == 3 && T < .24)) { Mao = lado > 0 ? 1 : 0; Alto = .3; Pata = Math.Sin(Math.PI * Lim((Etapa == 2 ? T % Toque : T + .28) / .52, 0, 1)); }
        else Pata = Acao == Acao.Patada ? Math.Sin(Math.PI * Lim(T / dur, 0, 1)) : Pata * Math.Exp(-dt * 16);
        // O rabo troca de lado balançando, e só quando ele já virou de verdade. As duas marcas são para não piscar quando ele corre bem de lado.
        double cr = Math.Cos(Giro), sr = Math.Sin(Giro); if (Math.Abs(cr) > .2) ladoAlvo = Math.Sign(cr); if (rodopio) ladoAlvo = viraRabo; LadoRabo += (ladoAlvo - LadoRabo) * Perto(dt, 7); RaboNaFrente = sr < -.3 || sr < -.1 && RaboNaFrente;
        pisca -= dt; if (pisca < -.13) pisca = 2.5 + sorte.NextDouble() * 4;
        // De vez em quando, o siamês fica vesgo por um segundo e meio. Os outros não usam este número.
        Solta -= dt; if (Solta < -1.4) Solta = 15 + sorte.NextDouble() * 20;
        envesga -= dt; if (envesga < -1.5) envesga = 5 + sorte.NextDouble() * 6;
        Vesgo += ((envesga < 0 ? 1 : 0) - Vesgo) * Perto(dt, 9);
        bool fechado = Acao == Acao.Dormindo || Acao == Acao.Massa || Acao == Acao.Acordando && T < .6 || boceja > .5 || Amor > .5 || pisca < 0 && Zonzo < .5 && !faz;
        Olho += ((fechado ? 0 : pega && Puxando ? .72 : 1) - Olho) * Perto(dt, 22);
        double pup = faz ? .3 : Acao == Acao.Coelho || ronda || rodopio || espia ? 1 : mesa ? .7 : trama ? T > .9 && T < 1.8 ? .25 : 1 : Acao == Acao.Patada || Acao == Acao.Tocaia || Acao == Acao.Bote || luz || r > .5 && mov ? 1 : mov ? .6 : d < 60 * e && parado < .8 ? .55 : .22;
        Pupila += (pup - Pupila) * Perto(dt, 7);
    }
}

// Um pedaço do corpo: uma linha entre dois pontos, com um raio em cada ponta.
public struct Osso
{
    public PointF A, B; public double Ra, Rb;
    public Osso(PointF a, double ra, PointF b, double rb) { A = a; Ra = ra; B = b; Rb = rb; }
}

// A pele: uma forma só em volta de todos os ossos, sem dobra nem gomo.
// Cada ponto de uma grade mede a distância até os ossos; onde a distância é zero passa o contorno. Um osso se funde no outro em curva.
public class Pele
{
    const double Grade = 1.7;
    static readonly int[][] Linhas = { new int[0], new[] { 3, 0 }, new[] { 0, 1 }, new[] { 3, 1 }, new[] { 1, 2 }, new[] { 3, 0, 1, 2 }, new[] { 0, 2 }, new[] { 3, 2 }, new[] { 2, 3 }, new[] { 2, 0 }, new[] { 0, 1, 2, 3 }, new[] { 2, 1 }, new[] { 1, 3 }, new[] { 1, 0 }, new[] { 0, 3 }, new int[0] };
    float[] campo = new float[9000]; int[] segue = new int[18000]; int w, h; double x0, y0;
    static double Funde(double a, double b, double k) { double d = k - Math.Abs(a - b); return Math.Min(a, b) - (d > 0 ? d * d / k / 4 : 0); }
    static double Dist(Osso[] l, double x, double y, double k)
    {
        double m = 1000;
        for (int i = 0; i < l.Length; i++)
        {
            double dx = l[i].B.X - l[i].A.X, dy = l[i].B.Y - l[i].A.Y, u = x - l[i].A.X, v = y - l[i].A.Y, z = (u * dx + v * dy) / (dx * dx + dy * dy + 1e-6); if (z < 0) z = 0; else if (z > 1) z = 1;
            u -= dx * z; v -= dy * z; double d = Math.Sqrt(u * u + v * v) - l[i].Ra - (l[i].Rb - l[i].Ra) * z; m = k > 0 ? Funde(m, d, k) : Math.Min(m, d);
        }
        return m;
    }
    // Cada perna se funde só no tronco, nunca em outra perna.
    public Pele Medir(Osso[] tronco, Osso[] cabeca, Osso[] rabo, params Osso[][] pernas)
    {
        double x1 = -1e9, y1 = -1e9; x0 = y0 = 1e9; var todos = new List<Osso[]> { tronco, cabeca, rabo }; todos.AddRange(pernas);
        foreach (var l in todos) foreach (var o in l) { x0 = Math.Min(x0, Math.Min(o.A.X - o.Ra, o.B.X - o.Rb)); y0 = Math.Min(y0, Math.Min(o.A.Y - o.Ra, o.B.Y - o.Rb)); x1 = Math.Max(x1, Math.Max(o.A.X + o.Ra, o.B.X + o.Rb)); y1 = Math.Max(y1, Math.Max(o.A.Y + o.Ra, o.B.Y + o.Rb)); }
        x0 -= 6; y0 -= 6; w = (int)Math.Ceiling((x1 + 6 - x0) / Grade) + 1; h = (int)Math.Ceiling((y1 + 6 - y0) / Grade) + 1; if (campo.Length < w * h) { campo = new float[w * h]; segue = new int[w * h * 2]; }
        for (int j = 0, n = 0; j < h; j++) for (int i = 0; i < w; i++, n++)
        {
            double x = x0 + i * Grade, y = y0 + j * Grade, a = Dist(tronco, x, y, 9), m = Funde(a, Dist(cabeca, x, y, 4), 7); if (rabo.Length > 0) m = Math.Min(m, Funde(a, Dist(rabo, x, y, 0), 8));
            foreach (var l in pernas) m = Math.Min(m, Funde(a, Dist(l, x, y, 4), 8)); campo[n] = (float)m;
            // Longe do contorno, os vizinhos ficam do mesmo lado: não precisa medir.
            for (int z = (int)((Math.Abs(m) * .8 - 2) / Grade) - 1; z > 0 && i < w - 1; z--) { i++; campo[++n] = (float)m; }
        }
        return this;
    }
    // O contorno a uma distância da pele: 0 é a própria pele. Cada quadradinho diz de que lado a linha entra e sai. A aresta 2n é a de cima do ponto n; 2n+1, a da esquerda.
    public GraphicsPath Contorno(double nivel)
    {
        var p = new GraphicsPath(FillMode.Winding); var inicio = new List<int>(); float v0 = (float)nivel; for (int i = w * h * 2 - 1; i >= 0; i--) segue[i] = -1;
        for (int j = 0; j < h - 1; j++) for (int i = 0; i < w - 1; i++)
        {
            int n = j * w + i, q = (campo[n] < v0 ? 1 : 0) | (campo[n + 1] < v0 ? 2 : 0) | (campo[n + w + 1] < v0 ? 4 : 0) | (campo[n + w] < v0 ? 8 : 0); if (q == 0 || q == 15) continue;
            var l = Linhas[q]; for (int z = 0; z < l.Length; z += 2) { int a = Aresta(n, l[z]); segue[a] = Aresta(n, l[z + 1]); inicio.Add(a); }
        }
        var pt = new List<PointF>();
        foreach (int s in inicio)
        {
            pt.Clear();
            for (int k = s; k >= 0 && segue[k] >= 0; )
            {
                int n = k >> 1, o = (k & 1) == 1 ? n + w : n + 1; double u = (campo[n] - v0) / (campo[n] - campo[o]), x = x0 + n % w * Grade, y = y0 + n / w * Grade;
                pt.Add((k & 1) == 1 ? new PointF((float)x, (float)(y + u * Grade)) : new PointF((float)(x + u * Grade), (float)y)); int z = segue[k]; segue[k] = -1; k = z;
            }
            // Um furinho entre as patas pisca a cada passo. Furo pequeno fica tapado.
            int t = pt.Count; if (t < 3) continue; double ar = 0; for (int i = 0; i < t; i++) { PointF a = pt[i], b = pt[(i + 1) % t]; ar += a.X * b.Y - b.X * a.Y; } if (Math.Abs(ar) < 70) continue;
            var c = new PointF[2 * t];
            for (int i = 0; i < t; i++) { PointF a = pt[(i + t - 1) % t], b = pt[i], d = pt[(i + 1) % t]; c[2 * i] = new PointF((a.X + b.X) / 2, (a.Y + b.Y) / 2); c[2 * i + 1] = new PointF((a.X + 2 * b.X + d.X) / 4, (a.Y + 2 * b.Y + d.Y) / 4); }
            p.AddPolygon(c);
        }
        return p;
    }
    int Aresta(int n, int lado) { return lado == 0 ? 2 * n : lado == 1 ? 2 * (n + 1) + 1 : lado == 2 ? 2 * (n + w) : 2 * n + 1; }
}

// O desenho, a mancha lisa: a pele de uma cor só com a borda em volta, as marcas por dentro e o rosto por cima.
public static class Desenho
{
    const double Cam = .38; static readonly double CS = Math.Sin(Cam), CC = Math.Cos(Cam);
    // A janela, em unidades do gato, com os pés em (Meio, Chao). Todos os movimentos cabem nela, em qualquer ângulo.
    const float Meio = 112, Chao = 136, Baixo = 36;
    public static Size Tela(float e) { return new Size(2 * (int)Math.Ceiling(Meio * e), (int)Math.Ceiling((Chao + Baixo) * e)); }
    public static Point Pes(float e) { return new Point((int)Math.Ceiling(Meio * e), (int)Math.Round(Chao * e)); }

    // O tapa vai até a seta. Devolve o lugar da pata, no corpo, e quanto ela levanta no caminho; o peito se estica junto.
    const double Alcance = 41;
    static double[] Mirar(Cerebro c, double[] p, double cg, double sg)
    {
        if (!c.Mirando || c.Pata < .01) return null; int l = c.Mao == 1 ? -1 : 1; double z = c.Pata, tx = c.MiraX, ty = c.MiraY;
        // Com a seta em cima do rosto, a pata bate ao lado dele: atrás da cabeça, ela não apareceria.
        double hx = (p[2] + p[4]) * cg, dy = ty - ((p[2] + p[4]) * sg * CS - (p[3] + p[5]) * CC), sai = Math.Sqrt(Math.Max(0, 27 * 27 - dy * dy)); if (Math.Abs(tx - hx) < sai) tx = hx - l * (sg < 0 ? -1 : 1) * sai;
        p[2] += 4 * z; p[3] += (ty > -16 ? -4 : c.EmPeso > .5 ? 5 : 1.5) * z;
        double bx = p[2] * cg - l * 5.5 * sg, by = p[2] * sg + l * 5.5 * cg, bu = p[3] - 2, y = by + 8, u = (y * CS - ty) / CC; if (u < 4.5) { u = 4.5; y = (ty + 4.5 * CC) / CS; }
        double dx = tx - bx, dz = y - by, du = u - bu, k = Math.Min(1, Alcance / Math.Sqrt(dx * dx + dz * dz + du * du)), wx = bx + dx * k, wy = by + dz * k;
        return new[] { wx * cg + wy * sg, wy * cg - wx * sg, bu + du * k, ty > -30 ? 11 : 0 };
    }
    static PointF Ver(double x, double y, double z) { return new PointF((float)x, (float)(y * CS - z * CC)); }
    static double Vis(double y, double z) { return y * CC + z * CS; }
    // Uma peça de roupa em dois tamanhos: ela mesma e a borda de fora. Preencher a parte maior custa menos do que contornar.
    // Só as pontas (a saia) usam caneta.
    const double Fora = 1.8;
    class Forma : IDisposable
    {
        public GraphicsPath Cheia = new GraphicsPath(FillMode.Winding), Borda = new GraphicsPath(FillMode.Winding), Pontas = new GraphicsPath(FillMode.Winding);
        public int Camada; public Color Cor;
        public void Contorno(Graphics g, Brush b, Pen c) { g.FillPath(b, Borda); if (Pontas.PointCount > 0) g.DrawPath(c, Pontas); }
        public void Pintar(Graphics g) { using (var b = new SolidBrush(Cor)) g.FillPath(b, Cheia); }
        public void Dispose() { Cheia.Dispose(); Borda.Dispose(); Pontas.Dispose(); }
    }
    static readonly SolidBrush TintaRisco = new SolidBrush(Color.FromArgb(28, 26, 32));
    static void Circulo(GraphicsPath p, PointF a, double r) { float q = (float)r; p.AddEllipse(a.X - q, a.Y - q, 2 * q, 2 * q); }
    static void Bola(Forma p, PointF a, double r) { Circulo(p.Cheia, a, r); Circulo(p.Borda, a, r + Fora); }
    static void Ponta(Forma p, params PointF[] l) { Poli(p.Cheia, l); Poli(p.Pontas, l); }
    // Todo polígono vai na mesma volta dos círculos. Ao contrário, um apagaria o outro e abriria um furo.
    static void Poli(GraphicsPath p, params PointF[] l)
    {
        float ar = 0; for (int i = 0; i < l.Length; i++) { var w = l[(i + 1) % l.Length]; ar += l[i].X * w.Y - w.X * l[i].Y; }
        if (ar < 0) Array.Reverse(l); p.AddPolygon(l);
    }
    static PointF Na(PointF o, double r, double g) { return new PointF(o.X + (float)(r * Math.Cos(g)), o.Y + (float)(r * Math.Sin(g))); }
    static void Liga(Forma p, PointF a, double ra, PointF b, double rb)
    {
        Bola(p, b, rb); double dx = b.X - a.X, dy = b.Y - a.Y, d = Math.Sqrt(dx * dx + dy * dy); if (d <= Math.Abs(ra - rb) + .01) return;
        double t = Math.Atan2(dy, dx), k = Math.Acos((ra - rb) / d);
        Faixa(p.Cheia, a, ra, b, rb, t, k); Faixa(p.Borda, a, ra + Fora, b, rb + Fora, t, k);
    }
    static void Faixa(GraphicsPath p, PointF a, double ra, PointF b, double rb, double t, double k) { Poli(p, Na(a, ra, t - k), Na(b, rb, t - k), Na(b, rb, t + k), Na(a, ra, t + k)); }
    static void Oval(Graphics g, Color c, double x, double y, double rx, double ry) { using (var b = new SolidBrush(c)) Oval(g, b, x, y, rx, ry); }
    static void Oval(Graphics g, Brush b, double x, double y, double rx, double ry) { g.FillEllipse(b, (float)(x - rx), (float)(y - ry), (float)(2 * rx), (float)(2 * ry)); }

    static readonly SolidBrush Pupila = new SolidBrush(Color.FromArgb(11, 11, 13)), Boca = new SolidBrush(Color.FromArgb(125, 39, 52)), Lingua = new SolidBrush(Color.FromArgb(240, 138, 155));
    static Pen Redonda(Color c, float w) { return new Pen(c, w) { StartCap = LineCap.Round, EndCap = LineCap.Round }; }

    static readonly Pele PeleCorpo = new Pele(), PeleCabeca = new Pele(); static readonly Osso[] Nada = new Osso[0];
    class Perna { public Osso[] Ossos; public double Fundo; }
    static void Tubos(GraphicsPath m, IEnumerable<Osso> l, double mais) { foreach (var o in l) Tubo(m, o.A, o.Ra + mais, o.B, o.Rb + mais); }

    // Desenha com os pés em (x, y).
    public static void Gato(Graphics g, Cerebro c, float x, float y, float e)
    {
        var pelo = Pelo.Turma[c.Veste.Gato]; var p = (double[])c.P.Clone(); double cg = Math.Cos(c.Giro), sg = Math.Sin(c.Giro), senta = c.Sentar, resp = Math.Sin(c.Tempo * (c.Acao == Acao.Dormindo ? 1.7 : 2.6)) * .5, dorme = c.Peso(4);
        const double Z = .99, RQ = 13.6, RT = 12.2;     // o tamanho da cabeça e os raios do quadril e do peito
        {
            // Deitado e sentado, o quadril já está no chão: ali o corpo quase não muda de altura.
            Func<double, double> sobe = v => Math.Max(0, Math.Min(1, v)); p[1] += -.45 + 2.5 * sobe((p[1] - 13) / 12); p[3] += -.45 + 2.5 * sobe((p[3] - 12) / 14); p[5] -= .15;
            // Compacto. Sentado, o rabo fica no chão, para trás. Dormindo, ele encolhe numa bola.
            double S = Math.Min(1, c.Peso(0) + c.Peso(9)), W = c.Peso(2), K = c.Peso(3), A = Math.Min(1, c.Peso(1) + W + K);
            p[0] += 2 * A; for (int i = 6; i < 18; i += 3) { bool fr = i < 12; p[i] += (fr ? .5 : -4) * S - (fr ? 7 * dorme : 0); }
            p[7] += 1.2 * S; p[10] -= 1.2 * S; p[18] -= .75 * S; p[19] += (.11 - p[19]) * S + (.13 - p[19]) * .4 * W; p[20] += .06 * S + .1 * A + .2 * c.Peso(10) + .02 * dorme; p[0] += 6 * dorme;
        }
        // O andar mexe o corpo inteiro. O peso vai para cima da pata que está no chão: primeiro o quadril, logo depois o peito. A cabeça fica quase parada.
        // Cada ombro sobe nas costas quando a pata dele sustenta o corpo, e cada anca também. É o que se vê num gato andando de lado.
        double reb = Math.Min(1, c.Peso(2) + .5 * c.Peso(3)) * (1 - c.Rola), fi = 2 * Math.PI * c.Fase, onda = Math.Sin(fi - .4), ondaF = Math.Sin(fi - 2), qs = reb * (2.2 * Math.Sin(fi - 1) + 1.8 * onda), ts = reb * (2.2 * Math.Sin(fi - 1) + 1.7 * ondaF);
        double[] tapa = Mirar(c, p, cg, sg);
        // O corpo pode rolar em volta do próprio eixo, com a barriga passando por quem olha, até ficar para cima.
        double rol = c.Rola, rs = Math.Sin(2.85 * rol) * (cg < 0 ? -1 : 1), rc = Math.Cos(2.85 * rol);
        Func<double, double, double, PointF> Solo = (f, s, u) => Ver(f * cg - s * sg, f * sg + s * cg, u), T = (f, s, u) => Solo(f, s * rc - (u - 14) * rs, 14 + s * rs + (u - 14) * rc);
        Func<double, double, double, double> V = (f, s, u) => Vis(f * sg + (s * rc - u * rs) * cg, s * rs + u * rc);
        // Tronco: a coluna tem uma junta no meio, que sobe quando o corpo encolhe.
        PointF q = T(p[0], qs, p[1]), t = T(p[2], ts, p[3] + resp); double rq = RQ + resp * .6 + 4.5 * dorme, rt = RT + 2 * dorme, cf = p[2] - p[0], cu = p[3] - p[1], cd = Math.Max(.01, Math.Sqrt(cf * cf + cu * cu));
        double arco = Math.Max(-1.5, Math.Min(3.5, (32 - cd) * .3)) + 3 * dorme, rm = 12.3 + resp * .5 + 4 * dorme; var meio = T((p[0] + p[2]) / 2 - cu / cd * arco, (qs + ts) / 2, (p[1] + p[3]) / 2 + cf / cd * arco);
        // Pernas: um cone só, curto, que sai do corpo sem emenda e afina até a ponta. A dobra é leve. Mais juntas que isso deixaram o andar cheio de quebras.
        var pernas = new Perna[4];
        for (int i = 0; i < 4; i++)
        {
            int k = 6 + i * 3, s = i % 2 == 1 ? -1 : 1; bool frente = i < 2; double f = p[k], ps = p[k + 1], u = p[k + 2] + 4.5;
            if (tapa != null && i == c.Mao) { double z = c.Pata; f += (tapa[0] - f) * z; ps += (tapa[1] - ps) * z; u += (tapa[2] - u) * z + tapa[3] * 4 * z * (1 - z); }
            else if (c.Pata > .01 && i == c.Mao) { double em = c.EmPeso; f += (20 + 8 * em) * c.Pata; u += (34 * c.Alto * (1 - em) + 12 * em) * c.Pata; ps += s * (17 * c.Alto * (1 - em) - 4 * em) * c.Pata; }
            double bf = frente ? p[2] : p[0], bu = (frente ? p[3] : p[1]) - 2 + s * reb * (frente ? 2.2 * ondaF : 2 * onda), bs = s * (frente ? 5.29 : 5.87 + 2.5 * senta) + (frente ? ts : qs), df = f - bf, du = u - bu, dd = Math.Max(.01, Math.Sqrt(df * df + du * du));
            double curva = Math.Max(-1.6, Math.Min(1.6, Math.Sqrt(Math.Max(0, 729 - dd * dd)) * .09 * (frente ? -1 : 1))), mao = i == c.Mao ? 1.6 * Math.Min(1, c.Pata) : 0;
            PointF a = T(bf, bs, bu), jo = T(bf + df * .5 - du / dd * curva, bs + (ps - bs) * .5, Math.Max(rol > .01 ? -99 : 5, bu + du * .5 + df / dd * curva)), pe = T(f, ps, u + .2), dedo = T(f + 1.6 + (frente ? 0 : 2 * senta), ps, u - .3);
            double ra = frente ? 8 - 2 * senta : 10 + 1.5 * senta, rj = frente ? 6.3 - 1.5 * senta : 7.4 + 1.6 * senta, rp = frente ? 4.4 + mao : 4.5;
            pernas[i] = new Perna { Ossos = new[] { new Osso(a, ra, jo, rj), new Osso(jo, rj, pe, rp), new Osso(pe, rp, dedo, 4.1 + (frente ? mao : 0)) }, Fundo = (bf - (p[0] + p[2]) / 2) * sg * .6 + bs * cg + 30 * rol };
        }
        // Rabo: dez juntas, cada uma vira um pouco mais que a anterior, e ele afina até a ponta.
        var rabo = new Osso[10];
        {
            double f = p[0] - 11, s = qs, u = p[1] + 3, el = p[18], az = 0, on = Math.Sin(c.Tempo * 2.1); var ant = T(f, s, u);
            for (int i = 1; i <= 10; i++)
            {
                az += p[20] * c.LadoRabo + .06 * Math.Sin(c.Balanco - i * .5); el += p[19] + (i > 6 ? .07 * on : 0) + c.Ponta * Math.Max(0, Math.Min(1, (i - 4) / 2.0));
                f -= Math.Cos(el) * Math.Cos(az) * 5.9; s += Math.Cos(el) * Math.Sin(az) * 5.9; u = Math.Max(4.6, u + Math.Sin(el) * 5.9);
                var n = T(f, s, u); rabo[i - 1] = new Osso(ant, 5.4 - (i - 1) * .37, n, 5.4 - i * .37); ant = n;
            }
        }
        // Cabeça: base própria (F à frente, S de lado, U para cima), que gira separada do corpo
        double hy = c.Giro + c.CabecaGiro; hy += Cerebro.Volta(Cerebro.Mostra(hy) - hy) * (1 - dorme) * (1 - rol);     // dormindo ou de barriga para cima, ela fica como está
        double hp = c.CabecaSobe - p[21] + c.Boca * .35, ch = Math.Cos(hy), sh = Math.Sin(hy), cp = Math.Cos(hp), sp = Math.Sin(hp);
        double Fx = ch * cp, Fy = sh * cp, Fz = sp, Ux = -ch * sp, Uy = -sh * sp, Uz = cp, Sx = -sh, Sy = ch, Sz = 0;
        if (rol > 0) { double a = 1.05 * rol * (cg < 0 ? 1 : -1), k = Math.Cos(a), j = Math.Sin(a), ux = Ux, uy = Uy, uz = Uz; Ux = ux * k + Sx * j; Uy = uy * k + Sy * j; Uz = uz * k; Sx = Sx * k - ux * j; Sy = Sy * k - uy * j; Sz = -uz * j; }     // deitado, a cabeça tomba
        Func<double, double, double, PointF> D = (a, b, d) => Ver(a * Fx + b * Sx + d * Ux, a * Fy + b * Sy + d * Uy, a * Fz + b * Sz + d * Uz);
        var centro = Solo(p[2] + p[4], .35 * ts, p[3] + p[5] + resp);
        Func<double, double, double, PointF> H = (a, b, d) => { var w = D(a * Z, b * Z, d * Z); return new PointF(centro.X + w.X, centro.Y + w.Y); };
        // As duas orelhas ficam quase na mesma altura, mesmo de lado. A perspectiva inteira deixava uma bem mais alta que a outra.
        Func<double, double, double, PointF> Or = (a, b, d) => { var w = H(a, b, d); w.Y -= (float)(.4 * b * ch * CS); return w; };
        var cranio = new[] { new Osso(H(-1, 0, 2), 17 * Z, H(-1, .1, 2), 17 * Z), new Osso(H(3, 6, -3), 13.5 * Z, H(3, -6, -3), 13.5 * Z), new Osso(Or(-1, 10, 10.5), 8 * Z, Or(-1.5, 15.5, 30.5), 1.3), new Osso(Or(-1, -10, 10.5), 8 * Z, Or(-1.5, -15.5, 30.5), 1.3) };
        var partes = new List<Osso> { new Osso(q, rq, meio, rm), new Osso(meio, rm, t, rt), new Osso(t, rt * .8, H(-3, 0, -4), 9) };
        if (reb > .02) for (int l = -1; l <= 1; l += 2)
        {
            double o = 3.3 * reb * (1 + l * ondaF) - 2, a = 2.9 * reb * (1 + l * onda) - 2;
            partes.Add(new Osso(T(p[2] - 3, l * 4.5 + ts, p[3] + 5 + o), 7.5, T(p[2] + 3, l * 5 + ts, p[3] + 3 + o), 7.5)); partes.Add(new Osso(T(p[0] + 1, l * 5 + qs, p[1] + 5 + a), 9, T(p[0] + 5, l * 5 + qs, p[1] + 4 + a), 9));
        }
        var tronco = partes.ToArray();
        PeleCorpo.Medir(tronco, cranio, rabo, pernas[0].Ossos, pernas[1].Ossos, pernas[2].Ossos, pernas[3].Ossos); PeleCabeca.Medir(Nada, cranio, Nada);

        // dentro é um tico maior que a pele: o recorte do Windows não tem borda macia, e o fio da borda, refeito depois, cobre a sobra.
        using (GraphicsPath pele = PeleCorpo.Contorno(0), fora = PeleCorpo.Contorno(Fora), dentro = PeleCorpo.Contorno(.5), fio = PeleCorpo.Contorno(Fora / 2), coco = PeleCabeca.Contorno(0), halo = PeleCabeca.Contorno(.9))
        using (SolidBrush cor = new SolidBrush(pelo.Cor), traco = new SolidBrush(pelo.Traco), risca = new SolidBrush(pelo.Risca))
        {
            var pecas = Vestir(c, p, resp, T, H, V, (a, b, d) => Vis(a * Fy + b * Sy + d * Uy, a * Fz + b * Sz + d * Uz));

            // Espiando, a beira da tela corta o desenho.
            var corte = g.Save(); if (!double.IsNaN(c.Beira)) g.IntersectClip(new RectangleF(x - 400 * e, y - 400 * e, 800 * e, (float)(400 * e + (c.Beira - Math.Round(c.Y)) * e / c.Escala)));
            Areia(g, c, x, y, e, pelo.Traco, false); if (c.Acao == Acao.Mesa && c.MesaT > 0) Movel(g, c, x, y, e, pelo.Traco);
            var guarda = g.Save(); g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.Half; g.TranslateTransform(x, y - (float)c.Pulo * e); g.ScaleTransform(e, e);
            double vista = Vis(Fy, Fz); bool costas = Vis(sg, 0) < -.3;
            // Um disco preso na cabeça: a é o giro, b a altura, em radianos. faz desenha com o centro em 0,0.
            Action<double, double, double, Action> disco = (a, b, raio, faz) =>
            {
                double ca = Math.Cos(a), sa = Math.Sin(a), cb = Math.Cos(b), sb = Math.Sin(b), dx = ca * cb, dy = sa * cb;
                if (Vis(dx * Fy + dy * Sy + sb * Uy, dx * Fz + dy * Sz + sb * Uz) < .24) return;
                var s = g.Save(); Preso(g, D(-sa * Z, ca * Z, 0), D(-ca * sb * Z, -sa * sb * Z, cb * Z), H(raio * dx, raio * dy, raio * sb + 1)); faz(); g.Restore(s);
            };
            Action<GraphicsPath, Action> dentroDe = (q0, faz) => { var s = g.Save(); g.SetClip(q0, CombineMode.Intersect); faz(); g.Restore(s); };
            Action<Brush, Action<GraphicsPath>> mancha = (w, faz) => { using (var q0 = new GraphicsPath(FillMode.Winding)) { faz(q0); g.FillPath(w, q0); } };
            Action<Color, Action<GraphicsPath>> pinta = (w, faz) => { using (var b = new SolidBrush(w)) mancha(b, faz); };
            Action<int> veste = camada => { foreach (var z in pecas) if (z.Camada == camada) z.Pintar(g); };

            Action pintaRabo = () =>
            {
                if (!pelo.Rabo.IsEmpty) pinta(pelo.Rabo, m => { for (int i = 2; i < 10; i++) Tubo(m, rabo[i].A, rabo[i].Ra + .9, rabo[i].B, rabo[i].Rb + .9); });
                if (!pelo.Marca.IsEmpty) pinta(pelo.Marca, m => { for (int i = 0; i < 10; i++) if (pelo.Listras ? i == 4 || i == 7 : i > 7) Tubo(m, rabo[i].A, rabo[i].Ra, rabo[i].B, rabo[i].Rb); });
            };
            // A meia tem a borda de cima reta. As de longe são mais escuras: iguais, as quatro viravam um monte de bolinhas.
            Action<Perna> meia = w =>
            {
                if (pelo.Pe.IsEmpty) return; Osso o = w.Ossos[1], d = w.Ossos[2]; const double z = .62; var a = new PointF((float)(o.A.X + (o.B.X - o.A.X) * z), (float)(o.A.Y + (o.B.Y - o.A.Y) * z));
                pinta(w.Fundo < 0 ? pelo.PeLonge : pelo.Pe, m => { Reto(m, a, o.Ra + (o.Rb - o.Ra) * z + .9, o.B, o.Rb + .9); Tubo(m, o.B, o.Rb + .9, d.B, d.Rb + .9); });
            };
            // Marcas do tronco: pontos na superfície, de cima para os lados. Só as que olham para quem vê.
            Action marcas = () => { if (!pelo.Marca.IsEmpty) pinta(pelo.Marca, m =>
            {
                double xf = p[2], xu = p[3] + resp, df = p[0] - xf, du = p[1] - p[3], dd = Math.Sqrt(df * df + du * du), af = df / dd, au = du / dd;
                Action<double, double, double> lugar = (k, a, raio) =>
                {
                    double b = Math.Cos(a), n = Math.Sin(a), rr = RT + (RQ - RT) * k; if (V(-au * b, n, af * b) < 0) return;
                    Circulo(m, T(xf + df * k - au * b * rr, n * rr, xu + du * k + af * b * rr), raio);
                };
                // Cada listra nasce nas costas, ou na borda do corpo quando as costas não estão à vista, e afina até a ponta, um lado de cada vez.
                // Sentado, ela é curta, larga na borda e bem separada da vizinha: três arcos finos e compridos pareciam costelas. De costas, continuam as faixas do andar.
                double topo = V(au, 0, -af), curta = Math.Min(1, senta) * (1 - Math.Max(0, Math.Min(1, topo * 3)));
                Func<double, double, double> mix = (de, ate) => de + (ate - de) * curta;
                if (pelo.Listras) for (int n = 0; n < 3; n++) for (int s = -1; s <= 1; s += 2)
                {
                    double k = mix(Listras[n], ListrasSentado[n]), rr = RT + (RQ - RT) * Math.Min(1, k), t0 = Math.Atan2(V(0, s, 0), topo), ini = Math.Max(0, t0 - Math.PI / 2 - .1);
                    double fim = Math.Min(mix(1.68, Math.Max(.95, ini + .8)), t0 + Math.PI / 2 + .1), r0 = 0; var q0 = new PointF(); if (fim - ini < .3) continue;
                    for (int i = 0; i <= 7; i++)
                    {
                        double v = i / 7.0, an = ini + (fim - ini) * v, b = -Math.Cos(an), r = mix(2.4 - 1.1 * v, 2.7 - 1.9 * v);
                        var w = T(xf + df * k - au * b * rr, s * Math.Sin(an) * rr, xu + du * k + af * b * rr); if (i > 0) Tubo(m, q0, r0, w, r); q0 = w; r0 = r;
                    }
                }
                if (pelo.Manchas) { double z = Math.Min(1, senta); lugar(.5, Math.PI - .5 - 1.1 * z, 7); lugar(.7, Math.PI + .8 + .8 * z, 5.6); }
            }); };
            Action pintaRosto = () => dentroDe(coco, () =>
            {
                if (!pelo.Mascara.IsEmpty)
                {
                    pinta(pelo.Mascara, m => { for (int i = 2; i < 4; i++) Circulo(m, new PointF((cranio[i].A.X + 2 * cranio[i].B.X) / 3, (cranio[i].A.Y + 2 * cranio[i].B.Y) / 3), 7); });
                    disco(0, -.3, 18.6, () => Oval(g, pelo.Mascara, 0, 0, 11.5, 10.5));
                }
                if (pelo.Manchas) disco(-.55, .3, 18.4, () => Oval(g, pelo.Marca, 0, 0, 11, 13));
                // Olhos: vistos de lado, eles se achatam sozinhos. Eles crescem um pouco quando a pupila dilata.
                for (int k0 = -1; k0 <= 1; k0 += 2)
                {
                    int l = k0;
                    disco(l * .47, -.04, 18.6, () =>
                    {
                        float zo = (float)(.74 * (1 + .16 * c.Pupila)); g.ScaleTransform(zo, zo);
                        double ab = c.Olho; if (ab < .3) { using (var f = Redonda(pelo.Fecha, 1.7f)) g.DrawArc(f, -4.9f, -7.3f, 9.8f, 9.8f, 28.6f, 122.7f); return; }
                        Oval(g, pelo.Olho, 0, 0, 7.3, 7.8 * ab); if (c.Zonzo > .5)
                        {
                            // Tonto: a pupila vira uma espiral que gira.
                            var esp = new PointF[26]; for (int k = 0; k < 26; k++) { double z = .4 + k * .24, an = k * .52 - c.Tempo * 9; esp[k] = new PointF((float)(Math.Cos(an) * z), (float)(Math.Sin(an) * z)); }
                            using (var f = Redonda(Pupila.Color, 1.5f)) g.DrawLines(f, esp); return;
                        }
                        double ve = Math.Max(pelo.Vesgo ? c.Vesgo : 0, c.Nariz), desce = pelo.Tedio ? 2 : ve * 1.2, bc = c.Boco, px = -l * (.6 + 3.3 * ve), dy = 2.7 * bc;
                        Oval(g, Pupila, px, (-desce + dy) * ab, Math.Min(1.5 + 3.9 * c.Pupila, 7.4 - 3.9 * ve), Math.Min(4.6 + c.Pupila - ve, 7.6 - Math.Max(desce, Math.Abs(dy))) * ab);
                        Oval(g, Brushes.White, px + 1.2, (2.4 - desce * 1.6 + dy) * ab, 1.25, 1.25);
                        // Cara de tédio: a pálpebra cobre a metade de cima. Ela abre quando ele caça.
                        double alto = .8 + 5 * Math.Max(Math.Max(bc, c.Nariz), Math.Min(1, c.Pupila * 1.6 - .6)), rt0 = 7.8 * ab;
                        if (pelo.Tedio && alto < rt0)
                        {
                            double a0 = Math.Asin(alto / rt0); var q0 = new PointF[13]; for (int i = 0; i < 13; i++) { double a = a0 + (Math.PI - 2 * a0) * i / 12; q0[i] = new PointF((float)(7.5 * Math.Cos(a)), (float)((rt0 + .1) * Math.Sin(a))); }
                            using (var b = new SolidBrush(pelo.Marca)) g.FillPolygon(b, q0);
                        }
                    });
                }
                // A boquinha só aparece no bocejo e no bote. No resto, quem fala são os olhos.
                double bo = c.Boca; if (vista < .15 || bo < .08) return;
                var s = g.Save(); Preso(g, D(0, Z, 0), D(0, 0, Z), H(20, 0, -6.5));
                Oval(g, Boca, 0, -2 - 4 * bo, 4.6, 5.4 * bo); Oval(g, Lingua, 0, -2 - 6.2 * bo, 3.1, 2.7 * bo);
                for (int l = -1; l <= 1; l += 2) g.FillPolygon(Brushes.White, new[] { new PointF(l * 1.2f, 0), new PointF(l * 3.4f, -.6f), new PointF(l * 2.3f, -3.2f) });
                g.Restore(s);
            });
            // O xizinho, logo abaixo da base do rabo. Ele cresce quando o gatinho fica de costas e some quando vira de lado.
            Action xizinho = () =>
            {
                double kx = rol > .01 || dorme > .01 ? 0 : Cerebro.Suave((-sg - .8) / .14); if (kx <= 0) return;
                float bx = rabo[0].A.X, yx = rabo[0].A.Y + 8.6f, mx = (float)(1.9 * kx), lx = (float)(mx * -sg);
                using (var f = Redonda(pelo.Xis, 1.3f)) { g.DrawLine(f, bx - lx, yx - mx, bx + lx, yx + mx); g.DrawLine(f, bx + lx, yx - mx, bx - lx, yx + mx); }
            };
            // A cabeça, com um fio curto e fino: só o queixo e a bochecha.
            Action rosto = () =>
            {
                veste(2); float hy0 = H(0, 0, 0).Y; Color r0 = Color.FromArgb(0, pelo.Risca), r1 = Color.FromArgb(176, pelo.Risca);
                using (var fade = new LinearGradientBrush(new PointF(0, hy0 - 100), new PointF(0, hy0 + 100), r0, r1) { InterpolationColors = new ColorBlend { Colors = new[] { r0, r0, r1, r1 }, Positions = new[] { 0, .5f, .57f, 1 } } }) dentroDe(pele, () => g.FillPath(fade, halo));
                g.FillPath(cor, coco); pintaRosto();
            };

            // A sombrinha no chão, bem leve. Ela assenta o gatinho na tela.
            if (c.Acao != Acao.Mesa && c.Acao != Acao.Caixa && c.Acao != Acao.Espia) using (var sombra = new GraphicsPath())
            {
                var o = Solo((p[0] + p[2]) / 2, 0, 0); float rx = (float)(12 + (Math.Abs(p[2] - p[0]) / 2 + 17) * Math.Abs(cg) * .85 + 8 * Math.Abs(sg)), ry = (float)(18 + 12 * Math.Abs(sg)) * .32f, oy = o.Y + 2 + (float)c.Pulo;
                sombra.AddEllipse(o.X + 3 - rx, oy - ry, 2 * rx, 2 * ry); using (var luz = new PathGradientBrush(sombra) { CenterPoint = new PointF(o.X + 3, oy), InterpolationColors = new ColorBlend { Colors = new[] { Color.FromArgb(0, 0, 0, 0), Color.FromArgb(41, 0, 0, 0), Color.FromArgb(66, 0, 0, 0) }, Positions = new[] { 0, .45f, 1 } } }) g.FillPath(luz, sombra);
            }
            g.FillPath(traco, fora); using (var caneta = new Pen(pelo.Traco, 3.6f) { LineJoin = LineJoin.Round }) foreach (var z in pecas) z.Contorno(g, traco, caneta);
            veste(-1); g.FillPath(cor, pele);
            // De trás para a frente: rabo e patas de longe, corpo com as patas de perto, cabeça. Assim, o corpo esconde a meia e a listra que estão atrás dele.
            // A cabeça vem sempre por cima, até de costas. O corpo por cima dela, com um fio em volta, parecia um esqueleto, e a troca piscava nas voltinhas.
            dentroDe(dentro, () =>
            {
                pintaRabo(); foreach (var z in pernas) if (z.Fundo < 0) meia(z);
                mancha(cor, m => Tubos(m, tronco, 0)); foreach (var z in pernas) if (z.Fundo >= 0) mancha(cor, m => Tubos(m, z.Ossos, 0)); marcas(); foreach (var z in pernas) if (z.Fundo >= 0) meia(z);
            });
            if (!pelo.Marca.IsEmpty || !pelo.Pe.IsEmpty) using (var f = new Pen(pelo.Traco, 1.8f) { LineJoin = LineJoin.Round }) g.DrawPath(f, fio);
            xizinho(); veste(3); veste(0); rosto(); veste(1);
            // De costas, o rabo passa na frente do corpo. Um fio mostra onde ele está; a base continua fundida.
            double fr = dorme > .01 || rol > .01 ? 0 : Cerebro.Suave((-sg - .5) / .3);
            if (fr > .02) dentroDe(pele, () => { mancha(risca, m => Tubos(m, rabo, 1.3 * fr * (c.Veste.Gato == "preto" ? 1 : .6))); mancha(cor, m => { if (c.Veste.Corpo == "") Circulo(m, rabo[0].A, 8.5); Tubos(m, rabo, 0); }); pintaRabo(); if (c.Veste.Corpo == "") xizinho(); });

            if (c.Arranhando) Riscos(g, c, T(8, 0, -14), cg < 0 ? -1 : 1); Soltos(g, c, H(0, 0, 0)); Balao(g, c, H(0, 0, 0));
            foreach (var z in pecas) z.Dispose();
            g.Restore(guarda); Areia(g, c, x, y, e, pelo.Traco, true); g.Restore(corte);
        }
    }
    // Um tubo com o começo reto.
    static void Reto(GraphicsPath m, PointF a, double ra, PointF b, double rb)
    {
        Circulo(m, b, rb); double dx = b.X - a.X, dy = b.Y - a.Y, d = Math.Sqrt(dx * dx + dy * dy); if (d > Math.Abs(ra - rb) + .01) Faixa(m, a, ra, b, rb, Math.Atan2(dy, dx), Math.Acos((ra - rb) / d));
    }
    // A caixinha: o fundo e a areia ficam atrás dele; a parede da frente e a areia que voa, na frente.
    static Color Cor(int x) { return Color.FromArgb(255, Color.FromArgb(x)); }
    static readonly Color CorAreia = Cor(0xecd9ab), CorAreia2 = Cor(0xd3b97f);
    static void Chapa(Graphics g, Color cor, params float[] v)
    {
        var q = new PointF[v.Length / 2]; for (int i = 0; i < q.Length; i++) q[i] = new PointF(v[2 * i], v[2 * i + 1]); using (var b = new SolidBrush(cor)) g.FillPolygon(b, q);
    }
    // A mesinha, embaixo dele.
    static void Movel(Graphics g, Cerebro c, float x, float y, float e, Color traco)
    {
        float k = (float)(e * Cerebro.Suave(c.MesaT) * (1 + .1 * Math.Sin(Math.PI * c.MesaT))); if (k < .01) return;
        var guarda = g.Save(); g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.Half; g.TranslateTransform(x + (float)((c.MesaX - Math.Round(c.X)) * e / c.Escala), y + (float)((c.MesaY - Math.Round(c.Y)) * e / c.Escala)); g.ScaleTransform(k, k);
        float[][] m = { new[] { -34.5f, 6, -27.5f, 6, -28.5f, 21, -33.5f, 21 }, new[] { 27.5f, 6, 34.5f, 6, 33.5f, 21, 28.5f, 21 }, new[] { -41, 2, 41, 2, 41, 7.5f, -41, 7.5f }, new[] { -37f, -7, 37, -7, 41, 3, -41, 3 } };
        using (var f = new Pen(traco, 3.6f) { LineJoin = LineJoin.Round }) foreach (var v in m) { var q = new PointF[4]; for (int i = 0; i < 4; i++) q[i] = new PointF(v[2 * i], v[2 * i + 1]); g.DrawPolygon(f, q); }
        for (int i = 0; i < 4; i++) Chapa(g, Cor(i < 3 ? 0x8a4f27 : 0xc98548), m[i]);
        using (var f = Redonda(Cor(0xe0a468), 1.2f)) { g.DrawLine(f, -33, -4, 20, -4); g.DrawLine(f, -20, -.5f, 34, -.5f); }
        g.Restore(guarda);
    }
    static void Areia(Graphics g, Cerebro c, float x, float y, float e, Color traco, bool frente)
    {
        if (c.Caixa <= 0) return;
        // A janela anda de pixel em pixel. O arredondamento aqui é o mesmo dela: assim, a caixinha não treme enquanto ele anda.
        float k = (float)(e * Cerebro.Suave(c.Caixa) * (1 + .1 * Math.Sin(Math.PI * c.Caixa))); if (k < .01) return;
        var guarda = g.Save(); g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.Half; g.TranslateTransform(x + (float)((c.CaixaX - Math.Round(c.X)) * e / c.Escala), y); g.ScaleTransform(k, k);
        double ox = -c.CaixaLado * 32, n = c.Feito, co = c.Coberto;
        if (!frente)
        {
            using (var f = new Pen(traco, 3.6f) { LineJoin = LineJoin.Round }) g.DrawPolygon(f, new[] { new PointF(-43, -21), new PointF(43, -21), new PointF(45, -3), new PointF(39, 8), new PointF(-39, 8), new PointF(-45, -3) });
            Chapa(g, Cor(0x2f78b7), -43, -21, 43, -21, 45, -3, 39, 8, -39, 8, -45, -3); Chapa(g, CorAreia, -40, -15.5f, 40, -15.5f, 42, 0, -42, 0);
            for (int i = 0; i < 14; i++) Oval(g, CorAreia2, -36 + i * 5.6, -12.5 + i * 7 % 9, 1, .7);
            if (!c.Coco) { if (n > 0) Oval(g, Cor(0xe8c22e), ox, -7.5, 9.5 * Math.Sqrt(n), 4 * Math.Sqrt(n)); }
            else for (int i = 0; i < 3; i++)
            {
                // Três bolinhas, uma de cada vez. Cada uma cai e fica empilhada.
                double q = Math.Min(1, (n - i * .32) / .14); if (q <= 0) continue; double wx = ox + (i == 0 ? -3.6 : i == 1 ? 3.2 : -.2), by = -22 + ((i == 0 ? -7.6 : i == 1 ? -7.2 : -12) + 22) * q * q;
                Oval(g, Cor(0x4a2b18), wx, by, 5, 4.2); Oval(g, Cor(0x80502f), wx, by, 3.9, 3.1); Oval(g, Cor(0xb98556), wx - 1.2, by - 1.2, 1.1, .7);
            }
            if (co > 0) { Oval(g, CorAreia2, ox, -8.5, 12.5 * co, 7.2 * co); Oval(g, CorAreia, ox, -9.3, 11.5 * co, 6.4 * co); }
        }
        else
        {
            Chapa(g, Cor(0x5aa9e6), -44.5f, -3, 44.5f, -3, 38.5f, 7.5f, -38.5f, 7.5f); using (var f = Redonda(Cor(0xa9d6f7), 2)) g.DrawLine(f, -43.5f, -2.6f, 43.5f, -2.6f);
            // A areia que voa quando ele cava e quando cobre.
            if (c.Acao == Acao.Caixa && (c.Etapa == 1 || c.Etapa == 3) && c.T > .3) for (int i = 0; i < 7; i++)
            {
                double f = (c.T * 2.3 + i / 7.0) % 1, s = c.Etapa == 1 ? -c.CaixaLado : c.CaixaLado, gx = s * (24 + (i % 3 * 5 + 5) * f), gy = -8 - (22 + i % 4 * 5) * 4 * f * (1 - f);
                Oval(g, TintaRisco, gx, gy, 2.2, 2); Oval(g, CorAreia, gx, gy, 1.5, 1.3);
            }
        }
        g.Restore(guarda);
    }
    // Os risquinhos do arranhão, em volta do mouse.
    static void Riscos(Graphics g, Cerebro c, PointF a, int d)
    {
        float f = (float)(c.T * 4.2 % 1); int al = (int)(255 * Math.Sin(Math.PI * f));
        for (int z = 0; z < 2; z++) using (var k = Redonda(Color.FromArgb(al, z == 0 ? TintaRisco.Color : Color.White), z == 0 ? 4 : 1.9f))
            for (int i = -1; i <= 1; i++) { float x = a.X + d * (i * 6 + 6), y = a.Y - 16; g.DrawBezier(k, x, y, x - d * 2, y + 6 * f, x - d * 5, y + 12 * f, x - d * 8, y + 17 * f); }
    }
    // Corações do carinho e estrelas da tontura, em volta da cabeça.
    static void Soltos(Graphics g, Cerebro c, PointF t)
    {
        if (c.Amor > .05) for (int i = 0; i < 3; i++)
        {
            double f = (c.Tempo * .55 + i / 3.0) % 1; float x = t.X + (i - 1) * 14 + (float)Math.Sin(f * 6) * 3, y = t.Y - 22 - (float)f * 22, z = 3 + 2 * (float)f;
            using (var p = new GraphicsPath()) { p.AddBezier(x, y + z, x - 2 * z, y - z * .4f, x - z * .9f, y - z * 1.7f, x, y - z * .5f); p.AddBezier(x, y - z * .5f, x + z * .9f, y - z * 1.7f, x + 2 * z, y - z * .4f, x, y + z); p.CloseFigure(); Solto(g, p, Color.FromArgb(255, 111, 145), c.Amor * Math.Sin(Math.PI * f)); }
        }
        if (c.Zonzo > .05) for (int i = 0; i < 3; i++)
        {
            double an = c.Tempo * 5 + i * 2 * Math.PI / 3, x = t.X + Math.Cos(an) * 21, y = t.Y - 25 + Math.Sin(an) * 6; var q = new PointF[10];
            for (int k = 0; k < 10; k++) { double b = k * Math.PI / 5 - Math.PI / 2, z = k % 2 == 1 ? 2.1 : 4.8; q[k] = new PointF((float)(x + Math.Cos(b) * z), (float)(y + Math.Sin(b) * z)); }
            using (var p = new GraphicsPath()) { p.AddPolygon(q); Solto(g, p, Color.FromArgb(255, 212, 77), c.Zonzo); }
        }
    }
    static void Balao(Graphics g, Cerebro c, PointF t)
    {
        if (c.Aviso < .03) return; int a = (int)(255 * Math.Min(1, c.Aviso)); float k = (float)(.7 + .3 * c.Aviso); var guarda = g.Save(); g.TranslateTransform(t.X, t.Y - 32); g.ScaleTransform(k, k);
        using (var p = new GraphicsPath()) using (var letra = new GraphicsPath()) using (var f = new FontFamily("Segoe UI"))
        {
            p.AddArc(-32, -21, 17, 17, 90, 180); p.AddArc(15, -21, 17, 17, 270, 180); p.AddLine(4, -4, 0, 1); p.AddLine(0, 1, -4, -4); p.CloseFigure();
            using (var l = new Pen(Color.FromArgb(a, TintaRisco.Color), 2.4f) { LineJoin = LineJoin.Round }) g.DrawPath(l, p); using (var b = new SolidBrush(Color.FromArgb(a, Color.White))) g.FillPath(b, p);
            letra.AddString("versão nova", f, (int)FontStyle.Bold, 9.5f, PointF.Empty, StringFormat.GenericTypographic); var r = letra.GetBounds();
            g.TranslateTransform(-r.X - r.Width / 2, -12.5f - r.Y - r.Height / 2); using (var b = new SolidBrush(Color.FromArgb(a, 31, 111, 196))) g.FillPath(b, letra);
        }
        g.Restore(guarda);
    }
    static void Solto(Graphics g, GraphicsPath p, Color cor, double alfa)
    {
        int a = (int)(255 * Math.Max(0, Math.Min(1, alfa)));
        using (var f = new Pen(Color.FromArgb(a, TintaRisco.Color), 2) { LineJoin = LineJoin.Round }) g.DrawPath(f, p); using (var b = new SolidBrush(Color.FromArgb(a, cor))) g.FillPath(b, p);
    }
    static readonly double[] Listras = { .22, .55, .9 }, ListrasSentado = { .22, .76, 1.3 };
    static void Tubo(GraphicsPath m, PointF a, double ra, PointF b, double rb)
    {
        Circulo(m, a, ra); Circulo(m, b, rb); double dx = b.X - a.X, dy = b.Y - a.Y, d = Math.Sqrt(dx * dx + dy * dy); if (d > Math.Abs(ra - rb) + .01) Faixa(m, a, ra, b, rb, Math.Atan2(dy, dx), Math.Acos((ra - rb) / d));
    }

    // Casco: o contorno que abraça todos os pontos.
    static PointF[] Casco(List<PointF> l)
    {
        l.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Y.CompareTo(b.Y)); var tudo = new List<PointF>();
        for (int v = 0; v < 2; v++)
        {
            var h = new List<PointF>();
            foreach (var q in l) { while (h.Count > 1 && Cruz(h[h.Count - 2], h[h.Count - 1], q) <= 0) h.RemoveAt(h.Count - 1); h.Add(q); }
            h.RemoveAt(h.Count - 1); tudo.AddRange(h); l.Reverse();
        }
        return tudo.ToArray();
    }
    static float Cruz(PointF a, PointF b, PointF q) { return (b.X - a.X) * (q.Y - a.Y) - (b.Y - a.Y) * (q.X - a.X); }

    // Os adereços, presos aos ossos. Camadas: -1 atrás do corpo, 3 sobre o corpo e sob as patas da frente, 0 sobre o corpo, 2 atrás da cabeça, 1 sobre a cabeça. T e H dão o ponto na tela a partir do corpo e da cabeça; V e VC dizem quanto uma direção do corpo e da cabeça aponta para quem olha.
    static List<Forma> Vestir(Cerebro c, double[] p, double resp, Func<double, double, double, PointF> T, Func<double, double, double, PointF> H, Func<double, double, double, double> V, Func<double, double, double, double> VC)
    {
        var l = new List<Forma>(); var v = c.Veste; var cor = Veste.Cores[v.Cor];
        Func<int, int, Forma> nova = (camada, tom) => { var f = new Forma { Camada = camada, Cor = cor[tom] }; l.Add(f); return f; };
        double vento = Math.Min(1, c.Vel / Math.Max(.1, c.Escala) / 420), bal = Math.Sin(c.Tempo * 3) * .6 + Math.Sin(c.Fase * 4 * Math.PI) * 1.5 * Math.Min(1, vento * 3), xf = p[2], xu = p[3] + resp;
        if (v.Corpo != "")
        {
            // Saia: um cone entre dois anéis em volta do tronco, com babado na barra.
            double df = p[0] - p[2], du = p[1] - p[3], dd = Math.Sqrt(df * df + du * du), af = df / dd, au = du / dd;
            Func<double, double, int, List<PointF>> anel = (k, raio, n) =>
            {
                var q = new List<PointF>();
                for (int i = 0; i < n; i++) { double a = i * 2 * Math.PI / n, b = Math.Cos(a) * raio; q.Add(T(xf + df * k - au * b, Math.Sin(a) * raio, Math.Max(2, xu + du * k + af * b))); }
                return q;
            };
            var cinto = anel(.52, 13.6, 16); double k1 = 1 + (5 + 3 * c.Sentar) / dd, r1 = 17 + 7 * c.Sentar; var barra = anel(k1, r1 + bal * .4, 14);
            // A saia fica no quadril, atrás das patas da frente. O corpete do vestido vira manga no ombro.
            if (v.Corpo == "vestido") { var f = nova(3, 0); var a = T(xf + 1, 0, xu + 1); Bola(f, a, 13.6); Liga(f, a, 13.6, T(xf + df * .6, 0, xu + du * .6), 14); }
            var babado = nova(3, 1); foreach (var q in barra) Bola(babado, q, 4.2);
            var todos = new List<PointF>(cinto); todos.AddRange(barra); Ponta(nova(3, 0), Casco(todos));
            // Uma conta aparece quando o pedaço da saia embaixo dela olha para quem vê. De costas, a própria saia esconde a cintura.
            var conta = nova(3, 2); double eixo = V(af, 0, au) * (r1 - 13.6) / (dd * (k1 - .52));
            for (int i = 0; i < 16; i++) { double a = i * Math.PI / 8; if (V(-au * Math.Cos(a), Math.Sin(a), af * Math.Cos(a)) > eixo + .02) Bola(conta, cinto[i], 1.7); }
        }
        if (v.Pescoco != "")
        {
            // O pescoço: eixo do peito para a cabeça. O nó fica na frente dele.
            bool grosso = v.Pescoco == "cachecol"; double nf = p[4], nu = p[5], nd = Math.Sqrt(nf * nf + nu * nu), af = nf / nd, au = nu / nd, sobe = grosso ? .06 : .2, kf = xf + nf * sobe, ku = xu + nu * sobe, w = grosso ? 5.4 : 1.5;
            var volta = nova(0, 0); PointF ant = PointF.Empty; bool antes = false;
            for (int i = 0; i <= 20; i++)
            {
                double a = i * Math.PI / 10, b = Math.Cos(a), m = Math.Sin(a); var q = T(kf + au * b * 12.6, m * 12.6, ku - af * b * 12.6); bool ve = V(au * b, m, -af * b) > -.25;
                if (ve && antes) { Bola(volta, ant, w); Liga(volta, ant, w, q, w); }
                ant = q; antes = ve;
            }
            double frente = V(1, 0, 0);
            if (grosso)
            {
                // O nó fica preso na frente do pescoço e vira junto com o corpo. As duas pontas caem no peito.
                // Correndo, cada ponta voa para trás pelo seu lado: assim, sempre há uma à vista.
                double sopra = Math.Min(1, vento * 1.7); Func<double, double, double> mix = (a, b) => a + (b - a) * sopra;
                for (int s = -1; s <= 1; s += 2)
                {
                    int n = s > 0 ? 4 : 3, cam = V(1 - sopra, s * (.25 + .75 * sopra), 0) > 0 ? 0 : -1; var pt = new PointF[n + 1];
                    for (int i = 0; i <= n; i++) pt[i] = T(kf + mix(12.8 + i * .4, 10 - 7.5 * i) - (i > 1 ? bal * .3 : 0), s * mix(1.5 + 1.9 * i, Math.Min(13.5, 5 + 6 * i)) + (i > 1 ? bal * .3 : 0), Math.Max(4, ku - 4 - mix(5.2 * i, .9 * i - sopra * bal * .4 * i)));
                    var cai = nova(cam, 0); for (int i = 0; i < n; i++) { Bola(cai, pt[i], 3.6); Liga(cai, pt[i], 3.6, pt[i + 1], 4); }
                    var fim = nova(cam, 2); Bola(fim, pt[n], 4); Liga(fim, pt[n], 4, new PointF((pt[n].X + pt[n - 1].X) / 2, (pt[n].Y + pt[n - 1].Y) / 2), 3.9);
                }
                Bola(nova(frente > -.12 ? 0 : -1, 1), T(kf + 12.8, 0, ku - 4), 4.9);
            }
            else
            {
                // De perfil, a peça sai para a frente do peito. Deitado, ela encolhe até sumir embaixo dele.
                double k = 1 - Cerebro.Suave((c.Deitado - .1) / .5), of = xf + 11.5 + 5.5 * (1 - Math.Min(1, Math.Abs(frente) * 1.6)), ou = xu - 5; int camada = frente > -.12 ? 0 : -1;
                if (k > .03)
                {
                    var no = T(of, 0, ou);
                    if (v.Pescoco == "borboleta") { for (int s = -1; s <= 1; s += 2) Liga(nova(V(1, s * .6, 0) > 0 ? 0 : -1, 0), no, 1.6 * k, T(of - 1, s * 8.5 * k, ou + bal * .3), 4.8 * k); Bola(nova(camada, 1), no, 2.7 * k); }
                    else
                    {
                        var f = nova(camada, 0); var m = T(of + (1.5 - vento * 6) * k, bal * .4, ou - (11 - vento * 4) * k); Liga(f, no, 1.9 * k, m, 3.9 * k);
                        Liga(f, m, 3.9 * k, T(of + (1 - vento * 10) * k, bal * .8, Math.Max(3, ou - (16 - vento * 6) * k)), .8 * k); Bola(nova(camada, 1), no, 3 * k);
                    }
                }
            }
        }
        if (v.Cabeca != "")
        {
            // Lacinho: preso ao lado da orelha. Cada pedaço passa para trás da cabeça na sua vez, quando chega na beira dela.
            PointF no = H(5, 9.5, 19); Func<double, double, double, int> cam = (a, b, d) => VC(a, b, d) > 0 ? 1 : 2;
            Liga(nova(cam(9.5, 2.5, 23), 0), no, 1.4, H(9.5, 2.5, 23), 4.7); Liga(nova(cam(0, 17, 16.5), 0), no, 1.4, H(0, 17, 16.5), 4.7); Bola(nova(cam(5, 9.5, 19), 1), no, 2.8);
        }
        return l;
    }

    // Prende o papel do desenho a um plano da cabeça.
    static void Preso(Graphics g, PointF i, PointF j, PointF o) { using (var m = new Matrix(i.X, i.Y, j.X, j.Y, o.X, o.Y)) g.MultiplyTransform(m); }
}
