import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { LoginModel, SignupModel } from '../myservice';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Myservice } from '../myservice';
@Component({
  selector: 'app-login',
  imports: [CommonModule,FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login implements OnInit {
  isloggedin: boolean = false;
  isLoginFormVisible: boolean = true; // Variable to toggle between login and signup forms
  
  constructor (private myservice: Myservice, private router: Router) {}
  
  loginModel = new LoginModel();
  signupModel = new SignupModel(); // Add signup model
  
  @Output() loginEvent = new EventEmitter<string>();

  send (val:any) {
  this.loginEvent.emit(val);
  }
  Data:any;

 ngOnInit(): void {
     this.isloggedin = Boolean(sessionStorage.getItem("isLoggedin"))
     if (this.isloggedin) {
       this.router.navigate(['/home']);
     }
 }

  // Toggle between login and signup forms
  toggleForm() {
    this.isLoginFormVisible = !this.isLoginFormVisible;
  }

  onLoginSubmit(loginData: LoginModel) {
    console.log('Login attempt with data:', loginData);
    this.myservice.login(loginData).subscribe({
      next: (data) => {
        console.log('Login response:', data);
        this.Data = data.result;
        alert(data.response);
        if(data.response == 'Login Successfully !!'){
          this.send(true);
          sessionStorage.setItem("isLoggedin",'true');
          sessionStorage.setItem("number", this.Data.phoneNumber);
          this.router.navigate(['/home']);
        }
        else{
          this.send(false);
        }
      },
      error: (error) => {
        console.error('Login error:', error);
        alert('Login failed. Please check your connection and try again.');
        this.send(false);
      }
    })
  }

  // Handle signup form submission
  onSignupSubmit() {
    console.log('Signup attempt with data:', this.signupModel);
    this.myservice.signup(this.signupModel).subscribe({
      next: (data) => {
        console.log('Signup response:', data);
        alert(data.response);
        if(data.response && data.response.includes('successfully')) {
          // Switch to login form after successful signup
          this.isLoginFormVisible = true;
        }
      },
      error: (error) => {
        console.error('Signup error:', error);
        alert('Signup failed. Please check your connection and try again.');
      }
    })
  }
}



