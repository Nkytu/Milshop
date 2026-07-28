export function formatPrice(value: string): string {
  const cleaned = value.replace(/[^\d,]/g, '')
  const parts = cleaned.split(',')
  if (parts.length > 2) return formatPrice(parts[0] + ',' + parts[1].slice(0, 2))
  let intPart = parts[0].replace(/^0+/, '')
  if (intPart === '') intPart = '0'
  const formattedInt = intPart.replace(/\B(?=(\d{3})+(?!\d))/g, '.')
  if (parts.length === 2) return formattedInt + ',' + parts[1].slice(0, 2)
  return formattedInt
}

export function parsePrice(value: string): number {
  return parseFloat(value.replace(/\./g, '').replace(',', '.'))
}

export function displayPrice(value: number): string {
  const [intPart, decPart] = value.toFixed(2).split('.')
  const formattedInt = intPart.replace(/\B(?=(\d{3})+(?!\d))/g, '.')
  return 'R$ ' + formattedInt + ',' + decPart
}
