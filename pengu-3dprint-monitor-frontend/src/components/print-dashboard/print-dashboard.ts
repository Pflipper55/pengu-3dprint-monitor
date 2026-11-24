import { ChangeDetectionStrategy, Component, computed, inject, OnDestroy, OnInit } from '@angular/core';
import { MessageModule } from '@openng/optimus-ui/message';
import { ActivePrintCard } from '../active-print-card/active-print-card';
import { PrintProgressService } from '../../services/print-progress-service';

@Component({
  selector: 'app-print-dashboard',
  standalone: true,
  imports: [ActivePrintCard, MessageModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './print-dashboard.html',
})
export class PrintDashboard implements OnInit, OnDestroy {
  public readonly printProgressService = inject(PrintProgressService);
  public readonly activePrints = computed(() =>
    Object.values(this.printProgressService.activePrints()).sort((left, right) =>
      left.printerName.localeCompare(right.printerName),
    ),
  );

  public ngOnInit(): void {
    this.printProgressService.connect();
  }

  public ngOnDestroy(): void {
    this.printProgressService.disconnect();
  }
}
