import { Routes } from '@angular/router';
import { Register } from './Components/Feature/Auth/register/register';
import { Login } from './Components/Feature/Auth/login/login';
import { GiftList } from './Components/Feature/Gift/gift-list/gift-list';
import { SingleGift } from './Components/Feature/Gift/single-gift/single-gift';
import { Category } from './Components/Feature/Category/category/category';
import { adminGuard } from './Guards/admin.guard';
import { Donor } from './Components/Feature/Donor/donor/donor';
import { GiftManagement } from './Components/Feature/Gift/gift-management/gift-management';
import { Home } from './Components/home/home';
import { Cart } from './Components/Feature/Ticket/cart/cart';
import { MyParchace } from './Components/Feature/Ticket/my-parchace/my-parchace';
import { Raffele } from './Components/Feature/Gift/raffele/raffele';
import { Purchases } from './Components/Feature/Ticket/purchases/purchases';
import { Payment } from './Components/Feature/Ticket/payment/payment';

export const routes: Routes = [

    // 1. נתיב ריק: הצגת דף הבית
  { path: '', component: Home, pathMatch: 'full' },

  {path:'register',component:Register},

  {path:'login',component:Login},

  {path:'allGift',component:GiftList},

  {path:'gift/:id',component:SingleGift},

  {path:'categories',component:Category,canActivate: [adminGuard]},

  {path:'donors', component:Donor, canActivate: [adminGuard]},

  {path:'giftManagement', component:GiftManagement, canActivate: [adminGuard]},

  {path:'cart', component:Cart},

  {path:'payment', component:Payment},

  {path:'my-purchases', component:MyParchace},

  {path:'raffle',component:Raffele, canActivate: [adminGuard]},

  {path:'purchases',component:Purchases, canActivate: [adminGuard]},

  { path: '**', redirectTo: 'home' }
];
