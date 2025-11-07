import { inject, Injectable } from '@angular/core';
import { environment } from '../environments/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ArticuloService {

  private url = `${environment.apiUrl}/articulos`;
  private http = inject(HttpClient);

  // Consumo del endpoint para obtener los articulos asociados a una tienda
  getByTienda(tiendaId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.url}/por-tienda/${tiendaId}`);
  }
}
