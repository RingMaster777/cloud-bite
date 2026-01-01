import { CommonModule } from "@angular/common";
import { HttpClient } from "@angular/common/http";
import { Component, signal } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { Router, RouterLink } from "@angular/router";
import { environment } from "../../../../environments/environment";

@Component({
  selector: "app-register",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div
      class="min-h-screen flex items-center justify-center bg-gray-100 py-12"
    >
      <div class="max-w-md w-full bg-white rounded-lg shadow-md p-8">
        <h2 class="text-3xl font-bold text-center mb-8 text-gray-800">
          CloudBite
        </h2>
        <h3 class="text-xl font-semibold text-center mb-6 text-gray-600">
          Register Your Restaurant
        </h3>

        <form (ngSubmit)="onSubmit()" #registerForm="ngForm">
          <div class="mb-4">
            <label
              class="block text-gray-700 text-sm font-bold mb-2"
              for="restaurantName"
            >
              Restaurant Name
            </label>
            <input
              [(ngModel)]="restaurantName"
              name="restaurantName"
              type="text"
              id="restaurantName"
              required
              class="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="Joe's Pizza"
            />
          </div>

          <div class="mb-4">
            <label
              class="block text-gray-700 text-sm font-bold mb-2"
              for="subdomain"
            >
              Subdomain
            </label>
            <div class="flex">
              <input
                [(ngModel)]="subdomain"
                name="subdomain"
                type="text"
                id="subdomain"
                required
                pattern="[a-z0-9-]+"
                class="flex-1 px-3 py-2 border border-gray-300 rounded-l-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                placeholder="joes-pizza"
              />
              <span
                class="px-3 py-2 bg-gray-200 border border-l-0 border-gray-300 rounded-r-md text-gray-600"
              >
                .cloudbite.com
              </span>
            </div>
            <p class="text-xs text-gray-500 mt-1">
              Only lowercase letters, numbers, and hyphens
            </p>
          </div>

          <div class="mb-4">
            <label
              class="block text-gray-700 text-sm font-bold mb-2"
              for="email"
            >
              Owner Email
            </label>
            <input
              [(ngModel)]="email"
              name="email"
              type="email"
              id="email"
              required
              class="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="owner@example.com"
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
              minlength="6"
              class="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="••••••••"
            />
            <p class="text-xs text-gray-500 mt-1">Minimum 6 characters</p>
          </div>

          @if (error()) {
          <div
            class="mb-4 p-3 bg-red-100 border border-red-400 text-red-700 rounded"
          >
            {{ error() }}
          </div>
          } @if (success()) {
          <div
            class="mb-4 p-3 bg-green-100 border border-green-400 text-green-700 rounded"
          >
            {{ success() }}
          </div>
          }

          <button
            type="submit"
            [disabled]="loading() || !registerForm.valid"
            class="w-full bg-blue-600 text-white font-bold py-2 px-4 rounded-md hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {{ loading() ? "Registering..." : "Register" }}
          </button>
        </form>

        <p class="mt-6 text-center text-gray-600">
          Already have an account?
          <a routerLink="/login" class="text-blue-600 hover:underline">Login</a>
        </p>
      </div>
    </div>
  `,
  styles: [],
})
export class RegisterComponent {
  restaurantName = "";
  subdomain = "";
  email = "";
  password = "";
  loading = signal(false);
  error = signal("");
  success = signal("");

  constructor(private http: HttpClient, private router: Router) {}

  onSubmit() {
    this.loading.set(true);
    this.error.set("");
    this.success.set("");

    const payload = {
      name: this.restaurantName,
      subdomain: this.subdomain,
      ownerEmail: this.email,
      ownerPassword: this.password,
    };

    this.http
      .post(`${environment.apiUrl}/api/tenants/register`, payload)
      .subscribe({
        next: () => {
          this.success.set("Registration successful! Redirecting to login...");
          setTimeout(() => {
            this.router.navigate(["/login"]);
          }, 2000);
        },
        error: (err) => {
          this.error.set(err.message || "Registration failed");
          this.loading.set(false);
        },
        complete: () => {
          this.loading.set(false);
        },
      });
  }
}
