import { Service, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { environment } from '../environments/environment';
import { PrintJobRemovedUpdate } from '../models/printer/print-job-removed-update';
import { PrintProgressUpdate } from '../models/printer/print-progress-update';

@Service()
export class PrintProgressService {
  public readonly activePrints = signal<Record<string, PrintProgressUpdate>>({});

  private readonly connection: HubConnection = new HubConnectionBuilder()
    .withUrl(`${environment.apiUrl}/hubs/print-progress`)
    .withAutomaticReconnect()
    .build();
  private readonly versions: Record<string, number> = {};
  private shouldConnect = false;
  private retryTimer: ReturnType<typeof setTimeout> | null = null;

  constructor() {
    this.connection.on('PrintProgressChanged', (update: PrintProgressUpdate) => {
      this.applyProgress(update);
    });
    this.connection.on('PrintJobRemoved', (update: PrintJobRemovedUpdate) => {
      this.applyRemoval(update);
    });
    this.connection.onreconnecting(() => this.clearProgress());
    this.connection.onreconnected(() => void this.refreshActivePrints());
    this.connection.onclose((error) => {
      this.clearProgress();
      if (error) {
        console.error('Print progress WebSocket closed.', error);
      }

      this.scheduleReconnect();
    });
  }

  public connect(): void {
    this.shouldConnect = true;
    if (this.connection.state === HubConnectionState.Connected) {
      void this.refreshActivePrints();
      return;
    }

    if (this.connection.state !== HubConnectionState.Disconnected) {
      return;
    }

    void this.connection
      .start()
      .then(() => this.refreshActivePrints())
      .catch((error: unknown) => {
        console.error('Could not connect to print progress WebSocket.', error);
        this.scheduleReconnect();
      });
  }

  public disconnect(): void {
    this.shouldConnect = false;
    if (this.retryTimer !== null) {
      clearTimeout(this.retryTimer);
      this.retryTimer = null;
    }

    this.clearProgress();
    if (this.connection.state !== HubConnectionState.Disconnected) {
      void this.connection.stop().catch((error: unknown) => {
        console.error('Could not stop print progress WebSocket.', error);
      });
    }
  }

  private async refreshActivePrints(): Promise<void> {
    try {
      const updates = await this.connection.invoke<PrintProgressUpdate[]>('GetActivePrints');
      updates.forEach((update) => this.applyProgress(update));
    } catch (error) {
      console.error('Could not load active print jobs.', error);
    }
  }

  private applyProgress(update: PrintProgressUpdate): void {
    if (update.version < (this.versions[update.id] ?? -1)) {
      return;
    }

    this.versions[update.id] = update.version;
    this.activePrints.update((activePrints) => ({
      ...activePrints,
      [update.id]: update,
    }));
  }

  private applyRemoval(update: PrintJobRemovedUpdate): void {
    if (update.version < (this.versions[update.id] ?? -1)) {
      return;
    }

    this.versions[update.id] = update.version;
    this.activePrints.update((activePrints) => {
      const remainingPrints = { ...activePrints };
      delete remainingPrints[update.id];
      return remainingPrints;
    });
  }

  private clearProgress(): void {
    for (const printerId of Object.keys(this.versions)) {
      delete this.versions[printerId];
    }
    this.activePrints.set({});
  }

  private scheduleReconnect(): void {
    if (!this.shouldConnect || this.retryTimer !== null) {
      return;
    }

    this.retryTimer = setTimeout(() => {
      this.retryTimer = null;
      this.connect();
    }, 5000);
  }
}
