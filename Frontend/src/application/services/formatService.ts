export function maskCPF(value: string): string {
  const digits = value.replace(/\D/g, '').slice(0, 11)
  let result = ''
  for (let i = 0; i < digits.length; i++) {
    if (i === 3 || i === 6) result += '.'
    if (i === 9) result += '-'
    result += digits[i]
  }
  return result
}

export function maskTelefone(value: string): string {
  const digits = value.replace(/\D/g, '').slice(0, 11)
  let result = ''
  for (let i = 0; i < digits.length; i++) {
    if (i === 0) result += '('
    if (i === 2) result += ') '
    if (i === 7 && digits.length > 10) result += '-'
    if (i === 6 && digits.length <= 10) result += '-'
    result += digits[i]
  }
  return result
}

export function maskCEP(value: string): string {
  const digits = value.replace(/\D/g, '').slice(0, 8)
  let result = ''
  for (let i = 0; i < digits.length; i++) {
    if (i === 5) result += '-'
    result += digits[i]
  }
  return result
}

export function onlyDigits(value: string): string {
  return value.replace(/\D/g, '')
}

export function isValidCPF(cpf: string): boolean {
  const digits = onlyDigits(cpf)
  if (digits.length !== 11) return false
  if (/^(\d)\1{10}$/.test(digits)) return false
  const calc = (factor: number) => {
    let sum = 0
    for (let i = 0; i < factor - 1; i++) sum += parseInt(digits[i]) * (factor - i)
    const rest = (sum * 10) % 11
    return rest === 10 ? 0 : rest
  }
  return calc(10) === parseInt(digits[9]) && calc(11) === parseInt(digits[10])
}

export function isValidTelefone(telefone: string): boolean {
  const digits = onlyDigits(telefone)
  return digits.length >= 10 && digits.length <= 11
}

export function isValidCEP(cep: string): boolean {
  const digits = onlyDigits(cep)
  return digits.length === 8
}
