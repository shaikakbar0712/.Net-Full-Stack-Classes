import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { StudentCard } from '../student-card/student-card';
import { studentData } from '../../models/student-model';

@Component({
  imports: [RouterLink, StudentCard],
  selector: 'app-students',
  styleUrl: './students.css',
  templateUrl: './students.html',
})
export class Students {
  activatedRoute = inject(ActivatedRoute);

  allStudents = studentData;
  filteredStudents = studentData;

  constructor() {
    this.activatedRoute.queryParams.subscribe((params) => {
      const department = params['department'];

      if (department) {
        this.filteredStudents = this.allStudents.filter((items) => {
          return items.department === department;
        });
      } else {
        this.filteredStudents = this.allStudents;
      }
    });
  }
}
