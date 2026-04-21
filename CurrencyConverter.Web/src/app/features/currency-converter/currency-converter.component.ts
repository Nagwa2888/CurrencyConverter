import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { ConvertCurrencyResponse, SupportedCurrency } from '../../core/models/api.models';
import { CurrencyApiService } from '../../core/services/currency-api.service';

@Component({
  selector: 'app-currency-converter',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './currency-converter.component.html',
  styleUrl: './currency-converter.component.scss'
})
export class CurrencyConverterComponent implements OnInit {
  private readonly formBuilder = inject(FormBuilder);

  readonly currencies = signal<SupportedCurrency[]>([]);
  readonly currenciesLoading = signal(false);

  readonly converterForm = this.formBuilder.group({
    amount: [100, [Validators.required, Validators.min(0.01)]],
    from: [{ value: 'EUR', disabled: true }, [Validators.required]],
    to: [{ value: 'USD', disabled: true }, [Validators.required]]
  });

  readonly loading = signal(false);
  readonly errorMessage = signal('');
  readonly result = signal<ConvertCurrencyResponse | null>(null);

  constructor(
    private readonly currencyApiService: CurrencyApiService
  ) {}

  ngOnInit(): void {
    this.loadCurrencies();
  }

  loadCurrencies(): void {
    this.currenciesLoading.set(true);
    this.updateCurrencyControlsState();
    this.currencyApiService
      .getSupportedCurrencies()
      .pipe(
        finalize(() => {
          this.currenciesLoading.set(false);
          this.updateCurrencyControlsState();
        })
      )
      .subscribe({
        next: (response) => {
          this.currencies.set(response.currencies);

          const defaultFrom = response.currencies.some(currency => currency.code === 'EUR') ? 'EUR' : response.currencies[0]?.code;
          const defaultTo = response.currencies.some(currency => currency.code === 'USD')
            ? 'USD'
            : response.currencies[1]?.code ?? response.currencies[0]?.code;

          if (defaultFrom) {
            this.converterForm.patchValue({ from: defaultFrom }, { emitEvent: false });
          }

          if (defaultTo) {
            this.converterForm.patchValue({ to: defaultTo }, { emitEvent: false });
          }
        },
        error: (error) => {
          this.errorMessage.set(
            error?.error?.message ?? 'Unable to load supported currencies right now.'
          );
        }
      });
  }

  private updateCurrencyControlsState(): void {
    const controls = [this.converterForm.controls.from, this.converterForm.controls.to];
    const shouldEnable = !this.currenciesLoading() && this.currencies().length > 0;

    for (const control of controls) {
      if (shouldEnable && control.disabled) {
        control.enable({ emitEvent: false });
      }

      if (!shouldEnable && control.enabled) {
        control.disable({ emitEvent: false });
      }
    }
  }

  convert(): void {
    this.errorMessage.set('');
    this.result.set(null);

    if (this.converterForm.invalid) {
      this.converterForm.markAllAsTouched();
      return;
    }

    if (this.currencies().length === 0) {
      this.errorMessage.set('Supported currencies are still loading.');
      return;
    }

    const { amount, from, to } = this.converterForm.getRawValue();

    this.loading.set(true);
    this.currencyApiService
      .convertCurrency(String(from), String(to), Number(amount))
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (response) => {
          this.result.set(response);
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
            error?.error?.message ?? 'Failed to convert currency. Please verify input and try again.'
          );
        }
      });
  }
}
