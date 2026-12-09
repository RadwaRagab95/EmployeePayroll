const moneyFormat = new Intl.NumberFormat('en-US', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
});

export function formatMoney(amount: number): string {
    return moneyFormat.format(amount);
}