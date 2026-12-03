import {
  formatCurrencyAmount,
  formatPercentValue,
  formatThaiDate,
  formatThaiDateTime,
} from './format.helper';

describe('format.helper', () => {
  it('formats valid ISO date and returns fallback for empty values', () => {
    expect(formatThaiDate(null)).toBe('-');
    expect(formatThaiDate('')).toBe('-');
    expect(formatThaiDate('2026-12-04')).not.toBe('-');
    expect(formatThaiDateTime('2026-12-04T09:30:00Z')).not.toBe('-');
  });

  it('formats currency amounts and percentages safely', () => {
    expect(formatCurrencyAmount(null)).toBe('-');
    expect(formatCurrencyAmount(12500.5, 'THB')).toContain('12,500.50');
    expect(formatPercentValue(null)).toBe('-');
    expect(formatPercentValue(87.45)).toBe('87.5%');
  });
});
