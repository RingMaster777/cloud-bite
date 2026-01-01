import { CommonModule } from "@angular/common";
import { Component, computed, OnInit, signal } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { RouterLink } from "@angular/router";
import { ApiService } from "../../../core/services/api.service";
import { AuthService } from "../../../core/services/auth.service";
import { SignalRService } from "../../../core/services/signalr.service";

interface Order {
  id: string;
  orderNumber: string;
  tableId?: string;
  orderType: string;
  status: string;
  totalAmount: number;
  createdAt: string;
  orderItems: OrderItem[];
}

interface OrderItem {
  id: string;
  menuItemId: string;
  menuItemName: string;
  quantity: number;
  price: number;
}

interface MenuItem {
  id: string;
  name: string;
  price: number;
  category: string;
  isAvailable: boolean;
}

interface Table {
  id: string;
  tableNumber: string;
  status: string;
}

@Component({
  selector: "app-order-list",
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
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
                class="text-blue-600 px-3 py-2 rounded-md font-medium"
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
        <div class="flex justify-between items-center mb-8">
          <h2 class="text-3xl font-bold text-gray-800">Orders</h2>
          <button
            (click)="showCreateModal = true"
            class="bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700"
          >
            Create Order
          </button>
        </div>

        <!-- Status Filter -->
        <div class="mb-6 flex space-x-2">
          @for (stat of statuses; track stat) {
          <button
            (click)="selectedStatus.set(stat)"
            [class.bg-blue-600]="selectedStatus() === stat"
            [class.text-white]="selectedStatus() === stat"
            [class.bg-white]="selectedStatus() !== stat"
            [class.text-gray-700]="selectedStatus() !== stat"
            class="px-4 py-2 rounded-md hover:bg-blue-500 hover:text-white"
          >
            {{ stat }}
          </button>
          }
        </div>

        @if (loading()) {
        <div class="text-center py-12">
          <div
            class="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"
          ></div>
        </div>
        } @else {
        <!-- Orders Grid -->
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          @for (order of filteredOrders(); track order.id) {
          <div class="bg-white rounded-lg shadow p-6">
            <div class="flex justify-between items-start mb-4">
              <div>
                <h3 class="text-lg font-semibold text-gray-800">
                  {{ order.orderNumber }}
                </h3>
                <p class="text-sm text-gray-600">{{ order.orderType }}</p>
                <p class="text-xs text-gray-500">
                  {{ formatDate(order.createdAt) }}
                </p>
              </div>
              <span
                [class]="getStatusClass(order.status)"
                class="text-xs px-2 py-1 rounded-full"
              >
                {{ order.status }}
              </span>
            </div>

            <div class="border-t pt-3 mb-3">
              @for (item of order.orderItems; track item.id) {
              <div class="flex justify-between text-sm mb-1">
                <span class="text-gray-700"
                  >{{ item.quantity }}x {{ item.menuItemName }}</span
                >
                <span class="text-gray-600"
                  >৳{{ (item.quantity * item.price).toFixed(2) }}</span
                >
              </div>
              }
            </div>

            <div class="border-t pt-3 flex justify-between items-center">
              <span class="text-lg font-bold text-blue-600"
                >৳{{ order.totalAmount.toFixed(2) }}</span
              >
              @if (order.status !== 'Served' && order.status !== 'Cancelled') {
              <select
                (change)="updateStatus(order.id, $any($event.target).value)"
                [value]="order.status"
                class="text-sm border border-gray-300 rounded px-2 py-1"
              >
                <option value="Pending">Pending</option>
                <option value="Preparing">Preparing</option>
                <option value="Ready">Ready</option>
                <option value="Served">Served</option>
              </select>
              }
            </div>
          </div>
          } @empty {
          <div class="col-span-3 text-center py-12 text-gray-500">
            No orders found. Create your first order!
          </div>
          }
        </div>
        }
      </div>

      <!-- Create Order Modal -->
      @if (showCreateModal) {
      <div
        class="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 z-50 overflow-y-auto"
      >
        <div class="bg-white rounded-lg p-8 max-w-2xl w-full my-8">
          <h3 class="text-2xl font-bold mb-6">Create Order</h3>
          <form (ngSubmit)="createOrder()">
            <div class="mb-4">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Order Type</label
              >
              <select
                [(ngModel)]="newOrder.orderType"
                name="orderType"
                required
                class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              >
                <option value="DineIn">Dine In</option>
                <option value="Takeaway">Takeaway</option>
                <option value="Delivery">Delivery</option>
              </select>
            </div>

            @if (newOrder.orderType === 'DineIn') {
            <div class="mb-4">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Table</label
              >
              <select
                [(ngModel)]="newOrder.tableId"
                name="tableId"
                class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              >
                <option [value]="null">Select table</option>
                @for (table of availableTables(); track table.id) {
                <option [value]="table.id">
                  Table {{ table.tableNumber }}
                </option>
                }
              </select>
            </div>
            }

            <div class="mb-4">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Add Items</label
              >
              <div class="border rounded-md p-4 max-h-64 overflow-y-auto">
                @for (item of availableMenuItems(); track item.id) {
                <div class="flex items-center justify-between mb-3">
                  <div class="flex-1">
                    <p class="font-medium text-gray-800">{{ item.name }}</p>
                    <p class="text-sm text-gray-600">
                      ৳{{ item.price.toFixed(2) }} - {{ item.category }}
                    </p>
                  </div>
                  <div class="flex items-center space-x-2">
                    <button
                      type="button"
                      (click)="decrementItem(item.id)"
                      class="w-8 h-8 bg-gray-200 rounded hover:bg-gray-300"
                    >
                      -
                    </button>
                    <span class="w-8 text-center">{{
                      getItemQuantity(item.id)
                    }}</span>
                    <button
                      type="button"
                      (click)="incrementItem(item.id)"
                      class="w-8 h-8 bg-blue-600 text-white rounded hover:bg-blue-700"
                    >
                      +
                    </button>
                  </div>
                </div>
                }
              </div>
            </div>

            <div class="mb-6 p-4 bg-gray-100 rounded-md">
              <div class="flex justify-between text-lg font-bold">
                <span>Total:</span>
                <span class="text-blue-600"
                  >৳{{ calculateTotal().toFixed(2) }}</span
                >
              </div>
            </div>

            <div class="flex space-x-4">
              <button
                type="submit"
                [disabled]="newOrder.items.length === 0"
                class="flex-1 bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700 disabled:opacity-50"
              >
                Create Order
              </button>
              <button
                type="button"
                (click)="closeCreateModal()"
                class="flex-1 bg-gray-300 text-gray-700 px-4 py-2 rounded-md hover:bg-gray-400"
              >
                Cancel
              </button>
            </div>
          </form>
        </div>
      </div>
      }
    </div>
  `,
  styles: [],
})
export class OrderListComponent implements OnInit {
  orders = signal<Order[]>([]);
  menuItems = signal<MenuItem[]>([]);
  tables = signal<Table[]>([]);
  loading = signal(true);
  showCreateModal = false;
  selectedStatus = signal("All");
  currentUser: any;

  statuses = ["All", "Pending", "Preparing", "Ready", "Served"];

  newOrder = {
    orderType: "DineIn",
    tableId: null as string | null,
    items: [] as { menuItemId: string; quantity: number }[],
  };

  filteredOrders = computed(() => {
    const status = this.selectedStatus();
    const allOrders = this.orders();
    return status === "All"
      ? allOrders
      : allOrders.filter((o) => o.status === status);
  });

  availableMenuItems = computed(() => {
    return this.menuItems().filter((item) => item.isAvailable);
  });

  availableTables = computed(() => {
    return this.tables().filter((table) => table.status === "Available");
  });

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    private signalRService: SignalRService
  ) {
    this.currentUser = this.authService.currentUser;
  }

  ngOnInit() {
    this.loadOrders();
    this.loadMenuItems();
    this.loadTables();

    // Listen for real-time updates
    this.signalRService.newOrder$.subscribe(() => {
      this.loadOrders();
    });

    this.signalRService.orderStatusChanged$.subscribe(() => {
      this.loadOrders();
    });
  }

  loadOrders() {
    this.apiService.get<Order[]>("/api/orders").subscribe({
      next: (data) => {
        this.orders.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error("Failed to load orders:", err);
        this.loading.set(false);
      },
    });
  }

  loadMenuItems() {
    this.apiService.get<MenuItem[]>("/api/menu-items").subscribe({
      next: (data) => {
        this.menuItems.set(data);
      },
    });
  }

  loadTables() {
    this.apiService.get<Table[]>("/api/tables").subscribe({
      next: (data) => {
        this.tables.set(data);
      },
    });
  }

  getItemQuantity(menuItemId: string): number {
    const item = this.newOrder.items.find((i) => i.menuItemId === menuItemId);
    return item ? item.quantity : 0;
  }

  incrementItem(menuItemId: string) {
    const item = this.newOrder.items.find((i) => i.menuItemId === menuItemId);
    if (item) {
      item.quantity++;
    } else {
      this.newOrder.items.push({ menuItemId, quantity: 1 });
    }
  }

  decrementItem(menuItemId: string) {
    const item = this.newOrder.items.find((i) => i.menuItemId === menuItemId);
    if (item) {
      item.quantity--;
      if (item.quantity === 0) {
        this.newOrder.items = this.newOrder.items.filter(
          (i) => i.menuItemId !== menuItemId
        );
      }
    }
  }

  calculateTotal(): number {
    return this.newOrder.items.reduce((total, item) => {
      const menuItem = this.menuItems().find((m) => m.id === item.menuItemId);
      return total + (menuItem ? menuItem.price * item.quantity : 0);
    }, 0);
  }

  createOrder() {
    const payload = {
      orderType: this.newOrder.orderType,
      tableId: this.newOrder.tableId,
      items: this.newOrder.items,
    };

    this.apiService.post("/api/orders", payload).subscribe({
      next: () => {
        this.loadOrders();
        this.closeCreateModal();
      },
    });
  }

  updateStatus(orderId: string, newStatus: string) {
    this.apiService
      .patch(`/api/orders/${orderId}/status`, { status: newStatus })
      .subscribe({
        next: () => {
          this.loadOrders();
        },
      });
  }

  closeCreateModal() {
    this.showCreateModal = false;
    this.newOrder = {
      orderType: "DineIn",
      tableId: null,
      items: [],
    };
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleString("en-US", {
      month: "short",
      day: "numeric",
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
      Cancelled: "bg-red-100 text-red-800",
    };
    return classes[status] || "bg-gray-100 text-gray-800";
  }

  logout() {
    this.authService.logout();
  }
}
