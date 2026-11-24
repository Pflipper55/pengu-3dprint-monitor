export type PrinterConnectionState = 'Connecting' | 'Online' | 'Printing' | 'Offline' | 'Unknown';

export interface PrinterStatusUpdate {
  id: string;
  status: PrinterConnectionState;
  version: number;
}
