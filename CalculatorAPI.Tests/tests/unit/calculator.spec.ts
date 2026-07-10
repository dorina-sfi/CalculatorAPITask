import { test, expect } from '@playwright/test';
import { CalculatorApiClient } from '../api/calculatorApiClient';

test.describe('Calculator API - Tests', () => {

  let apiClient: CalculatorApiClient;

  test.beforeAll(async () => {
    apiClient = new CalculatorApiClient();
  });

  test('healthy check', async () => {
    const result = await apiClient.health();
    expect(result.status).toBe('healthy');
  });

  test('perform addition', async () => {
    const result = await apiClient.calculateAdd([5, 3]);
    expect(result.success).toBe(true);
    expect(result.result).toBe(8);
    expect(result.operation).toBe('add');
  });

  test('perform subtraction', async () => {
    const result = await apiClient.calculateSubtract([20, 5, 3, 2]);
    expect(result.success).toBe(true);
    expect(result.result).toBe(10);
    expect(result.operation).toBe('subtract');
  });

  test('perform multiplication', async () => {
    const result = await apiClient.calculateMultiply([2, 3, 4]);
    expect(result.success).toBe(true);
    expect(result.result).toBe(24);
    expect(result.operation).toBe('multiply');
  });

  test('perform division', async () => {
    const result = await apiClient.calculateDivide([20, 4]);
    expect(result.success).toBe(true);
    expect(result.result).toBe(5);
    expect(result.operation).toBe('divide');
  });

});
