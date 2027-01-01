import { Component } from '@angular/core';
import { ChildComponent } from '../child-component/child-component';
import { FormsModule } from '@angular/forms';
@Component({
  imports: [ChildComponent, FormsModule],
  selector: 'app-parent-component',
  styleUrl: './parent-component.css',
  templateUrl: './parent-component.html',
})
export class ParentComponent {
  studentDetails = {
    name: 'akbar',
    phoneNo: 4567898765,
    email: 'akbar@gmail.com',
  };
  skills = ['js', 'ts', 'Angular'];

  message = '';
  receiveData(data: string) {
    this.message = data;
  }
}
