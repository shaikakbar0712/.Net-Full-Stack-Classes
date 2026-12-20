import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortDescription',
  standalone: true,
})
export class ShortDescriptionPipe implements PipeTransform {
  transform(description: string | null | undefined): string {
    if (!description) {
      return 'No description available.';
    }

    const plainText = description
      .replace(/<[^>]*>/g, '')
      .replace(/\s+/g, ' ')
      .trim();

    if (plainText.length <= 120) {
      return plainText;
    }

    return plainText.substring(0, 120) + '...';
  }
}
