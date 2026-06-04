function calculateSum(a, b) {
    return a + b;
}

function calculateAverage(numbers) {
    const total = numbers.reduce((acc, num) => acc + num, 0);
    return total / numbers.length;
}

function calculatePercentage(value, total) {
    if (total === 0) {
        throw new Error("Total cannot be zero.");
    }
    return (value / total) * 100;
}

export { calculateSum, calculateAverage, calculatePercentage };