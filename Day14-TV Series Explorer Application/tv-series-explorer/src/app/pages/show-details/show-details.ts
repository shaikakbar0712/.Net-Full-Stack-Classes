import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show-model';

@Component({
  imports: [RouterLink],
  selector: 'app-show-details',
  templateUrl: './show-details.html'
})
export class ShowDetails implements OnInit {

  private route = inject(ActivatedRoute);
  private showService = inject(ShowService);

  show: Show | null = null;

  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!id) {
      this.errorMessage = 'Invalid show ID.';
      this.loading = false;
      return;
    }

    this.getShowDetails(id);
  }

  getShowDetails(id: number): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getShowById(id).subscribe({
      next: (data) => {
        this.show = data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load show details. Please try again.';
        this.loading = false;
      }
    });
  }
}
