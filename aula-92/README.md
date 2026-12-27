# Aula 92: Testar uma tela

Teste a tela sem abrir o navegador: carregando, erro, lista vazia e o cadastro só com o teclado.

## Comandos desta aula, na pasta oficina-web

```bash
npm install -D vitest jsdom @testing-library/react @testing-library/dom @testing-library/user-event @testing-library/jest-dom
npm test
```

## No Windows

- se o PowerShell disser que a execução de scripts está desabilitada, escreva npm.cmd no lugar de npm

## Arquivos da aula

- [oficina-web/package.json](oficina-web/package.json)
- [oficina-web/src/componentes/Basicos.tsx](oficina-web/src/componentes/Basicos.tsx)
- [oficina-web/src/formatos.test.ts](oficina-web/src/formatos.test.ts)
- [oficina-web/src/telas.test.tsx](oficina-web/src/telas.test.tsx)
- [oficina-web/src/testes.apoio.tsx](oficina-web/src/testes.apoio.tsx)
- [oficina-web/src/testes.setup.ts](oficina-web/src/testes.setup.ts)
- [oficina-web/vite.config.ts](oficina-web/vite.config.ts)

Aulas do curso: https://www.youtube.com/playlist?list=PLGDs9M0erl9o
