// Utility functions for various tasks

// Function to format a number to two decimal places
export function formatNumber(num) {
    return Number(num).toFixed(2);
}

// Function to validate input (e.g., check if a value is a number)
export function validateInput(value) {
    return !isNaN(value) && value !== '';
}