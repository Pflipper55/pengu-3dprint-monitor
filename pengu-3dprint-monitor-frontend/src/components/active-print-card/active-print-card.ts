import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { CardModule } from '@openng/optimus-ui/card';
import { ProgressBarModule } from '@openng/optimus-ui/progressbar';
import { TagModule } from '@openng/optimus-ui/tag';
import { PrintProgressUpdate } from '../../models/printer/print-progress-update';

@Component({
  selector: 'app-active-print-card',
  standalone: true,
  imports: [CardModule, ProgressBarModule, TagModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './active-print-card.html',
})
export class ActivePrintCard {
  @Input({ required: true }) public print!: PrintProgressUpdate;
}
