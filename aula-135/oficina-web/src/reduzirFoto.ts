const MAIOR_LADO = 1600

/** Largura e altura que cabem no limite, sem deformar. Imagem pequena fica como está. */
export function medidas(largura: number, altura: number): { largura: number; altura: number } {
  const escala = Math.min(1, MAIOR_LADO / Math.max(largura, altura))
  return { largura: Math.round(largura * escala), altura: Math.round(altura * escala) }
}

/** Desenha a foto de novo, menor. Só os pontos passam: o local e o aparelho, que vêm no arquivo original, ficam para trás. */
export async function reduzirFoto(arquivo: File): Promise<Blob> {
  const imagem = await createImageBitmap(arquivo).catch(() => {
    throw new Error('Não foi possível abrir este arquivo. Escolha uma imagem JPEG ou PNG.')
  })
  const tela = document.createElement('canvas')
  const { largura, altura } = medidas(imagem.width, imagem.height)
  tela.width = largura
  tela.height = altura
  const pincel = tela.getContext('2d')!
  pincel.fillStyle = '#fff' // o fundo transparente de um PNG viraria preto no JPEG
  pincel.fillRect(0, 0, largura, altura)
  pincel.drawImage(imagem, 0, 0, largura, altura)
  imagem.close()
  return new Promise((pronto, falhou) =>
    tela.toBlob((foto) => (foto ? pronto(foto) : falhou(new Error('Não foi possível preparar a foto. Tente outra.'))), 'image/jpeg', 0.85),
  )
}
