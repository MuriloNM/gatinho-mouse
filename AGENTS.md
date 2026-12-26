# Para o Claude ou outro agente que instala o gatinho

Siga esta ordem no Windows do usuário:

1. Baixe https://github.com/MuriloNM/gatinho-mouse/releases/latest/download/gatinho.zip e extraia numa pasta do usuário que não seja temporária.
2. Se o usuário já disse qual gatinho ou roupinha quer, grave o `gatinho.txt` antes de abrir (veja abaixo). Se não disse, não precisa perguntar.
3. Abra o `gatinho.exe`. Se o Windows ou o antivírus bloquear, pare e avise o usuário. Não contorne o bloqueio e não mude a proteção.
4. Na primeira vez, o programa abre sozinho a página de boas-vindas no navegador. Se ela não abrir, abra você: https://murilonm.github.io/gatinho-mouse/?instalado
5. Pergunte se ele quer que o gatinho abra junto com o Windows. Só com o sim, crie um atalho do `gatinho.exe` na pasta `shell:startup`.
6. Explique ao usuário, em poucas linhas e na língua dele:
   - Tudo pode mudar a qualquer hora no ícone do gatinho, ao lado do relógio: clique nele com o botão direito. Se o ícone não aparece, ele está na setinha `^`.
   - No menu ficam o gatinho, as roupinhas, a cor, o tamanho, onde ele aparece, "Como brincar" e "Fechar".
   - A página que abriu mostra as brincadeiras: tapinha, carinho, tontura, ataque e outras.

## gatinho.txt

Fica ao lado do `gatinho.exe`, uma escolha por linha. Todas são opcionais. Feche o gatinho antes de mudar o arquivo à mão.

```
gatinho=laranja
pescoco=cachecol
cabeca=laco
corpo=saia
cor=azul
tamanho=0.85
onde=tudo
```

- `gatinho`: preto, branco, cinza, laranja ou siames.
- `pescoco`: cachecol, gravata, borboleta ou vazio. `cabeca`: laco ou vazio. `corpo`: vestido, saia ou vazio.
- `cor`: vermelho, rosa, azul, amarelo, verde ou roxo.
- `tamanho`: 0.6 (pequeno), 0.85 (médio) ou 1.25 (grande).
- `onde`: tudo, so (só nos programas da lista) ou menos (em todos, menos os da lista). A lista é `programas=chrome;excel`.

## Atualizar

Feche o gatinho com `gatinho.exe fechar`, troque só o `gatinho.exe` e abra de novo. Não apague o `gatinho.txt`: ele guarda as escolhas.
