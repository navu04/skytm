import { Component } from '@angular/core';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Myservice } from '../myservice';
import { Router } from '@angular/router';
@Component({
  selector: 'app-home',
  imports: [CommonModule, ReactiveFormsModule,FormsModule],
  templateUrl: './home.html',
  styleUrls: ['./home.css']
})
export class Home {
  constructor (private myservice : Myservice, private router :Router) {}
  transactions:any=[];
  totalBalance: any;
  transactionId: any;
  ngOnInit(){
    let phoneNumber = <string>sessionStorage.getItem("number");
    if(!phoneNumber) {
      console.log("User not logged in");
      this.router.navigate(['/login']);
    }
    this.initializePage();

    this.myservice.totalBalance(phoneNumber).subscribe(data=>{
      this.totalBalance = data.result.amount;
      console.log(data);
    });

    
  }

  initializePage () {
    let phoneNumber = <string>sessionStorage.getItem("number");
     this.myservice.getTransactionHistory(phoneNumber).subscribe(data=>{
      this.transactions = data.result;  
      console.log(this.transactions);
    });
  }

  deleteTransaction(tId:string) {
    this.myservice.deleteTransaction(tId).subscribe(data=>{
     // this.transactionId = data.result.transactionId;
      this.initializePage();
      console.log(data);
    });
  }

  deleteAllTransactions(){
    let phoneNumber = <string>sessionStorage.getItem("number");
    this.myservice.deleteAllTransactions(phoneNumber).subscribe(data=>{
      this.initializePage();
      console.log(data);
    });
  }
}