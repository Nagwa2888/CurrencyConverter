import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { CurrencyConverterComponent } from './features/currency-converter/currency-converter.component';
import { HistoricalRatesComponent } from './features/historical-rates/historical-rates.component';
import { LatestRatesComponent } from './features/latest-rates/latest-rates.component';
import { CurrencyApiService } from './core/services/currency-api.service';
import { SessionService } from './core/services/session.service';

type DashboardView = 'converter' | 'latest' | 'history';

@Component({
  selector: 'app-root',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    CurrencyConverterComponent,
    LatestRatesComponent,
    HistoricalRatesComponent
  ],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  private readonly formBuilder = inject(FormBuilder);

  readonly activeView = signal<DashboardView>('converter');
  readonly loginForm = this.formBuilder.group({
    username: ['user', [Validators.required]],
    password: ['User@123', [Validators.required]]
  });

  loginLoading = false;
  loginError = '';

  constructor(
    private readonly currencyApiService: CurrencyApiService,
    readonly sessionService: SessionService
  ) {}

  login(): void {
    this.loginError = '';

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.loginLoading = true;
    this.currencyApiService
      .login({
        username: String(this.loginForm.controls.username.value),
        password: String(this.loginForm.controls.password.value)
      })
      .pipe(finalize(() => (this.loginLoading = false)))
      .subscribe({
        next: (response) => {
          this.sessionService.setSession(response);
        },
        error: (error) => {
          this.loginError =
            error?.error?.message ?? 'Login failed. Please check username and password.';
        }
      });
  }

  logout(): void {
    this.sessionService.clearSession();
    this.activeView.set('converter');
  }

  setView(view: DashboardView): void {
    this.activeView.set(view);
  }
}
