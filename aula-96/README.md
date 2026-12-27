# Aula 96: Entender um projeto com ajuda da IA

Use a IA para achar uma regra no projeto e confira a resposta no código e no teste.

## Os pedidos desta aula

```
Quando uma ordem aparece como atrasada? Diga a regra em uma frase e cite o arquivo e a linha de cada lugar em que ela está. Não mude nada.

Qual perfil de usuário pode cancelar uma ordem? Cite o arquivo e a linha. Não mude nada.
```

## Para conferir

```
grep -n "PrevisaoEntrega < " api/Rotas/OrdensRotas.cs
./testar.sh
git restore api/Rotas/OrdensRotas.cs
```

O git restore volta o arquivo ao último commit, e o que não estava guardado se perde.

No Windows, use a busca do VS Code no lugar do grep, e os comandos da aula 67 no lugar do testar.sh.

**Não tem o Claude Code?** Dá para acompanhar: as respostas aparecem no vídeo, e os comandos estão nesta página.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o
