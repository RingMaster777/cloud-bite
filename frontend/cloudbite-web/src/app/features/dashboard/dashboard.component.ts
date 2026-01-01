import { CommonModule } from "@angular/common";
import { Component, OnInit, signal } from "@angular/core";
import { RouterLink } from "@angular/router";
import { ApiService } from "../../core/services/api.service";
import { AuthService } from "../../core/services/auth.service";
import { SignalRService } from "../../core/services/signalr.service";

interface DashboardStats {
  todaySales: number;
  todayOrders: number;
  activeOrders: number;
  availableTables: number;
  popularItems: PopularItem[];
  recentOrders: RecentOrder[];
}

interface PopularItem {
  name: string;
  quantity: number;
  revenue: number;
}

interface RecentOrder {
  id: string;
  orderNumber: string;
  status: string;
  totalAmount: number;
  createdAt: string;
}

@Component({
  selector: "app-dashboard",
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="min-h-screen bg-gray-100">
      <!-- Navbar -->
      <nav class="bg-white shadow-sm">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div class="flex justify-between h-16">
            <div class="flex items-center">
              <h1 class="text-2xl font-bold text-blue-600">CloudBite</h1>
            </div>
            <div class="flex items-center space-x-4">
              <a
                routerLink="/dashboard"
                class="text-gray-700 hover:text-blue-600 px-3 py-2 rounded-md font-medium"
                >Dashboard</a
              >
              <a
                routerLink="/menu"
                class="text-gray-700 hover:text-blue-600 px-3 py-2 rounded-md font-medium"
                >Menu</a
              >
              <a
                routerLink="/orders"
                class="text-gray-700 hover:text-blue-600 px-3 py-2 rounded-md font-medium"
                >Orders</a
              >
              <a
                routerLink="/tables"
                class="text-gray-700 hover:text-blue-600 px-3 py-2 rounded-md font-medium"
                >Tables</a
              >
              <div class="flex items-center space-x-2">
                <span class="text-sm text-gray-600">{{
                  currentUser()?.fullName
                }}</span>
                <button
                  (click)="logout()"
                  class="text-sm text-red-600 hover:text-red-800"
                >
                  Logout
                </button>
              </div>
            </div>
          </div>
        </div>
      </nav>

      <!-- Main Content -->
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <h2 class="text-3xl font-bold text-gray-800 mb-8">Dashboard</h2>

        @if (loading()) {
        <div class="text-center py-12">
          <div
            class="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"
          ></div>
        </div>
        } @else if (stats()) {
        <!-- Stats Grid -->
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
          <div class="bg-white rounded-lg shadow p-6">
            <div class="flex items-center">
              <div class="flex-1">
                <p class="text-sm text-gray-600 mb-1">Today's Sales</p>
                <p class="text-2xl font-bold text-gray-800">
                  ৳{{ stats()!.todaySales.toFixed(2) }}
                </p>
              </div>
              <div
                class="w-12 h-12 bg-green-100 rounded-full flex items-center justify-center"
              >
                <svg
                  class="w-6 h-6 text-green-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    stroke-linecap="round"
                    stroke-linejoin="round"
                    stroke-width="2"
                    d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
                  ></path>
                </svg>
              </div>
            </div>
          </div>

          <div class="bg-white rounded-lg shadow p-6">
            <div class="flex items-center">
              <div class="flex-1">
                <p class="text-sm text-gray-600 mb-1">Today's Orders</p>
                <p class="text-2xl font-bold text-gray-800">
                  {{ stats()!.todayOrders }}
                </p>
              </div>
              <div
                class="w-12 h-12 bg-blue-100 rounded-full flex items-center justify-center"
              >
                <svg
                  class="w-6 h-6 text-blue-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    stroke-linecap="round"
                    stroke-linejoin="round"
                    stroke-width="2"
                    d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z"
                  ></path>
                </svg>
              </div>
            </div>
          </div>

          <div class="bg-white rounded-lg shadow p-6">
            <div class="flex items-center">
              <div class="flex-1">
                <p class="text-sm text-gray-600 mb-1">Active Orders</p>
                <p class="text-2xl font-bold text-gray-800">
                  {{ stats()!.activeOrders }}
                </p>
              </div>
              <div
                class="w-12 h-12 bg-yellow-100 rounded-full flex items-center justify-center"
              >
                <svg
                  class="w-6 h-6 text-yellow-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    stroke-linecap="round"
                    stroke-linejoin="round"
                    stroke-width="2"
                    d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"
                  ></path>
                </svg>
              </div>
            </div>
          </div>

          <div class="bg-white rounded-lg shadow p-6">
            <div class="flex items-center">
              <div class="flex-1">
                <p class="text-sm text-gray-600 mb-1">Available Tables</p>
                <p class="text-2xl font-bold text-gray-800">
                  {{ stats()!.availableTables }}
                </p>
              </div>
              <div
                class="w-12 h-12 bg-purple-100 rounded-full flex items-center justify-center"
              >
                <svg
                  class="w-6 h-6 text-purple-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    stroke-linecap="round"
                    stroke-linejoin="round"
                    stroke-width="2"
                    d="M3 10h18M3 14h18m-9-4v8m-7 0h14a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z"
                  ></path>
                </svg>
              </div>
            </div>
          </div>
        </div>

        <!-- Popular Items & Recent Orders -->
        <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <!-- Popular Items -->
          <div class="bg-white rounded-lg shadow p-6">
            <h3 class="text-lg font-semibold text-gray-800 mb-4">
              Popular Items
            </h3>
            @if (stats()!.popularItems.length > 0) {
            <div class="space-y-3">
              @for (item of stats()!.popularItems; track item.name) {
              <div class="flex items-center justify-between">
                <div>
                  <p class="font-medium text-gray-800">{{ item.name }}</p>
                  <p class="text-sm text-gray-600">
                    {{ item.quantity }} orders
                  </p>
                </div>
                <span class="text-green-600 font-semibold"
                  >৳{{ item.revenue.toFixed(2) }}</span
                >
              </div>
              }
            </div>
            } @else {
            <p class="text-gray-500 text-center py-4">No data available</p>
            }
          </div>

          <!-- Recent Orders -->
          <div class="bg-white rounded-lg shadow p-6">
            <h3 class="text-lg font-semibold text-gray-800 mb-4">
              Recent Orders
            </h3>
            @if (stats()!.recentOrders.length > 0) {
            <div class="space-y-3">
              @for (order of stats()!.recentOrders; track order.id) {
              <div class="flex items-center justify-between">
                <div>
                  <p class="font-medium text-gray-800">
                    {{ order.orderNumber }}
                  </p>
                  <p class="text-sm text-gray-600">
                    {{ formatDate(order.createdAt) }}
                  </p>
                </div>
                <div class="text-right">
                  <p class="font-semibold text-gray-800">
                    ৳{{ order.totalAmount.toFixed(2) }}
                  </p>
                  <span
                    [class]="getStatusClass(order.status)"
                    class="text-xs px-2 py-1 rounded-full"
                  >
                    {{ order.status }}
                  </span>
                </div>
              </div>
              }
            </div>
            } @else {
            <p class="text-gray-500 text-center py-4">No orders yet</p>
            }
          </div>
        </div>
        }
      </div>
    </div>
  `,
  styles: [],
})
export class DashboardComponent implements OnInit {
  stats = signal<DashboardStats | null>(null);
  loading = signal(true);
  currentUser: any;

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    private signalRService: SignalRService
  ) {
    this.currentUser = this.authService.currentUser;
  }

  ngOnInit() {
    this.loadDashboard();
    this.signalRService.start();

    // Refresh dashboard when new order arrives
    this.signalRService.newOrder$.subscribe(() => {
      this.loadDashboard();
    });
  }

  loadDashboard() {
    this.apiService.get<DashboardStats>("/api/dashboard").subscribe({
      next: (data) => {
        this.stats.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error("Failed to load dashboard:", err);
        this.loading.set(false);
      },
    });
  }

  logout() {
    this.authService.logout();
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleTimeString("en-US", {
      hour: "2-digit",
      minute: "2-digit",
    });
  }

  getStatusClass(status: string): string {
    const classes: { [key: string]: string } = {
      Pending: "bg-yellow-100 text-yellow-800",
      Preparing: "bg-blue-100 text-blue-800",
      Ready: "bg-green-100 text-green-800",
      Served: "bg-gray-100 text-gray-800",
    };
    return classes[status] || "bg-gray-100 text-gray-800";
  }
}
