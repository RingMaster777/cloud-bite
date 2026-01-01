import { HttpErrorResponse, HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { Router } from "@angular/router";
import { catchError, throwError } from "rxjs";

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let errorMessage = "An error occurred";

      if (error.error instanceof ErrorEvent) {
        // Client-side error
        errorMessage = error.error.message;
      } else {
        // Server-side error
        if (error.status === 401) {
          localStorage.removeItem("auth_token");
          router.navigate(["/login"]);
          errorMessage = "Unauthorized. Please login again.";
        } else if (error.status === 403) {
          errorMessage = "Access denied";
        } else if (error.error?.message) {
          errorMessage = error.error.message;
        } else {
          errorMessage = `Error: ${error.message}`;
        }
      }

      console.error("Error:", errorMessage);
      alert(errorMessage); // Simple error display - can be replaced with toast notification

      return throwError(() => new Error(errorMessage));
    })
  );
};
