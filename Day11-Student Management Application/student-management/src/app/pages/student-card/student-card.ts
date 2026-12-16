//reusable component student
import { Component, Input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { StudentType } from '../types/StudentType';

@Component({
  imports: [RouterLink],
  selector: 'app-student-card',
  styleUrl: './student-card.css',
  templateUrl: './student-card.html',
})
export class StudentCard {
  // student variable
  @Input() student!: StudentType;
}
