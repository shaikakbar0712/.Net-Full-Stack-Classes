import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  imports: [FormsModule],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  userDetails = {
    userName: '',
    password: '',
    role: '',
  };
  route = inject(Router);
  
  handleSubmit() {
    alert('Login Successful');
    console.log(this.userDetails);
    localStorage.setItem('token', 'akbarakbar');
    localStorage.setItem('role', this.userDetails.role);

    if (this.userDetails.role.includes('admin')) {
      setTimeout(() => {
        this.route.navigate(['/dashboard']);
      }, 3000);
    }
  }
}
