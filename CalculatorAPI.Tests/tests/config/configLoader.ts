import * as fs from 'fs';
import * as path from 'path';

interface Config {
  apiUrl: string;
  apiBaseUrl: string;
}

export class ConfigLoader {
  private static config: Config;

  static getConfig(): Config {
    if (!this.config) {
      const envPath = path.join(__dirname, '..', '..', 'env.json');
      const envContent = fs.readFileSync(envPath, 'utf-8');
      this.config = JSON.parse(envContent);
    }
    return this.config;
  }

  static getApiUrl(): string {
    return this.getConfig().apiUrl;
  }

  static getApiBaseUrl(): string {
    return this.getConfig().apiBaseUrl;
  }
}
