import axios, { AxiosInstance } from 'axios';
import { ConfigLoader } from '../config/configLoader';

const BASE_URL = ConfigLoader.getApiBaseUrl();

export interface CalculationRequest {
  operation: string;
  numbers: number[];
}

export interface CalculationResponse {
  result: number;
  operation: string;
  numbers: number[];
  success: boolean;
  errorMessage?: string;
}

export class CalculatorApiClient {
  private client: AxiosInstance;

  constructor(baseURL = BASE_URL) {
    this.client = axios.create({
      baseURL,
      timeout: 5000,
    });
  }

  async calculate(request: CalculationRequest): Promise<CalculationResponse> {
    const response = await this.client.post<CalculationResponse>('/calculate', {
      operation: request.operation,
      numbers: request.numbers,
    });
    return response.data;
  }

  async health(): Promise<{ status: string }> {
    const response = await this.client.get('/health');
    return response.data;
  }

  async calculateAdd(numbers: number[]): Promise<CalculationResponse> {
    return this.calculate({ operation: 'add', numbers });
  }

  async calculateSubtract(numbers: number[]): Promise<CalculationResponse> {
    return this.calculate({ operation: 'subtract', numbers });
  }

  async calculateMultiply(numbers: number[]): Promise<CalculationResponse> {
    return this.calculate({ operation: 'multiply', numbers });
  }

  async calculateDivide(numbers: number[]): Promise<CalculationResponse> {
    return this.calculate({ operation: 'divide', numbers });
  }
}
