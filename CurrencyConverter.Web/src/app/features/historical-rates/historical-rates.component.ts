import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { HistoryRatesResponse, SupportedCurrency } from '../../core/models/api.models';
import { CurrencyApiService } from '../../core/services/currency-api.service';

@Component({
  selector: 'app-historical-rates',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './historical-rates.component.html',
  styleUrl: './historical-rates.component.scss'
})
export class HistoricalRatesComponent implements OnInit {
  private readonly formBuilder = inject(FormBuilder);

  readonly bases = signal<SupportedCurrency[]>([]);
  readonly currenciesLoading = signal(false);

  readonly form = this.formBuilder.group({
    base: [{ value: 'EUR', disabled: true }, [Validators.required]],
    startDate: ['2026-04-01', [Validators.required]],
    endDate: ['2026-04-10', [Validators.required]],
    pageSize: [5, [Validators.required, Validators.min(1), Validators.max(50)]]
  });

  readonly loading = signal(false);
  readonly errorMessage = signal('');
  readonly response = signal<HistoryRatesResponse | null>(null);
  readonly page = signal(1);
  readonly resultsCollapsed = signal(false);
  readonly expandedDates = signal<Record<string, boolean>>({});

  constructor(
    private readonly currencyApiService: CurrencyApiService
  ) {}

  ngOnInit(): void {
    this.loadCurrencies();
  }

  loadCurrencies(): void {
    this.currenciesLoading.set(true);
    this.updateBaseControlState();
    this.currencyApiService
      .getSupportedCurrencies()
      .pipe(
        finalize(() => {
          this.currenciesLoading.set(false);
          this.updateBaseControlState();
        })
      )
      .subscribe({
        next: (response) => {
          this.bases.set(response.currencies);
          const defaultBase = response.currencies.some(currency => currency.code === 'EUR') ? 'EUR' : response.currencies[0]?.code;
          if (defaultBase) {
            this.form.patchValue({ base: defaultBase }, { emitEvent: false });
          }
        },
        error: (error) => {
          this.errorMessage.set(
            error?.error?.message ?? 'Unable to load supported currencies right now.'
          );
        }
      });
  }

  private updateBaseControlState(): void {
    const shouldEnable = !this.currenciesLoading() && this.bases().length > 0;
    const baseControl = this.form.controls.base;

    if (shouldEnable && baseControl.disabled) {
      baseControl.enable({ emitEvent: false });
    }

    if (!shouldEnable && baseControl.enabled) {
      baseControl.disable({ emitEvent: false });
    }
  }

  search(page = 1): void {
    this.errorMessage.set('');

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.bases().length === 0) {
      this.errorMessage.set('Supported currencies are still loading.');
      return;
    }

    const { base, startDate, endDate, pageSize } = this.form.getRawValue();

    if (String(endDate) < String(startDate)) {
      this.errorMessage.set('End date must be the same as or after start date.');
      return;
    }

    this.page.set(page);
    this.loading.set(true);
    this.currencyApiService
      .getHistoryRates(String(base), String(startDate), String(endDate), this.page(), Number(pageSize))
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (response) => {
          this.response.set(response);
          this.resultsCollapsed.set(false);
          const nextState: Record<string, boolean> = {};
          for (let i = 0; i < response.items.length; i++) {
            const item = response.items[i];
            nextState[item.date] = i === 0;
          }
          this.expandedDates.set(nextState);
        },
        error: (error) => {
          const status = Number(error?.status ?? 0);
          if (status === 401) {
            this.errorMessage.set('Session expired. Please sign in again.');
            return;
          }

          if (status === 429) {
            this.errorMessage.set('Too many requests. Please wait a moment and retry.');
            return;
          }

          this.errorMessage.set(
            error?.error?.message ?? 'Unable to load historical rates right now.'
          );
        }
      });
  }

  toggleResultsCollapsed(): void {
    this.resultsCollapsed.update(value => !value);
  }

  toggleDateExpanded(date: string): void {
    this.expandedDates.update(state => ({
      ...state,
      [date]: !(state[date] ?? true)
    }));
  }

  isDateExpanded(date: string): boolean {
    return this.expandedDates()[date] ?? true;
  }

  setAllDatesExpanded(expanded: boolean): void {
    const response = this.response();
    if (!response) {
      return;
    }

    const nextState: Record<string, boolean> = {};
    for (const item of response.items) {
      nextState[item.date] = expanded;
    }
    this.expandedDates.set(nextState);
  }

  previousPage(): void {
    if (this.page() > 1) {
      this.search(this.page() - 1);
    }
  }

  nextPage(): void {
    const response = this.response();
    if (response && this.page() < response.totalPages) {
      this.search(this.page() + 1);
    }
  }

  getRatePreview(rates: Record<string, number>): Array<{ code: string; value: number }> {
    return Object.entries(rates)
      .map(([code, value]) => ({ code, value }));
  }
}
