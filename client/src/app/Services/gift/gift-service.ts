import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { GiftFilter, GiftFilterAdmin, giftModel } from '../../Models/gift.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class GiftService {
  http: HttpClient = inject(HttpClient)
  BASE_URL: string = 'https://localhost:7263/api/Gift'

  getAll(filter: GiftFilter): Observable<giftModel[]> {

    let params = new HttpParams()

    if (filter.category)
      params = params.set('category', filter.category)

    if (filter.ticketPrice)
      params = params.set('ticketPrice', filter.ticketPrice.toString())

    return this.http.get<giftModel[]>(this.BASE_URL, { params: params })
  }

  getAdminGifts(filter: GiftFilterAdmin): Observable<giftModel[]> {
    let params = new HttpParams()

    if (filter.name)
      params = params.set('name', filter.name)

    if (filter.donor)
      params = params.set('donor', filter.donor)

    if (filter.minPurchases)
      params = params.set('minPurchases', filter.minPurchases.toString())
    return this.http.get<giftModel[]>(this.BASE_URL + '/Manager', { params: params })
  }

  postGift(gift: giftModel): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(this.BASE_URL, gift)
  }

  updateGift(gift: giftModel): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(`${this.BASE_URL}/${gift.id}`, gift)
  }

  deleteGift(id: number): Observable<void> {
    return this.http.delete<void>(`${this.BASE_URL}/${id}`)
  }

  getGiftById(id: number): Observable<giftModel> {
    return this.http.get<giftModel>(`${this.BASE_URL}/${id}`)
  }

  performRaffle(id: number): Observable<giftModel> {
    return this.http.post<giftModel>(`${this.BASE_URL}/raffle/${id}`, {id: id})
  }

  generateReport(): Observable<Blob> {
    return this.http.get(`${this.BASE_URL}/report`, {
      responseType: 'blob'
    });
  }
 
}
