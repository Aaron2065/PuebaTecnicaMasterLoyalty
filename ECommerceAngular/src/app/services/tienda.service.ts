import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TiendaReadDTO } from '../Interfaces/Tienda';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TiendaService {
  
  private url = `${environment.apiUrl}/tiendas`;
  private http = inject(HttpClient);

  // Consumo del endpoint para obtener todas las tiendas
  getAll(): Observable<TiendaReadDTO[]> {
    return this.http.get<TiendaReadDTO[]>(this.url);
  }
}
