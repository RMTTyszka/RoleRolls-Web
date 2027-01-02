# RoleRolls — Livro de Regras do Sistema Base

## Como usar este livro

O `RoleRolls` é um sistema de RPG. Cada campanha define seus nomes, listas e
fórmulas, e este livro traz as regras comuns a todas elas: como usar a ficha,
fazer testes, combater, sofrer dano e evoluir uma criatura.

Os exemplos usam o Land of Heroes, a campanha padrão.

## 1. A estrutura do jogo

O RoleRolls oferece:

- atributos, perícias e especialidades para representar capacidades;
- defesas, vitalidades e condições para representar proteção e estado;
- testes de d20 resolvidos por complexidade, dificuldade e sucessos;
- ataque básico, Esquiva, bloqueio, dano e desgaste;
- fórmulas para calcular os valores da ficha.

A campanha define os atributos, as perícias, as especialidades, as defesas, as
vitalidades, as condições e as fórmulas.

### Exemplo: Land of Heroes

O Land of Heroes usa os atributos Agilidade, Carisma, Inteligência, Intuição,
Força e Vigor. Suas vitalidades são Vida, Moral e Mana; sua defesa principal é
Esquiva.

## 2. A ficha da criatura

### Atributos

Um atributo representa uma capacidade ampla. Ele fornece a base de uma
especialidade ligada a ele e pode participar de fórmulas de defesa e
vitalidade.

O RoleRolls limita os pontos de um atributo por nível:

```text
3 + piso(nível / 6)
```

Portanto, o teto é `3` nos níveis 1–5, `4` nos níveis 6–11, `5` nos níveis
12–17 e `6` nos níveis 18–20. O sistema recomenda começar com `2` pontos por
atributo. A campanha, porém, define o total de pontos, o mínimo e outras regras
de criação.

Nos níveis 6, 12 e 18, a criatura ganha `2` pontos de atributo para distribuir,
sem passar do teto.

No Land of Heroes, por exemplo, a personagem distribui exatamente `12` pontos
entre seis atributos, com mínimo `1` e máximo `3` no nível 1. Consulte o
[Livro de Campanha do Land of Heroes](land-of-heroes/livro-de-regras.md) para
as regras completas dessa campanha.

### Perícias e especialidades

Uma perícia reúne uma área de competência. Suas especialidades descrevem as
ações concretas que a criatura realiza dentro dessa área.

O valor de uma especialidade é:

```text
atributo ligado + pontos da especialidade + bônus aplicáveis
```

No Land of Heroes, Combate é uma perícia. Arma Corpo a Corpo Média, Evasão e
Concentração são especialidades de Combate. Evasão usa Agilidade como atributo
ligado.

Uma personagem de nível 3 com Agilidade `3` e Evasão `2` possui total de Evasão `5` antes
de bônus de equipamento e condições.

### Teste direto de perícia

Você também pode testar a perícia em si, sem especialidade. A rolagem usa só o
atributo e os bônus:

- se a perícia tem um atributo ligado, use esse atributo;
- se não tem, escolha o atributo na hora do teste.

### Bônus de raça e de arquétipo

Os bônus de raça e de arquétipo valem só no teste direto do atributo ou da
perícia. Eles não entram nas especialidades, como ataque e Evasão.

### Defesas

Uma defesa é o valor que uma ação ofensiva precisa alcançar ou superar. A
campanha calcula esse valor por fórmula.

No Land of Heroes:

```text
Esquiva = 10 + Evasão + bônus de defesa da armadura + bônus de nível da armadura
```

Esquiva é a defesa; Evasão é a especialidade de Combate usada em seu cálculo.

Uma criatura com Evasão `5`, armadura leve (`+2`) e item de nível `0` possui
Esquiva estática `17`. Esse valor é usado quando a campanha resolve uma Defesa
estática, como em ataques feitos por um jogador contra uma criatura controlada
pelo mestre.

### Vitalidades

Vitalidades armazenam recursos que absorvem desgaste, dano ou consumo. Cada
vitalidade possui uma fórmula de máximo, um valor atual e pode expor condições
quando cruza limites.

No Land of Heroes:

```text
Vida = 4 × Vigor + 3 × Nível + Crescimento
Moral = 4 × Intuição + 3 × Nível + Crescimento + 2 × Grau
Mana = 2 + nível / 6
```

Uma criatura de nível 1 com Vigor `3` e Intuição `3` possui Vida `16`, Moral
`18` e Mana `2`.

### Condições

Condições expressam o estado atual de uma criatura. A campanha pode associar
uma condição à faixa crítica de `30%` de uma vitalidade e outra ao valor `0`.

No Land of Heroes:

- Moral em 30% ou menos expõe Abalado;
- Moral em 0 expõe Sangrando e Abalado;
- Vida em 30% ou menos expõe Debilitado.

## 3. Progressão

A criatura sobe um nível por vez, até o nível 20. Os pontos atuais de cada
vitalidade sobem junto com o máximo, e o dano já sofrido continua.

### Grau, crescimento e arredondamento

Grau e Crescimento são valores que vêm do nível; o jogador não distribui pontos
neles. Cada campanha diz se os usa e em quais fórmulas.

| Valor derivado | Fórmula |
|---|---|
| Grau | `1 + piso((nível - 1) / 2)` |
| Crescimento | `Grau × Grau` |

`piso` significa arredondar para baixo. No nível 1, Grau é `1` e Crescimento
é `1`.

O resultado de toda fórmula é arredondado para baixo, só no final. Não
arredonde cada parte separadamente.
Por exemplo, `5 / 2` resulta em `2` e `-6 / 5` resulta em `-2`.

### Pontos de especialidade

Cada perícia dá pontos para distribuir entre suas próprias especialidades. A
quantidade é um terço do número de especialidades dela, arredondado para cima.
Você recebe essa quantidade no nível 1 e de novo nos níveis 3, 9 e 15.

| Nível | Limite de uma especialidade |
|---|---|
| 1 e 2 | `1` |
| 3 a 8 | `2` |
| 9 a 14 | `3` |
| 15 a 20 | `4` |

### Exemplo: Land of Heroes

Percepção possui quatro especialidades e dá dois pontos de cada vez. No nível 1,
uma personagem pode ter Observar `1` e Ouvir `1`. No nível 3, ela recebe mais
dois pontos em Percepção e o limite passa a ser dois: Observar `2` e Ouvir `2`,
ou um ponto em cada uma das quatro.

Combate possui onze especialidades e dá quatro pontos de cada vez. Os pontos de
Combate fortalecem somente especialidades de Combate.

## 4. Testes

Todo teste segue seis passos:

1. escolher a característica que representa a ação;
2. determinar a quantidade de d20 e os bônus aplicáveis;
3. definir a Complexidade de cada dado;
4. definir a Dificuldade do teste completo;
5. rolar os dados e contar sucessos;
6. aplicar o efeito definido pela regra que iniciou o teste.

### Complexidade e Dificuldade

Complexidade é o resultado que cada dado precisa alcançar para gerar um
sucesso. Dificuldade é a quantidade de sucessos exigida pelo teste completo.

Cada resultado final igual ou maior que a Complexidade gera um sucesso. O teste
é bem-sucedido quando o total de sucessos alcança a Dificuldade.

```text
sucessos de resolução = total de sucessos / Dificuldade
```

### Exemplo: teste de especialidade

Uma exploradora usa uma especialidade com total `5` para procurar uma passagem.
O mestre define Complexidade `14` e Dificuldade `2`. Ela rola cinco d20 e obtém
`10`, `14`, `17`, `7` e `20`.

Os resultados `14`, `17` e `20` geram três sucessos. Como a ação exigia dois,
ela é bem-sucedida. A regra da cena pode usar o terceiro sucesso para aumentar
a qualidade da descoberta.

### Testes de poderes

Quando um poder produz uma quantidade, como biscoitos ou turnos, cada sucesso
do teste dá um.

- **Poder sem alvo:** antes de rolar, o jogador escolhe a Complexidade. Quanto
  mais alta, melhor a qualidade do que o poder produz.
- **Poder com alvo:** a Complexidade é a Defesa do alvo.

### Modificadores de rolagem

Estados de rolagem usam um grau em algarismo romano: `I` corresponde a um,
`II` a dois e assim por diante. Vantagem e Sorte podem ser negativas, e o grau
leva o sinal de menos, como em Vantagem `−I`.

A Vantagem muda dados depois da rolagem, já com a Sorte aplicada. O grau diz em
quantos dados:

- **Vantagem:** quem a tem escolhe os dados, e cada um recebe `+1`.
- **Vantagem negativa:** o adversário de quem a tem escolhe os dados, e cada um
  recebe `−1`. Em um teste sem adversário, o mestre escolhe.

Ela vale em toda rolagem. Cada Vantagem, positiva ou negativa, muda um dado uma
vez; se o grau for maior que o número de dados, vale em todos.

Vantagens de fontes diferentes se juntam numa só: some os graus, contando o
sinal. Por exemplo, IV com `−I` vira III.

No ataque, os dois lados entram na mesma conta, e só um deles escolhe dados: a
Vantagem de um lado desconta da Vantagem do outro, e a Vantagem negativa de um
lado soma na Vantagem do outro. Por exemplo, se o alvo tem Vantagem de Esquiva
IV, uma Vantagem de Acerto I do atacante o deixa com `3` dados, e uma Vantagem
de Acerto `−I` o deixa com `5`.

A Sorte rerrola a quantidade de dados indicada pelo grau. Positiva, rerrola os
menores resultados e conserva o maior de cada par; negativa, rerrola os maiores
e conserva o menor.

A Sorte soma e subtrai como a Vantagem: os graus de fontes diferentes se somam,
contando o sinal, e no ataque os dois lados entram na mesma conta. Por exemplo,
Sorte I com Sorte `−I` se anulam.

Bônus `+N` soma `N` ao resultado de cada dado. Penalidade `-N` subtrai `N`.

Um modificador de **Acerto** vale para rolagens de ataque; um de **Esquiva**,
para rolagens de defesa. Uma habilidade pode indicar outra rolagem. Em todos os
testes, resultado alto é bom.

Um resultado natural `20` que alcança a Complexidade é crítico. Um resultado
natural `1` que fica abaixo da Complexidade é falha crítica.

## 5. Ataque básico

O ataque básico resolve um ataque armado iniciado por um jogador. Ele usa a
arma equipada, a categoria da arma, a especialidade ofensiva definida pela
campanha, a Defesa do alvo, o bloqueio, o dano e as vitalidades.

### Turnos e rodadas

Um **turno** é a oportunidade individual de uma criatura agir. No início do
seu turno, ela recupera as ações descritas neste livro.

Uma **rodada** é um ciclo completo de iniciativa: começa com a primeira
criatura na ordem e termina quando cada criatura participante teve um turno.
A iniciativa determina essa ordem. Se uma criatura for derrotada antes de seu
turno, ela não age.

### Iniciativa

Cada campanha diz qual característica da ficha define a iniciativa.

Cada criatura rola `1` d20 mais um d20 por ponto dessa característica, contando
os bônus, com no mínimo `1` dado. Só o maior resultado vale.

Age primeiro quem tirou mais. No empate, age primeiro quem tem o maior valor na
característica. Se o empate continuar, só as criaturas empatadas rolam de novo,
com os mesmos dados, apenas para decidir a ordem entre elas.

Cada cena tem uma única ordem de iniciativa. Ela pode ser rolada para todos, e
uma criatura que chega depois rola sozinha e entra na ordem.

### Procedimento

1. escolha a arma e a Defesa do alvo;
2. obtenha a especialidade ofensiva da categoria e do alcance da arma (corpo a
   corpo ou à distância);
3. role um d20 para cada ponto do total ofensivo;
4. some o bônus ofensivo a cada dado;
5. cada dado igual ou maior que a Defesa do alvo gera um sucesso;
6. calcule o excesso de cada sucesso;
7. agrupe excessos pela dificuldade da empunhadura para formar acertos;
8. aplique dano, bloqueio e vitalidades para cada acerto.

O bônus ofensivo é:

```text
total da especialidade ofensiva
+ bônus de Acerto da empunhadura
+ Bônus de Acerto
+ diferença de nível entre atacante e alvo
+ bônus de nível da arma
```

O bônus de nível da arma é o nível do item dividido por `2`.

O excesso de um sucesso é:

```text
resultado final do dado − Defesa do alvo
```

### Empunhaduras de arma

A empunhadura depende das armas nas mãos principal e secundária. Se a arma
indicar uma empunhadura, vale a dela. Caso contrário, arma leve e arma média são
usadas com uma mão, e arma pesada com duas.

Se você tem arma em apenas uma das mãos, essa mão é a principal.

Desarmado, escolha a cada ataque se luta como arma leve, média ou pesada. A
escolha define a empunhadura, a especialidade usada para acertar e a Sorte,
positiva ou negativa, contra a armadura do alvo.

| Empunhadura | Bônus de Acerto | Bônus fixo por acerto | Bônus por nível do atacante | Sucessos por acerto |
|---|---:|---:|---:|---:|
| Arma leve, uma mão | +1 | 0 | 3 | 1 |
| Arma média, uma mão | +0 | 0 | 5 | 2 |
| Arma pesada, duas mãos | -1 | 2 | 8 | 3 |
| Duas armas leves | -1 | 0 | 3 | 1 |
| Duas armas médias | -1 | 0 | 4 | 2 |

<!--
GripTypes ocultos temporariamente na apresentação do livro. Preserve estes
valores para reativação; o enum, os cálculos e os itens existentes não mudam.
Cada categoria de escudo usa a empunhadura equivalente.

| Empunhadura efetiva | Bônus de Acerto | Bônus fixo por acerto | Bônus por nível do atacante | Sucessos por acerto |
|---|---:|---:|---:|---:|
| Arma pesada, uma mão | -1 | 0 | 8 | 3 |
| Arma média, duas mãos | +2 | 8 | 5 | 3 |
| Escudo leve | +0 | 4 | 0 | 1 |
| Escudo médio | +1 | 8 | 0 | 2 |
| Escudo pesado | +3 | 12 | 0 | 3 |
-->

Os excessos são ordenados do maior para o menor. Cada grupo completo forma um
acerto; excessos fora de um grupo completo não formam acerto.

### Escudos

| Escudo | Efeito |
| --- | --- |
| Pequeno | Vantagem de Esquiva I. |
| Grande | Vantagem de Esquiva IV; Vantagem de Acerto −I nos ataques feitos com a arma da outra mão. |

A Vantagem de Esquiva do escudo vale também contra ataque especial que mira a
Esquiva: quem usa o escudo escolhe os dados do atacante, e cada um recebe `−1`.

### Dano e bloqueio

O bônus de dano por acerto é:

```text
bônus de dano por acerto = bônus fixo da empunhadura
  + (bônus da empunhadura por nível × nível do atacante)
```

Para cada acerto:

```text
dano = máximo(
  soma dos excessos do grupo
  + bônus de dano por acerto
  − bloqueio do alvo,
  1
)
```

Cada acerto causa no mínimo `1` ponto de dano depois de aplicar o bloqueio.

O bloqueio soma a proteção da armadura a uma característica escolhida pela
campanha. No Land of Heroes, é o Vigor.

| Armadura | Bônus de Esquiva | Bloqueio-base | Bloqueio por nível |
|---|---:|---:|---:|
| Nenhuma | +0 | 0 | 0 |
| Leve | +2 | 2 | 1 |
| Média | +1 | 4 | 2 |
| Pesada | -1 | 4 | 3 |

O nível desta fórmula é o do defensor:

```text
bloqueio = bloqueio-base
  + (bloqueio por nível × nível do defensor)
  + característica de bloqueio da campanha
```

### Sorte por arma e armadura

No ataque básico e na Esquiva, a arma do atacante pode ganhar Sorte, positiva
ou negativa, conforme a armadura do defensor. Vale o peso da arma, não a
empunhadura. Escudos não mudam a Sorte.

| Arma | Armadura leve | Armadura média | Armadura pesada | Sem armadura |
|---|---|---|---|---|
| Leve | Sorte I | Neutro | Sorte −I | Neutro |
| Média | Neutro | Sorte I | Neutro | Neutro |
| Pesada | Sorte −I | Neutro | Sorte I | Neutro |
| Escudo | Neutro | Neutro | Neutro | Neutro |

### Exemplo: ataque com arma média

Uma guerreira de nível 1 possui Arma Corpo a Corpo Média `4` e usa arma média. O alvo
tem Esquiva `17`, Vigor `2` e armadura leve. Nenhum dos lados possui bônus de
nível ou bônus.

A arma média é usada com uma mão: bônus de
Acerto `+0`, bônus fixo `0`, bônus por nível `5` e dois sucessos por acerto.
O bônus ofensivo é `4`. A guerreira rola quatro dados: `15`, `13`, `9` e `4`.
Os totais são `19`, `17`, `13` e `8`. Os dois primeiros dados geram sucessos
com excessos `2` e `0`.

A empunhadura agrupa os dois excessos em um acerto. Seu bônus de dano por
acerto é `5`. O bloqueio do alvo é `2 + (1 × 1)` da armadura leve mais `2` de
Vigor, total `5`.

```text
dano = máximo(2 + 0 + 5 − 5, 1) = 2
```

## 6. Manobras de combate

Manobras são escolhas de combate. Uma manobra **instantânea** modifica o
próximo ataque básico dentro da Ação de Ataque. Uma manobra de **Ação Total** é
a única ação do turno. Os modificadores seguem a seção anterior.

O que uma manobra instantânea muda na Esquiva vale até a sua próxima ação. A
Defesa Total dura o turno inteiro e vale também nos contra-ataques e ataques
extras.

A Vantagem de Esquiva das manobras vale também contra ataque especial que mira a
Esquiva: o alvo escolhe os dados do atacante, e cada um recebe `−1`.

Quem ataca uma criatura sob esses efeitos faz assim:

- **Vantagem de Esquiva no alvo:** depois da sua rolagem, o alvo escolhe um dado
  seu por grau, e cada um recebe `−1`.
- **Vantagem negativa de Esquiva no alvo:** depois da sua rolagem, você escolhe
  um dado seu por grau, e cada um recebe `+1`.
- **Bônus ou Penalidade de Esquiva no alvo:** soma ou subtrai da Defesa dele.

| Manobra | Ação e duração | Efeito |
| --- | --- | --- |
| Tiro Livre | Ação de Ataque; instantânea | Só com arma à distância. Vantagem de Acerto II. |
| Ataque Completo | Ação de Ataque; instantânea | Vantagem de Acerto I; Vantagem de Esquiva −I; Penalidade de Esquiva `-1`. |
| Ataque Parcial | Ação de Ataque; instantânea | Vantagem de Acerto −I. |
| Ataque Cauteloso | Ação de Ataque; instantânea | Vantagem de Acerto −I; Vantagem de Esquiva I. |
| Ataque Auxiliar | Ação de Ataque; instantânea | Usuário: Vantagem de Acerto −III. Alvo: Vantagem de Esquiva II. |
| Defesa Total | Ação Total; 1 turno | Vantagem de Acerto −III; Vantagem de Esquiva II; Bônus de Esquiva `+2`. |
| Cobrir Aliado | Ação de Ataque; instantânea | Usuário: Vantagem de Acerto −I. Alvo: Vantagem de Esquiva I. |
| Cobertura Total de Aliado | Ação de Ataque; instantânea | Usuário: Vantagem de Acerto −III. Alvo: Vantagem de Esquiva II. |

Exemplo: com Ataque Cauteloso, o adversário escolhe um dado do seu ataque, que
recebe `−1`. Até a sua próxima ação, quando você rolar Esquiva, escolha um dado:
ele recebe `+1`. Com Defesa Total, também aplica Bônus de Esquiva `+2` a cada
dado de Esquiva.

## 7. Esquiva rolada pelo defensor

Quando um personagem de jogador recebe um ataque básico, é o jogador quem rola.
O atacante não rola nada: usa valores fixos.

### Procedimento

1. obtenha a arma e a especialidade ofensiva do atacante;
2. calcule quantos dados o atacante rolaria em um ataque básico;
3. calcule a Dificuldade de Esquiva;
4. o defensor rola essa quantidade de d20 de Esquiva;
5. some o bônus de Esquiva a cada dado;
6. aplique as Vantagens, positivas e negativas, nos dados escolhidos;
7. transforme resultados que falharam em excessos;
8. agrupe excessos pela dificuldade da empunhadura;
9. aplique dano, bloqueio e vitalidades para cada acerto.

```text
dados-base de Esquiva = total da especialidade ofensiva do atacante

Dificuldade de Esquiva = 10 + bônus ofensivo do atacante

bônus de Esquiva = total da especialidade defensiva
  + bônus da armadura
  + nível do peitoral / 2
  + Bônus de Esquiva
  − 1

resultado de Esquiva = d20 + bônus de Esquiva
```

O peitoral é o item que fornece o bônus de nível de Esquiva. A armadura não
dá Sorte, positiva nem negativa, por si só. No Land of Heroes, a especialidade
defensiva é Evasão.

Na Esquiva rolada pelo defensor, sempre tire `1` do resultado de cada dado.

Um resultado de Esquiva maior que a Dificuldade evita uma tentativa. O empate
favorece o atacante, conta para formar um acerto e gera excesso `0`. Um resultado
menor gera:

```text
excesso = Dificuldade de Esquiva − resultado de Esquiva
```

A Vantagem de Esquiva do defensor segue a regra geral. O atacante não rola,
então a Vantagem de Acerto dele vale ao contrário nos dados de Esquiva:

- **Vantagem de Acerto do atacante:** o atacante escolhe um dado por grau, e cada
  um recebe `−1`.
- **Vantagem negativa de Acerto do atacante:** o defensor escolhe um dado por
  grau, e cada um recebe `+1`.

A Sorte segue a regra geral, inclusive a tabela de arma e armadura.

### Exemplo: Esquiva contra arma média

Um inimigo usa arma média e possui total ofensivo `4`. Seus bônus de arma e de
efeito somam `3`, portanto seu bônus ofensivo total é `7`. O defensor rola
quatro d20 de Esquiva contra Dificuldade `17`.

Uma personagem com Agilidade `3`, Evasão `2` e armadura leve possui bônus de
Esquiva `6`: `5` da especialidade, `+2` da armadura e `−1`. Ela rola `20`, `15`,
`12` e `8`, obtendo `26`, `21`, `18` e `14`.

Os três primeiros resultados evitam tentativas. O quarto gera excesso `3`. A
empunhadura média de uma mão exige dois excessos para formar um acerto, então o
ataque termina sem dano. Se duas falhas produzirem excessos `5` e `2`, elas
formam um acerto com excesso total `7` antes de aplicar bônus de dano e
bloqueio.

## 8. Ataque especial

O ataque especial resolve um teste ofensivo que poderes, magias, manobras e
outras regras usam para aplicar seus próprios efeitos.

O jogador rola a especialidade indicada contra uma Defesa do alvo, com as Sortes
e Vantagens que tiver. A Defesa do alvo é a Complexidade, e a Dificuldade é `1`.

Em caso de sucesso, a regra que pediu o ataque diz o que acontece: dano,
condição, duração, deslocamento ou outro efeito.

Um ataque em área usa uma única rolagem para todos os alvos.

### Exemplo: magia de medo

Uma conjuradora possui total `5` na especialidade usada pela magia. Ela usa um
ataque especial contra Esquiva `17` e recebe bônus `5` em cada dado. Os dados
mostram `12`, `9`, `7`, `4` e `2`; com o bônus, ficam `17`, `14`,
`12`, `9` e `7`.

O resultado `17` gera um sucesso e satisfaz a Dificuldade `1`. A magia aplica
o efeito de medo definido em sua própria regra.

## 9. Área de ameaça e ataque de oportunidade

Uma criatura portando uma arma corpo a corpo ameaça um raio de `1,5 m` ao seu
redor. Uma criatura portando somente uma arma de ataque a distância não possui
área de ameaça.

Uma arma específica, como uma arma de haste, ou uma habilidade ou poder pode
aumentar essa área. A regra específica informa o novo alcance e prevalece sobre
o valor padrão.

### Gatilho

Uma criatura provoca ataque de oportunidade quando se desloca dentro da área de
ameaça de outra criatura e um trecho desse deslocamento não reduz a distância
até a criatura que ameaça. Deslocar-se lateralmente ou afastar-se satisfaz esse
gatilho.

Uma criatura pode entrar na área e continuar aproximando-se sem provocar o
ataque. Se, depois de entrar, ela mudar a direção para mover-se de lado ou para
longe, provoca o ataque nesse ponto do deslocamento.

Atacar outra criatura adjacente sem se deslocar não provoca ataque de
oportunidade.

### Resolução e limite

A criatura que ameaça pode realizar um Ataque Básico com a arma corpo a corpo
que concede a área de ameaça. Para esta regra, o ataque tem sucesso quando a
resolução forma ao menos um acerto.

Cada criatura pode realizar no máximo um ataque de oportunidade por rodada.
Uma habilidade ou poder pode alterar esse limite.

Se o ataque tiver sucesso, o deslocamento que o provocou é interrompido no
local em que a criatura se encontra. Se falhar, o deslocamento continua.
Habilidades ou poderes podem interromper o deslocamento mesmo quando o ataque
falha, caso seu texto o determine.

### Exemplo: mudar direção dentro da área

Uma combatente com espada ameaça `1,5 m`. Uma exploradora entra nessa área e
segue em direção à combatente: não provoca ataque de oportunidade. Ainda dentro
da área, a exploradora muda a direção e tenta atravessar ao lado da combatente:
ela provoca o ataque. Se a combatente formar ao menos um acerto, o movimento da
exploradora termina; caso contrário, ela continua o movimento.

Se uma criatura já adjacente à combatente atacar outro inimigo ao seu lado, sem
se deslocar, não há ataque de oportunidade.

## 10. Vitalidades, desgaste e condições

O ataque básico e a Esquiva aplicam cada acerto na ordem de vitalidades da
campanha. Quando uma vitalidade chega a zero, o dano restante segue para a
próxima vitalidade da ordem.

No Land of Heroes, a ordem padrão é:

1. Moral;
2. Vida.

Um acerto que causa `20` de dano contra uma criatura com Moral `6` e Vida `14`
reduz Moral a `0`, transfere `14` de dano para Vida e deixa Vida em `0`. As
condições de Moral e Vida são atualizadas pelos seus limites.

## 11. Sequência de jogo

Em uma cena, use esta sequência:

1. descreva a intenção da criatura;
2. escolha a especialidade, a arma ou a regra que representa a ação;
3. defina Defesa, Complexidade e Dificuldade quando a regra pedir;
4. realize o teste correspondente;
5. transforme sucessos, excessos e acertos no efeito da ação;
6. atualize dano, vitalidades e condições;
7. registre a consequência na cena e continue a ficção.

## 12. Ações da criatura

No início de cada turno próprio, uma criatura recupera uma **Ação de
Movimento**, uma **Ação de Ataque** e uma **Ação Imediata**. Usar uma dessas
ações não consome as outras.

Uma **Ação Total** é a única ação que pode ser feita no turno.

Uma Ação Imediata somente pode ser usada quando uma regra apresenta seu
gatilho. A criatura pode usar no máximo uma Ação Imediata por turno, exceto
quando uma regra aumentar esse limite.

Uma regra que concede Ação Imediata deve identificar um destes tipos:

- **Ação Imediata de Interrupção:** resolve antes da ação que a causou. A ação
  causadora continua ou não conforme o efeito da Interrupção.
- **Ação Imediata de Reação:** resolve depois que a ação que a causou termina.
  Ela não altera uma consequência já resolvida, salvo quando sua própria regra
  declarar isso.

Poderes, manobras e o ataque de oportunidade só contam como Reação ou
Interrupção quando o texto deles disser.
