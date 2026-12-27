import { expect, test } from 'vitest'
import { data, dataHora, diaPorExtenso, diaUtil, lerDinheiro, lerInteiro, numeroDaOrdem, telefone } from './formatos.ts'

test.each([
  ['120', 120], ['45,90', 45.9], ['1.234,56', 1234.56], ['R$ 10,00', 10], ['1234567,8', 1234567.8],
  ['', null], ['abc', null], ['-5', null], ['1.2', null], ['45.90', null], ['1,2,3', null],
])('lerDinheiro("%s")', (texto, valor) => expect(lerDinheiro(texto)).toBe(valor))

test.each([['3', 3], ['0', 0], ['2,5', null], ['', null], ['-1', null]])('lerInteiro("%s")', (texto, valor) =>
  expect(lerInteiro(texto)).toBe(valor))

test('datas não trocam de dia por causa do fuso', () => {
  expect(data('2027-03-10')).toBe('10/03/2027')
  expect(dataHora('2027-02-01T02:00:00+00:00')).toContain('31/01/2027') // 23h em Brasília
})

test('telefone e número da ordem', () => {
  expect(telefone('11900000001')).toBe('(11) 90000-0001')
  expect(telefone('1130000003')).toBe('(11) 3000-0003')
  expect(numeroDaOrdem(7)).toBe('OS 000007')
})

test('a agenda pula o fim de semana e vira o mês', () => {
  expect(diaPorExtenso('2027-03-10')).toBe('quarta-feira, 10 de março')
  expect(diaUtil('2027-03-10', 1)).toBe('2027-03-11')
  expect(diaUtil('2027-03-12', 1)).toBe('2027-03-15') // sexta para segunda
  expect(diaUtil('2027-03-15', -1)).toBe('2027-03-12')
  expect(diaUtil('2027-04-01', -1)).toBe('2027-03-31')
})
