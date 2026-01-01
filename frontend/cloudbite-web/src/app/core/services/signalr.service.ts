import { Injectable } from "@angular/core";
import * as signalR from "@microsoft/signalr";
import { Subject } from "rxjs";
import { environment } from "../../../environments/environment";
import { AuthService } from "./auth.service";

@Injectable({ providedIn: "root" })
export class SignalRService {
  private hubConnection?: signalR.HubConnection;
  private newOrderSubject = new Subject<any>();
  private orderStatusChangedSubject = new Subject<any>();

  newOrder$ = this.newOrderSubject.asObservable();
  orderStatusChanged$ = this.orderStatusChangedSubject.asObservable();

  constructor(private authService: AuthService) {}

  start() {
    if (this.hubConnection?.state === signalR.HubConnectionState.Connected) {
      return;
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/orders`, {
        accessTokenFactory: () => this.authService.getToken() || "",
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => {
        console.log("SignalR Connected");
        this.registerHandlers();
      })
      .catch((err) => console.error("SignalR Connection Error:", err));
  }

  private registerHandlers() {
    this.hubConnection?.on("NewOrder", (order: any) => {
      console.log("New order received:", order);
      this.newOrderSubject.next(order);
    });

    this.hubConnection?.on("OrderStatusChanged", (data: any) => {
      console.log("Order status changed:", data);
      this.orderStatusChangedSubject.next(data);
    });
  }

  stop() {
    this.hubConnection?.stop();
  }
}
