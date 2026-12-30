
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Product } from '../models/product';

export interface ProductResponse {
  totalRecords: number;
  products: Product[];
}


@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private apiUrl = 'https://localhost:7187/api/Product';
  constructor(private http: HttpClient) { }

  importExcel(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post(
      `${this.apiUrl}/import-excel`,
      formData
    );
  }

  getAllProducts(): Observable<ProductResponse> {
    return this.http.get<ProductResponse>(this.apiUrl);
  }

  getDuplicateProducts(): Observable<ProductResponse> {
    return this.http.get<ProductResponse>(`${this.apiUrl}/duplicates`);
  }

  removeDuplicateProducts(): Observable<any> {
    return this.http.delete(`${this.apiUrl}/remove-duplicates`);
  }
}
