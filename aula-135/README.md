# Aula 135: Fotos do veículo: tela

Envie e veja as fotos na ficha da ordem, reduzidas no navegador antes de sair do aparelho.

## Para conferir

```bash
npm test --prefix oficina-web
```

**Na versão em Docker, o nginx recusa mais de 1 MB por padrão.** O limite muda só na rota das fotos, em oficina-web/nginx.conf.

Antes de usar com clientes de verdade, combine o que pode ser fotografado, quem vê e por quanto tempo guardar.

**Não tem o Claude Code?** Dá para acompanhar: o plano aparece no vídeo, e o código está nesta pasta.

As respostas da IA mostradas nesta aula são reais, com a espera cortada. A sua será diferente, mesmo com o pedido igual.

## Arquivos da aula

- [oficina-web/nginx.conf](oficina-web/nginx.conf)
- [oficina-web/src/api.ts](oficina-web/src/api.ts)
- [oficina-web/src/estilo.css](oficina-web/src/estilo.css)
- [oficina-web/src/reduzirFoto.ts](oficina-web/src/reduzirFoto.ts)
- [oficina-web/src/telas.test.tsx](oficina-web/src/telas.test.tsx)
- [oficina-web/src/telas/DetalheDaOrdem.tsx](oficina-web/src/telas/DetalheDaOrdem.tsx)
- [oficina-web/src/telas/FotosDaOrdem.tsx](oficina-web/src/telas/FotosDaOrdem.tsx)
- [oficina-web/src/testes.apoio.tsx](oficina-web/src/testes.apoio.tsx)
- [oficina-web/src/tipos.ts](oficina-web/src/tipos.ts)

Esta aula faz parte do módulo extra, na Udemy: https://www.udemy.com/course/full-stack-com-c-sql-server-react-e-ia-sistema-completo/?referralCode=FAB107065705E959DFB5
