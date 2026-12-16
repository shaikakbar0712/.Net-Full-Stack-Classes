import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { studentData } from '../../models/student-model';
import { StudentType } from '../types/StudentType';

@Component({
  imports: [],
  selector: 'app-student-details',
  templateUrl: './student-details.html',
  styleUrl: './student-details.css',
})
export class StudentDetails {
  activatedRoute = inject(ActivatedRoute);

  studentDetails?: StudentType;

  constructor() {
    this.activatedRoute.params.subscribe((params) => {
      const id= Number(params['id']);

      this.studentDetails = studentData.find((item) => {
        return item.id === id;
      });
    });
  }
}
