import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class Myservice {
  constructor(private http: HttpClient) { }
  // url = 'https://skytm-api.azurewebsites.net';
  url = 'http://localhost:5184';
  signup(data:SignupModel):Observable<any>{
    console.log(data);
    return this.http.post<any>(this.url +'/api/Auth/Register', data);
  }

  login(data:LoginModel):Observable<any>{
    return this.http.post<any>(this.url +'/api/Auth/login', data);
  }
  
  addMoney(data:AddMoneyModel){
    return this.http.post<any>(this.url+'/api/Wallet/add',data);
  }

  getTransactionHistory(phoneNumber: any) {
    return this.http.get<any>(this.url+'/api/Wallet/History?phoneNumber='+phoneNumber);
  }

  sendMoney(data:any)
  {
    console.log('Sending money:sdfdsfsd', data);
    return this.http.post<any>(this.url+'/api/Wallet/transfer',data)
  }

  totalBalance(phoneNumber: any) {
    return this.http.get<any>(this.url+'/api/Transaction/balance?phoneNumber='+phoneNumber);
  }

  deleteTransaction(transactionId: any):Observable<any> {
    return this.http.delete<any>(this.url+'/api/Transaction/DeleteTransactionById?tid='+transactionId);
  }
  deleteAllTransactions(phoneNumber : any):Observable<any>{
    return this.http.delete<any>(this.url+'/api/Transaction/history?phoneNumber='+phoneNumber);
  }

  getUserList():Observable<any>{
    return this.http.get<any>(this.url+'/api/User/basic-list');
  }
}

export class SignupModel {
  username : string | undefined;
  email : string | undefined;
  phoneNumber : string | undefined;
  gender: string | undefined;
  password: string | undefined;
  
}

export class LoginModel {
  phoneNumber: string | undefined;
  password: string | undefined;
}

export class Result {
  userID: number | undefined;
  username : string | undefined;
  email : string | undefined;
  phoneNumber : string | undefined;
  gender: string | undefined;
  password: string | undefined;
  amount: number | undefined;
  createDate : string | undefined;
}

export class AddMoneyModel {
  phoneNumber : string | undefined;
  amount: number | undefined;
}

