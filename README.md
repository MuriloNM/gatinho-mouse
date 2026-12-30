# Gatinho do mouse

Um gatinho que segue o seu mouse no Windows. São cinco: Pretinho, Branco, Cinza, Laranja e Siamês.

![Os cinco gatinhos](turma.png)

## Instalar

1. Baixe o `gatinho.zip` em [Releases](../../releases/latest).
2. Clique com o botão direito no arquivo e escolha **Extrair tudo**.
3. Abra o `gatinho.exe`. Não há mais nada para instalar.

O programa não tem assinatura paga. Por isso, o Windows ou o seu antivírus pode avisar ou bloquear. Só abra se você confia em quem mandou.
Se preferir, compile você mesmo (veja abaixo).

## Instalar com o Claude

Cole no Claude Code (ou em outro agente que mexa no seu PC):

> Instale o gatinho do mouse no meu Windows: https://github.com/MuriloNM/gatinho-mouse. Leia o arquivo AGENTS.md de lá e siga o passo a passo. No fim, abra a página de boas-vindas e me explique como mudar tudo no ícone ao lado do relógio.

**Agente:** o passo a passo está em [AGENTS.md](AGENTS.md).

## Usar

Na primeira vez, o gatinho abre a [página de boas-vindas](https://murilonm.github.io/gatinho-mouse/), com as roupinhas e as brincadeiras. Para rever, escolha **Como brincar** no menu dele.


Clique com o botão direito no gatinho perto do relógio do Windows. Ali você escolhe:

- **Gatinho**, **Pescoço**, **Cabeça**, **Corpo** e **Cor**: qual deles e o que ele veste.
- **Onde aparece**: em todo lugar, só nos programas da lista ou em todos, menos os da lista.
- **Tamanho**.
- **Derrubar a setinha**: de vez em quando ou nunca.
- **Como brincar** e **Fechar**.

Para abrir junto com o Windows, aperte `Win + R`, digite `shell:startup` e ponha ali um atalho do `gatinho.exe`.
Para remover, feche o gatinho e apague a pasta.

## Atualizar

Quando sai versão nova, ele mostra um balãozinho, e o ícone ganha um ponto azul. Clique com o botão direito no ícone e escolha **Baixar a versão**.
Depois, feche o gatinho e troque o `gatinho.exe` antigo pelo novo. As suas escolhas continuam. As versões 1.0 a 1.2 ainda não avisam.

## Brincar

- **Clique** perto dele: ele dá um tapinha onde a seta está. Com vários cliques seguidos, ele fica em pé e dá vários.
- **Arraste um arquivo ou uma janela**: ele empurra e, às vezes, puxa.
- **Mexa o mouse**: às vezes ele persegue a seta como se fosse um laser.
- **Deixe ele dormir**: às vezes ele amassa pãozinho antes. Depois de um tempo, ele acorda e vai à caixinha de areia.
- **Pare o mouse** por uns segundos: às vezes ele dá voltas em torno da seta, prepara um ataque e pula em cima.
- **Com o mouse parado**, às vezes ele corre atrás do próprio rabo ou some e espia pela beira de baixo da tela.
- **Gire o mouse** rápido em volta dele: ele fica tonto.
- **Passe o mouse devagar** na cabeça dele: ele ganha carinho.
- **Mexa o mouse perto das patas** dele: ele deita, agarra, dá coelhadinha e arranha.
- **Deixe o mouse parado** por uns 15 segundos: às vezes ele sobe numa mesinha e empurra a seta até ela cair. Mexeu o mouse, ele para.

## O que ele lê

Ele lê a posição, a seta e os botões do mouse e os nomes dos programas abertos, para saber onde aparecer. Ele não lê o teclado.
Ele move a seta só na brincadeira da mesa. Para desligar, escolha **Nunca** em **Derrubar a setinha**, no menu.
Ele usa a internet só para ver aqui se saiu versão nova: ao abrir e uma vez por dia. Ele não manda as suas escolhas e não baixa nada sozinho.
Ele grava um arquivo só, `gatinho.txt`, com as suas escolhas.

## Compilar

O Windows já traz o compilador. Baixe o código e rode:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File compilar.ps1
```

O programa sai em `bin\gatinho.exe`.
