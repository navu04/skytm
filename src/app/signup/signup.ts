import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, Validators } from '@angular/forms';
import { Myservice, SignupModel } from '../myservice';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-signup',
  imports: [FormsModule,CommonModule],
  providers: [Myservice],
  templateUrl: './signup.html',
  styleUrl: './signup.css'
})
export class Signup {
  signupModel = new SignupModel();
  //registerForm: FormGroup;
  submitted = false;

  constructor(private fb: FormBuilder, private myservice: Myservice) {
    // this.registerForm = this.fb.group({
    //   email: ['', [Validators.required, Validators.email]],
    //   phone: ['', [Validators.required, Validators.pattern(/^[0-9]{10}$/)]],
    //   gender: ['', Validators.required],
    //   username: ['', Validators.required],
    //   password: ['', [Validators.required, Validators.minLength(6)]],
    // });
  }

  // get f() {
  //   return this.registerForm.controls;
  // }

  onSubmit() {
    // this.submitted = true;
    // if (this.registerForm.invalid) {
    //   return;
    // }
    // console.log(this.registerForm.value); // handle valid form

    this.myservice.signup(this.signupModel).subscribe(data=> {
      alert(data.response);
    })
  }
  ngOnInit(){
    console.log("loading");
  }
}

