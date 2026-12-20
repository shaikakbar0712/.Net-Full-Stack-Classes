import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'showStatus',
  standalone: true,
})
export class ShowStatusPipe implements PipeTransform {
  transform(status: string | null | undefined): string {
    if (!status) {
      return 'Unknown';
    }

    return status;
  }
}
