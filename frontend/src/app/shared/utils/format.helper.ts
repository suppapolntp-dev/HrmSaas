const THAI_DATE_FORMATTER = new Intl.DateTimeFormat('th-TH', {
  year: 'numeric',
  month: 'short',
  day: 'numeric',
});

const THAI_DATETIME_FORMATTER = new Intl.DateTimeFormat('th-TH', {
  year: 'numeric',
  month: 'short',
  day: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
});

export function formatThaiDate(value: string | null | undefined): string {
  if (!value || value.trim().length === 0) {
    return '-';
  }

  const parsed = new Date(value);
  if (Number.isNaN(parsed.getTime())) {
    return value;
  }

  return THAI_DATE_FORMATTER.format(parsed);
}

export function formatThaiDateTime(value: string | null | undefined): string {
  if (!value || value.trim().length === 0) {
    return '-';
  }

  const parsed = new Date(value);
  if (Number.isNaN(parsed.getTime())) {
    return value;
  }

  return THAI_DATETIME_FORMATTER.format(parsed);
}

export function formatCurrencyAmount(
  amount: number | null | undefined,
  currencyCode = 'THB',
): string {
  if (amount === null || amount === undefined || Number.isNaN(amount)) {
    return '-';
  }

  const safeCurrency = currencyCode && currencyCode.trim().length > 0 ? currencyCode : 'THB';
  return new Intl.NumberFormat('th-TH', {
    style: 'currency',
    currency: safeCurrency,
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  }).format(amount);
}

export function formatPercentValue(value: number | null | undefined): string {
  if (value === null || value === undefined || Number.isNaN(value)) {
    return '-';
  }

  return `${value.toFixed(1)}%`;
}
