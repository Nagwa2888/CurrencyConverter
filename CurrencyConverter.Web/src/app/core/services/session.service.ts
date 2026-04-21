import { Injectable, computed, signal } from '@angular/core';
import { LoginResponse } from '../models/api.models';

@Injectable({
  providedIn: 'root'
})
export class SessionService {
  private readonly tokenStorageKey = 'cc.accessToken';
  private readonly roleStorageKey = 'cc.role';
  private readonly clientIdStorageKey = 'cc.clientId';
  private readonly storage = resolveStorage();

  private readonly tokenState = signal<string | null>(this.storage?.getItem(this.tokenStorageKey) ?? null);
  private readonly roleState = signal<string | null>(this.storage?.getItem(this.roleStorageKey) ?? null);
  private readonly clientIdState = signal<string | null>(this.storage?.getItem(this.clientIdStorageKey) ?? null);

  readonly token = computed(() => this.tokenState());
  readonly role = computed(() => this.roleState());
  readonly clientId = computed(() => this.clientIdState());
  readonly isAuthenticated = computed(() => !!this.tokenState());

  setSession(response: LoginResponse): void {
    this.tokenState.set(response.accessToken);
    this.roleState.set(response.role);
    this.clientIdState.set(response.clientId);

    this.storage?.setItem(this.tokenStorageKey, response.accessToken);
    this.storage?.setItem(this.roleStorageKey, response.role);
    this.storage?.setItem(this.clientIdStorageKey, response.clientId);
  }

  clearSession(): void {
    this.tokenState.set(null);
    this.roleState.set(null);
    this.clientIdState.set(null);

    this.storage?.removeItem(this.tokenStorageKey);
    this.storage?.removeItem(this.roleStorageKey);
    this.storage?.removeItem(this.clientIdStorageKey);
  }
}

function resolveStorage(): Storage | null {
  const potentialStorage = (globalThis as { localStorage?: Storage }).localStorage;
  if (!potentialStorage || typeof potentialStorage.getItem !== 'function') {
    return null;
  }

  return potentialStorage;
}
