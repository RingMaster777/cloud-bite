import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';

export interface LoginResponse {
  token: string;
  user: User;
}

export interface User {
  id: string;
  email: string;
  fullName: string;
  role: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private tokenKey = 'auth_token';
  currentUser = signal<User | null>(null);

  constructor(private http: HttpClient, private router: Router) {
    this.loadUser();
  }

  login(email: string, password: string, subdomain?: string) {
    const url = subdomain 
      ? `${environment.apiUrl}/api/auth/login?subdomain=${subdomain}`
      : `${environment.apiUrl}/api/auth/login`;
    
    return this.http.post<LoginResponse>(url, { email, password })
      .pipe(
        tap(response => {
          localStorage.setItem(this.tokenKey, response.token);
          this.currentUser.set(response.user);
          // Store subdomain if provided
          if (subdomain) {
            localStorage.setItem('subdomain', subdomain);
          }
        })
      );
  }

  logout() {
    localStorage.removeItem(this.tokenKey);
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  private loadUser() {
    const token = this.getToken();
    if (token) {
      try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        this.currentUser.set({
          id: payload.nameid || payload.sub,
          email: payload.email,
          fullName: payload.name || payload.unique_name,
          role: payload.role
        });
      } catch (e) {
        console.error('Failed to decode token', e);
        localStorage.removeItem(this.tokenKey);
      }
    }
  }
}
