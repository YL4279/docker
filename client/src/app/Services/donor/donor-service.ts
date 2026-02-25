import { inject, Injectable } from '@angular/core';
import { HttpClient,HttpParams} from '@angular/common/http';
import { DonorFilter, DonorModel } from '../../Models/donor.model';
import { Observable } from 'rxjs';


@Injectable({
  providedIn: 'root',
})
export class DonorService {
  
  http:HttpClient = inject(HttpClient)
  BASE_URL:string= 'https://localhost:7263/api/Donor'
  

  getAll(filter:DonorFilter): Observable<DonorModel[]>{
    let params: HttpParams = new HttpParams()

    if(filter.name)
      params = params.set('name',filter.name)

    if(filter.email)
      params = params.set('email',filter.email)

    if(filter.giftname)
      params = params.set('giftname',filter.giftname)
    return this.http.get<DonorModel[]>(this.BASE_URL,{params:params})
    }

  post(donor:DonorModel):Observable<{ message: string }>{
    return this.http.post<{ message: string }>(this.BASE_URL ,donor)
  }

  update(donor:DonorModel):Observable<DonorModel>{
    return this.http.put<DonorModel>(`${this.BASE_URL}/${donor.id}` ,donor)
  }

  getById(id:number):Observable<DonorModel>{
    return this.http.get<DonorModel>(this.BASE_URL + '/'+ id)
  }

  delete(id: number):Observable<void>{
    return this.http.delete<void>(`${this.BASE_URL}/${id}`)
  }
}
