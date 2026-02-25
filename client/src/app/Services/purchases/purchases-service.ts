import { Injectable,inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { GiftPurchasersDTO, PurchaseFilter, PurchaseModel } from '../../Models/parchaces.model';


@Injectable({
  providedIn: 'root',
})
export class PurchasesService {
  http: HttpClient = inject(HttpClient);
  BASE_URL ='https://localhost:7263/api/purchase';

  parchaces: PurchaseModel[] = [];
  parchacesByGift: GiftPurchasersDTO[] = [];
  PurchaseFilter:PurchaseFilter={sortBy:undefined};


  getAllparchaces(filter: PurchaseFilter): Observable<PurchaseModel[]> {
    let url = this.BASE_URL;
    if (filter.sortBy) {
        // שים לב לסימן שאלה ולשם הפרמטר
        url = `${this.BASE_URL}?sortBy=${filter.sortBy}`;
    }
    return this.http.get<PurchaseModel[]>(url).pipe(
      tap({
        next: (items) => this.parchaces = items,
        error: () => this.parchaces = []
      })
     );
   }

  getPurchasesByGift(giftId: number): Observable<GiftPurchasersDTO[]> {
    return this.http.get<GiftPurchasersDTO[]>(`${this.BASE_URL}/gift/${giftId}`).pipe(
      tap({
        next: (items) => this.parchacesByGift = items,
        error: () => this.parchacesByGift = []
      })
     );
   }

   
   getMyPurchases(): Observable<PurchaseModel[]> {
    return this.http.get<PurchaseModel[]>(`${this.BASE_URL}/my-purchases`).pipe(
      tap({
        next: (items) => this.parchaces = items,
        error: () => this.parchaces = []
      })
     );
   }

   generateSalesReport(): Observable<Blob> {
    return this.http.get(`${this.BASE_URL}/report`, {
      responseType: 'blob'
    });
   }
  
}
