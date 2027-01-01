import { Component } from '@angular/core';
import { FormsChild } from '../forms-child/forms-child';

@Component({
  imports: [FormsChild],
  selector: 'app-form-details',
  styleUrl: './form-details.css',
  templateUrl: './form-details.html',
})
export class FormDetails {
  firstName = '';
  email = '';

  getDetails(data: { firstName: string; email: string }) {
    this.firstName = data.firstName;
    this.email = data.email;
  }
}
