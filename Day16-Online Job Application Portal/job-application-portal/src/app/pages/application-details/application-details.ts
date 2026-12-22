import { Component, OnInit, inject } from '@angular/core';

import { ActivatedRoute, RouterLink } from '@angular/router';

import { CurrencyPipe, DatePipe, DecimalPipe, TitleCasePipe } from '@angular/common';

import { ApplicationService } from '../../services/application';
import { JobApplication } from '../../models/application.model';

import { ExperienceTypePipe } from './experience-type-pipe';

@Component({
  selector: 'app-application-details',
  imports: [RouterLink, CurrencyPipe, DatePipe, DecimalPipe, TitleCasePipe, ExperienceTypePipe],
  templateUrl: './application-details.html',
  styleUrl: './application-details.css',
})
export class ApplicationDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private applicationService = inject(ApplicationService);

  application?: JobApplication;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.application = this.applicationService.getApplicationById(id);
    }
  }
}
