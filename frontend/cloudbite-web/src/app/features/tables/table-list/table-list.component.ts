import { CommonModule } from "@angular/common";
import { Component, OnInit, signal } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { RouterLink } from "@angular/router";
import { ApiService } from "../../../core/services/api.service";
import { AuthService } from "../../../core/services/auth.service";

interface Table {
  id: string;
  tableNumber: string;
  capacity: number;
  status: string;
}

@Component({
  selector: "app-table-list",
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
                class="text-gray-700 hover:text-blue-600 px-3 py-2 rounded-md font-medium"
                >Orders</a
              >
              <a
                routerLink="/tables"
                class="text-blue-600 px-3 py-2 rounded-md font-medium"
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
          <h2 class="text-3xl font-bold text-gray-800">Tables</h2>
          <button
            (click)="showAddModal = true"
            class="bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700"
          >
            Add Table
          </button>
        </div>

        @if (loading()) {
        <div class="text-center py-12">
          <div
            class="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"
          ></div>
        </div>
        } @else {
        <!-- Tables Grid -->
        <div class="grid grid-cols-1 md:grid-cols-3 lg:grid-cols-4 gap-6">
          @for (table of tables(); track table.id) {
          <div class="bg-white rounded-lg shadow p-6 text-center">
            <div
              class="w-16 h-16 mx-auto mb-4 rounded-full flex items-center justify-center"
              [class.bg-green-100]="table.status === 'Available'"
              [class.bg-red-100]="table.status === 'Occupied'"
              [class.bg-yellow-100]="table.status === 'Reserved'"
            >
              <svg
                class="w-8 h-8"
                [class.text-green-600]="table.status === 'Available'"
                [class.text-red-600]="table.status === 'Occupied'"
                [class.text-yellow-600]="table.status === 'Reserved'"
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
            <h3 class="text-xl font-bold text-gray-800 mb-2">
              Table {{ table.tableNumber }}
            </h3>
            <p class="text-sm text-gray-600 mb-3">
              Capacity: {{ table.capacity }} persons
            </p>
            <span
              [class]="getStatusClass(table.status)"
              class="inline-block px-3 py-1 rounded-full text-sm font-medium"
            >
              {{ table.status }}
            </span>
            <div class="mt-4 space-x-2">
              @if (table.status !== 'Available') {
              <button
                (click)="updateStatus(table.id, 'Available')"
                class="text-sm text-blue-600 hover:underline"
              >
                Mark Available
              </button>
              } @if (table.status === 'Available') {
              <button
                (click)="updateStatus(table.id, 'Occupied')"
                class="text-sm text-blue-600 hover:underline"
              >
                Mark Occupied
              </button>
              }
              <button
                (click)="editTable(table)"
                class="text-sm text-gray-600 hover:underline"
              >
                Edit
              </button>
            </div>
          </div>
          } @empty {
          <div class="col-span-4 text-center py-12 text-gray-500">
            No tables found. Add your first table!
          </div>
          }
        </div>
        }
      </div>

      <!-- Add/Edit Modal -->
      @if (showAddModal || editingTable()) {
      <div
        class="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 z-50"
      >
        <div class="bg-white rounded-lg p-8 max-w-md w-full">
          <h3 class="text-2xl font-bold mb-6">
            {{ editingTable() ? "Edit" : "Add" }} Table
          </h3>
          <form (ngSubmit)="saveTable()">
            <div class="mb-4">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Table Number</label
              >
              <input
                [(ngModel)]="formData.tableNumber"
                name="tableNumber"
                required
                class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                placeholder="1"
              />
            </div>
            <div class="mb-6">
              <label class="block text-gray-700 text-sm font-bold mb-2"
                >Capacity</label
              >
              <input
                [(ngModel)]="formData.capacity"
                name="capacity"
                type="number"
                min="1"
                required
                class="w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                placeholder="4"
              />
            </div>
            <div class="flex space-x-4">
              <button
                type="submit"
                class="flex-1 bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700"
              >
                {{ editingTable() ? "Update" : "Add" }}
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
export class TableListComponent implements OnInit {
  tables = signal<Table[]>([]);
  loading = signal(true);
  showAddModal = false;
  editingTable = signal<Table | null>(null);
  currentUser: any;

  formData = {
    tableNumber: "",
    capacity: 4,
  };

  constructor(
    private apiService: ApiService,
    private authService: AuthService
  ) {
    this.currentUser = this.authService.currentUser;
  }

  ngOnInit() {
    this.loadTables();
  }

  loadTables() {
    this.apiService.get<Table[]>("/api/tables").subscribe({
      next: (data) => {
        this.tables.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error("Failed to load tables:", err);
        this.loading.set(false);
      },
    });
  }

  editTable(table: Table) {
    this.editingTable.set(table);
    this.formData = {
      tableNumber: table.tableNumber,
      capacity: table.capacity,
    };
  }

  saveTable() {
    const editing = this.editingTable();
    if (editing) {
      this.apiService
        .put(`/api/tables/${editing.id}`, this.formData)
        .subscribe({
          next: () => {
            this.loadTables();
            this.closeModal();
          },
        });
    } else {
      this.apiService.post<Table>("/api/tables", this.formData).subscribe({
        next: () => {
          this.loadTables();
          this.closeModal();
        },
      });
    }
  }

  updateStatus(tableId: string, status: string) {
    this.apiService
      .patch(`/api/tables/${tableId}/status`, { status })
      .subscribe({
        next: () => {
          this.loadTables();
        },
      });
  }

  closeModal() {
    this.showAddModal = false;
    this.editingTable.set(null);
    this.formData = {
      tableNumber: "",
      capacity: 4,
    };
  }

  getStatusClass(status: string): string {
    const classes: { [key: string]: string } = {
      Available: "bg-green-100 text-green-800",
      Occupied: "bg-red-100 text-red-800",
      Reserved: "bg-yellow-100 text-yellow-800",
    };
    return classes[status] || "bg-gray-100 text-gray-800";
  }

  logout() {
    this.authService.logout();
  }
}
