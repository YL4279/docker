import { Injectable,inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CategoryModel } from '../../Models/category.model';
import { Observable } from 'rxjs';


@Injectable({
  providedIn: 'root',
})
export class CategoryService {
  http:HttpClient = inject(HttpClient)
  BASE_URL:string = 'https://localhost:7263/api/Category'

  getAll(): Observable<CategoryModel[]>{
    return this.http.get<CategoryModel[]>(this.BASE_URL)
  }

  post(category: CategoryModel): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(this.BASE_URL, category);
  }

  delete(id: number): Observable<{ message: string }>{
    return this.http.delete<{ message: string }>(`${this.BASE_URL}/${id}`);
  }
   
}
