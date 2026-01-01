import { CommonModule } from "@angular/common";
import { Component, signal } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { Router, RouterLink } from "@angular/router";
import { AuthService } from "../../../core/services/auth.service";

@Component({
  selector: "app-login",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="min-h-screen flex items-center justify-center bg-gray-100">
      <div class="max-w-md w-full bg-white rounded-lg shadow-md p-8">
        <h2 class="text-3xl font-bold text-center mb-8 text-gray-800">
          CloudBite
        </h2>
        <h3 class="text-xl font-semibold text-center mb-6 text-gray-600">
          Login to your account
        </h3>

        <form (ngSubmit)="onSubmit()" #loginForm="ngForm">
          <div class="mb-4">
            <label
              class="block text-gray-700 text-sm font-bold mb-2"
              for="subdomain"
            >
              Restaurant Subdomain
            </label>
            <input
              [(ngModel)]="subdomain"
              name="subdomain"
              type="text"
              id="subdomain"
              required
              class="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="e.g., rashik-pizza"
            />
          </div>

          <div class="mb-4">
            <label
              class="block text-gray-700 text-sm font-bold mb-2"
              for="email"
            >
              Email
            </label>
            <input
              [(ngModel)]="email"
              name="email"
              type="email"
              id="email"
              required
              class="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="you@example.com"
            />
          </div>

          <div class="mb-6">
            <label
              class="block text-gray-700 text-sm font-bold mb-2"
              for="password"
            >
              Password
            </label>
            <input
              [(ngModel)]="password"
              name="password"
              type="password"
              id="password"
              required
              class="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="••••••••"
            />
          </div>

          @if (error()) {
          <div
            class="mb-4 p-3 bg-red-100 border border-red-400 text-red-700 rounded"
          >
            {{ error() }}
          </div>
          }

          <button
            type="submit"
            [disabled]="loading() || !loginForm.valid"
            class="w-full bg-blue-600 text-white font-bold py-2 px-4 rounded-md hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {{ loading() ? "Logging in..." : "Login" }}
          </button>
        </form>

        <p class="mt-6 text-center text-gray-600">
          Don't have an account?
          <a routerLink="/register" class="text-blue-600 hover:underline"
            >Register</a
          >
        </p>
      </div>
    </div>
  `,
  styles: [],
})
export class LoginComponent {
  subdomain = "";
  email = "";
  password = "";
  loading = signal(false);
  error = signal("");

  constructor(private authService: AuthService, private router: Router) {
    // Load subdomain from localStorage if available
    const stored = localStorage.getItem("subdomain");
    if (stored) {
      this.subdomain = stored;
    }
  }

  onSubmit() {
    this.loading.set(true);
    this.error.set("");

    this.authService
      .login(this.email, this.password, this.subdomain)
      .subscribe({
        next: () => {
          this.router.navigate(["/dashboard"]);
        },
        error: (err) => {
          this.error.set(err.message || "Login failed");
          this.loading.set(false);
        },
        complete: () => {
          this.loading.set(false);
        },
      });
  }
}
