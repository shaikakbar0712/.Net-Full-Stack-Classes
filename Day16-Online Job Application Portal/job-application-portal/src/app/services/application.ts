import { Injectable } from '@angular/core';

import { JobApplication, NewJobApplication } from '../models/application.model';

@Injectable({
  providedIn: 'root',
})
export class ApplicationService {
  private applications: JobApplication[] = [];

  addApplication(application: NewJobApplication): JobApplication {
    const newApplication: JobApplication = {
      ...application,
      id: `${Date.now()}-${Math.random().toString(36).slice(2, 9)}`,
      submittedAt: new Date().toISOString(),
    };

    this.applications.push(newApplication);

    return newApplication;
  }

  getAllApplications(): JobApplication[] {
    return [...this.applications];
  }

  getApplicationById(id: string): JobApplication | undefined {
    return this.applications.find((application) => application.id === id);
  }

  deleteApplication(id: string): void {
    this.applications = this.applications.filter((application) => application.id !== id);
  }
}
