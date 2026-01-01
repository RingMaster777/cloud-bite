import { Routes } from "@angular/router";
import { authGuard } from "./core/guards/auth.guard";

export const routes: Routes = [
  {
    path: "login",
    loadComponent: () =>
      import("./features/auth/login/login.component").then(
        (m) => m.LoginComponent
      ),
  },
  {
    path: "register",
    loadComponent: () =>
      import("./features/auth/register/register.component").then(
        (m) => m.RegisterComponent
      ),
  },
  {
    path: "",
    canActivate: [authGuard],
    children: [
      {
        path: "dashboard",
        loadComponent: () =>
          import("./features/dashboard/dashboard.component").then(
            (m) => m.DashboardComponent
          ),
      },
      {
        path: "menu",
        loadComponent: () =>
          import("./features/menu/menu-list/menu-list.component").then(
            (m) => m.MenuListComponent
          ),
      },
      {
        path: "orders",
        loadComponent: () =>
          import("./features/orders/order-list/order-list.component").then(
            (m) => m.OrderListComponent
          ),
      },
      {
        path: "tables",
        loadComponent: () =>
          import("./features/tables/table-list/table-list.component").then(
            (m) => m.TableListComponent
          ),
      },
      {
        path: "",
        redirectTo: "dashboard",
        pathMatch: "full",
      },
    ],
  },
  {
    path: "**",
    redirectTo: "dashboard",
  },
];
