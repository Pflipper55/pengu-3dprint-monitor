export interface PrintProgressUpdate {
  id: string;
  printerName: string;
  currentFileName: string;
  progress: number;
  currentLayer: number;
  totalLayers: number;
  remainingMinutes: number;
  version: number;
}
