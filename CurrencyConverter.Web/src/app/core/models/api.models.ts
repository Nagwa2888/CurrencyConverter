export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  role: string;
  clientId: string;
}

export interface SupportedCurrency {
  code: string;
  name: string;
}

export interface SupportedCurrenciesResponse {
  currencies: SupportedCurrency[];
}

export interface LatestRatesResponse {
  baseCurrency: string;
  date: string;
  rates: Record<string, number>;
}

export interface ConvertCurrencyResponse {
  from: string;
  to: string;
  amount: number;
  result: number;
}

export interface DailyRate {
  date: string;
  rates: Record<string, number>;
}

export interface HistoryRatesResponse {
  items: DailyRate[];
  baseCurrency: string;
  startDate: string;
  endDate: string;
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
