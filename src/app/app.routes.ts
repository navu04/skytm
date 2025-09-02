import { Routes } from '@angular/router';
import { Login } from './login/login';
import { Signup } from './signup/signup';
import { Home } from './home/home';
import { AddMoney } from './add-money/add-money';
import { TransferMoney } from './transfer-money/transfer-money';


export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component:Login},
  { path: 'signup', component:Signup },
  { path: 'home', component: Home },
  { path: 'add-money', component: AddMoney },
  { path: 'transfer-money', component: TransferMoney }

];