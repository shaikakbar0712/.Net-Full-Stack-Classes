import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CurrencyPipe, DatePipe } from '@angular/common';

import { ApplicationService } from '../../services/application';
import { JobApplication } from '../../models/application.model';

@Component({
  selector: 'app-applications',
  imports: [RouterLink, CurrencyPipe, DatePipe],
  templateUrl: './applications.html',
  styleUrl: './applications.css',
})
export class Applications implements OnInit {
  private applicationService = inject(ApplicationService);

  applications: JobApplication[] = [];

  searchText = '';
  selectedJobRole = '';

  jobRoles = [
    'Frontend Developer',
    'Backend Developer',
    'Full Stack Developer',
    'Software Tester',
    'Data Analyst',
    'UI/UX Designer',
  ];

  ngOnInit(): void {
    this.loadApplications();
  }

  loadApplications(): void {
    this.applications = this.applicationService.getAllApplications();
  }

  get filteredApplications(): JobApplication[] {
    return this.applications.filter((application) => {
      const applicantName = application.personalInformation.fullName.toLowerCase();

      const searchMatch = applicantName.includes(this.searchText.toLowerCase().trim());

      const roleMatch =
        !this.selectedJobRole ||
        application.professionalInformation.jobRole === this.selectedJobRole;

      return searchMatch && roleMatch;
    });
  }

  deleteApplication(id: string): void {
    const confirmed = window.confirm('Are you sure you want to delete this application?');

    if (!confirmed) {
      return;
    }

    this.applicationService.deleteApplication(id);

    this.loadApplications();
  }
}
