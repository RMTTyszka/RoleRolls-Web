# Progressao

## Objetivo da secao

Registrar como a progressao funciona de fato hoje e como os testes usam uma progressao propria para balance e calibracao.

## Implementado hoje

- A ficha inicial real parte do nivel `1`.
- Cada atributo comeca em `1`.
- Cada especializacao comeca em `0`.
- A criatura sobe um nivel por vez (`POST campaigns/{campaignId}/creatures/{creatureId}/level-up`, botao "Level up" na ficha), ate o nivel 20. O valor atual de cada vitalidade sobe junto com o maximo.
- Toda criatura (heroi ou monstro) tem orcamento de atributo: total do nivel 1 da campanha (`TotalAttributePoints`, 12 no LoH) + 2 nos niveis 6, 12 e 18. Campanha sem total nao tem orcamento. A simulacao de balance ainda sobe todos os atributos.
- Subir de nivel nao distribui pontos automaticamente como os testes de balance distribuem; os limites aumentam e o jogador distribui na ficha.
- Existem limites de pontos por nivel, entao a progressao real hoje e mais uma progressao de teto do que uma progressao automatica de ganho.

## Assumido por testes/balance

- A progressao de simulacao dos testes distribui pontos manualmente ao longo dos niveis.
- Os atributos sobem em `6`, `12` e `18`.
- As pericias gerais e as especializacoes sobem em `3`, `9` e `15`.
- Essa progressao e parte importante das curvas de chance, dano e viabilidade estudadas nos testes.

## Divergencias e observacoes

- Hoje existem duas leituras de progressao: a progressao viva do sistema e a progressao usada para balance.
- Isso significa que qualquer conversa sobre nivel precisa dizer de qual das duas esta falando.

## Fontes

- `Creatures/Entities/Creature.cs:63-72`
- `Creatures/Entities/Creature.cs:688-716`
- `Creatures/Entities/Attribute.cs:23-30`
- `Creatures/Entities/Skill.cs:15-16`
- `UnitTests/Core/BaseCreature.cs:81-113`

## Limites observados hoje

- teto por especializacao: `1`, mais `1` em cada um dos niveis `3`, `9` e `15`
- piso por especializacao: `0`
- teto por atributo: `3 + Level / 6`
- reserva de pontos de cada pericia: `teto(E / 3) * teto por especializacao`, onde `E` = numero de especializacoes
