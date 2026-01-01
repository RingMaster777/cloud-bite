import { CommonModule } from "@angular/common";
import { Component, computed, OnInit, signal } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { RouterLink } from "@angular/router";
import { ApiService } from "../../../core/services/api.service";
import { AuthService } from "../../../core/services/auth.service";

interface MenuItem {
  id: string;
  name: string;
  description: string;
  price: number;
  category: string;
  isAvailable: boolean;
  imageUrl?: string;
}

@Component({
  selector: "app-menu-list",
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
                class="text-blue-600 px-3 py-2 rounded-md font-medium"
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
        <div class="flex justify-between items-center mb-8">
          <h2 class="text-3xl font-bold text-gray-800">Menu Items</h2>
          <button
            (click)="showAddModal = true"
            class="bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700"
          >
            Add Menu Item
          </button>
        </div>

        <!-- Category Filter -->
        <div class="mb-6 flex space-x-2">
          @for (cat of categories; track cat) {
          <button
            (click)="selectedCategory.set(cat)"
            [class.bg-blue-600]="selectedCategory() === cat"
            [class.text-white]="selectedCategory() === cat"
            [class.bg-white]="selectedCategory() !== cat"
            [class.text-gray-700]="selectedCategory() !== cat"
            class="px-4 py-2 rounded-md hover:bg-blue-500 hover:text-white"
          >
            {{ cat }}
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
        <!-- Menu Grid -->
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          @for (item of filteredItems(); track item.id) {
          <div class="bg-white rounded-lg shadow p-6">
            @if (item.imageUrl) {
            <img
              [src]="item.imageUrl"
              [alt]="item.name"
              class="w-full h-48 object-cover rounded-md mb-4"
            />
            }
            <div class="flex justify-between items-start mb-2">
              <h3 class="text-lg font-semibold text-gray-800">
                {{ item.name }}
              </h3>
              <span
                [class]="
                  item.isAvailable
                    ? 'bg-green-100 text-green-800'
                    : 'bg-red-100 text-red-800'
                "
                class="text-xs px-2 py-1 rounded-full"
              >
                {{ item.isAvailable ? "Available" : "Unavailable" }}
              </span>
            </div>
            <p class="text-sm text-gray-600 mb-2">{{ item.description }}</p>
            <p class="text-sm text-gray-500 mb-3">{{ item.category }}</p>
            <div class="flex justify-between items-center">
              <span class="text-xl font-bold text-blue-600"
                >৳{{ item.price.toFixed(2) }}</span
              >
              <div class="space-x-2">
                <button
                  (click)="toggleAvailability(item)"
                  class="text-sm text-blue-600 hover:underline"
                >
                  {{ item.isAvailable ? "Mark Unavailable" : "Mark Available" }}
                </button>
                <button
                  (click)="editItem(item)"
                  class="text-sm text-gray-600 hover:underline"
                >
                  Edit
                </button>
              </div>
            </div>
          </div>
          } @empty {
          <div class="col-span-3 text-center py-12 text-gray-500">
            No menu items found. Add your first item!
          </div>
          }
        </div>
        }
      </div>

      <!-- Add/Edit Modal -->
      @if (showAddModal || editingItem()) {
      <div
        class="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 z-50"
      >
        <div class="bg-white rounded-lg p-8 max-w-md w-full">
          <h3 class="text-2xl font-bold mb-6">
            {{ editingItem() ? "Edit" : "Add" }} Menu Item
          </h3>
          <form (ngSubmit)="saveItem()">
            <div class="mb-4">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Name</label
              >
              <input
                [(ngModel)]="formData.name"
                name="name"
                required
                class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
            </div>
            <div class="mb-4">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Description</label
              >
              <textarea
                [(ngModel)]="formData.description"
                name="description"
                rows="3"
                class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              ></textarea>
            </div>
            <div class="mb-4">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Price</label
              >
              <input
                [(ngModel)]="formData.price"
                name="price"
                type="number"
                step="0.01"
                required
                class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
            </div>
            <div class="mb-4">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Category</label
              >
              <select
                [(ngModel)]="formData.category"
                name="category"
                required
                class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              >
                @for (cat of categories.slice(1); track cat) {
                <option [value]="cat">{{ cat }}</option>
                }
              </select>
            </div>
            <div class="mb-6">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Image URL (optional)</label
              >
              <input
                [(ngModel)]="formData.imageUrl"
                name="imageUrl"
                class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
            </div>
            <div class="flex space-x-4">
              <button
                type="submit"
                class="flex-1 bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700"
              >
                {{ editingItem() ? "Update" : "Add" }}
              </button>
              <button
                type="button"
                (click)="closeModal()"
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
export class MenuListComponent implements OnInit {
  items = signal<MenuItem[]>([]);
  loading = signal(true);
  showAddModal = false;
  editingItem = signal<MenuItem | null>(null);
  selectedCategory = signal("All");
  currentUser: any;

  categories = ["All", "Appetizers", "Mains", "Desserts", "Drinks"];

  formData = {
    name: "",
    description: "",
    price: 0,
    category: "Mains",
    imageUrl: "",
  };

  filteredItems = computed(() => {
    const category = this.selectedCategory();
    const allItems = this.items();

    if (category === "All") {
      return allItems;
    } else {
      return allItems.filter((item) => item.category === category);
    }
  });

  constructor(
    private apiService: ApiService,
    private authService: AuthService
  ) {
    this.currentUser = this.authService.currentUser;
  }

  ngOnInit() {
    this.loadItems();
  }

  loadItems() {
    this.apiService.get<MenuItem[]>("/api/menu-items").subscribe({
      next: (data) => {
        this.items.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error("Failed to load menu items:", err);
        this.loading.set(false);
      },
    });
  }

  editItem(item: MenuItem) {
    this.editingItem.set(item);
    this.formData = {
      name: item.name,
      description: item.description,
      price: item.price,
      category: item.category,
      imageUrl: item.imageUrl || "",
    };
  }

  saveItem() {
    const editing = this.editingItem();
    if (editing) {
      this.apiService
        .put(`/api/menu-items/${editing.id}`, this.formData)
        .subscribe({
          next: () => {
            this.loadItems();
            this.closeModal();
          },
        });
    } else {
      this.apiService
        .post<MenuItem>("/api/menu-items", this.formData)
        .subscribe({
          next: () => {
            this.loadItems();
            this.closeModal();
          },
        });
    }
  }

  toggleAvailability(item: MenuItem) {
    this.apiService
      .patch(`/api/menu-items/${item.id}/availability`, {
        isAvailable: !item.isAvailable,
      })
      .subscribe({
        next: () => {
          this.loadItems();
        },
      });
  }

  closeModal() {
    this.showAddModal = false;
    this.editingItem.set(null);
    this.formData = {
      name: "",
      description: "",
      price: 0,
      category: "Mains",
      imageUrl: "",
    };
  }

  logout() {
    this.authService.logout();
  }
}
