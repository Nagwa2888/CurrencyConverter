import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { LatestRatesResponse, SupportedCurrency } from '../../core/models/api.models';
import { CurrencyApiService } from '../../core/services/currency-api.service';

@Component({
  selector: 'app-latest-rates',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './latest-rates.component.html',
  styleUrl: './latest-rates.component.scss'
})
export class LatestRatesComponent implements OnInit {
  private readonly formBuilder = inject(FormBuilder);

  readonly bases = signal<SupportedCurrency[]>([]);
  readonly currenciesLoading = signal(false);

  readonly form = this.formBuilder.group({
    base: [{ value: 'EUR', disabled: true }, [Validators.required]]
  });

  readonly loading = signal(false);
  readonly errorMessage = signal('');
  readonly response = signal<LatestRatesResponse | null>(null);
  readonly resultsCollapsed = signal(false);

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

  get rateEntries(): Array<{ code: string; value: number }> {
    const response = this.response();
    if (!response) {
      return [];
    }

    return Object.entries(response.rates)
      .map(([code, value]) => ({ code, value }))
      .sort((a, b) => a.code.localeCompare(b.code));
  }

  loadRates(): void {
    this.errorMessage.set('');

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.bases().length === 0) {
      this.errorMessage.set('Supported currencies are still loading.');
      return;
    }

    const base = String(this.form.controls.base.value);

    this.loading.set(true);
    this.currencyApiService
      .getLatestRates(base)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (response) => {
          this.response.set(response);
          this.resultsCollapsed.set(false);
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
            error?.error?.message ?? 'Unable to fetch latest rates right now.'
          );
        }
      });
  }

  toggleResultsCollapsed(): void {
    this.resultsCollapsed.update(value => !value);
  }
}
