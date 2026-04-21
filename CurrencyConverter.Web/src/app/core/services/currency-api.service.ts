import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {
  ConvertCurrencyResponse,
  HistoryRatesResponse,
  LatestRatesResponse,
  LoginRequest,
  LoginResponse,
  SupportedCurrenciesResponse
} from '../models/api.models';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CurrencyApiService {
  private readonly baseUrl = environment.apiBaseUrl.replace(/\/$/, '');

  constructor(private readonly httpClient: HttpClient) {}

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.httpClient.post<LoginResponse>(`${this.baseUrl}/auth/token`, request);
  }

  getSupportedCurrencies(): Observable<SupportedCurrenciesResponse> {
    return this.httpClient.get<SupportedCurrenciesResponse>(`${this.baseUrl}/rates/currencies`);
  }

  getLatestRates(base: string): Observable<LatestRatesResponse> {
    const params = new HttpParams().set('base', base);
    return this.httpClient.get<LatestRatesResponse>(`${this.baseUrl}/rates/latest`, { params });
  }

  convertCurrency(from: string, to: string, amount: number): Observable<ConvertCurrencyResponse> {
    const params = new HttpParams()
      .set('from', from)
      .set('to', to)
      .set('amount', amount);

    return this.httpClient.get<ConvertCurrencyResponse>(`${this.baseUrl}/rates/convert`, { params });
  }

  getHistoryRates(
    base: string,
    startDate: string,
    endDate: string,
    page: number,
    pageSize: number
  ): Observable<HistoryRatesResponse> {
    const params = new HttpParams()
      .set('base', base)
      .set('startDate', startDate)
      .set('endDate', endDate)
      .set('page', page)
      .set('pageSize', pageSize);

    return this.httpClient.get<HistoryRatesResponse>(`${this.baseUrl}/rates/history`, { params });
  }
}
