import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import { ClienteCreateDTO, ClienteReadDTO } from '../Interfaces/Cliente';

@Injectable({
  providedIn: 'root'
})
export class ClienteService {

  private url = `${environment.apiUrl}/clientes`;
  private http = inject(HttpClient);

  // Consumo del endpoint para obtener los clientes
  getAll(): Observable<ClienteReadDTO[]> {
    return this.http.get<ClienteReadDTO[]>(this.url);
  }

  // Consumo del endpoint para obtener los articulos asociados a un cliente
  getArticulosByCliente(clienteId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.url}/${clienteId}/articulos`);
  }

  // Consumo del endpoint para crear un cliente
  create(cliente: ClienteCreateDTO): Observable<any> {
    return this.http.post(this.url, cliente);
  }

  // Consumo del endpoint para asociar un articulo a un cliente
  asociarArticulo(clienteId: number, articuloId: number): Observable<any> {
    return this.http.post(`${this.url}/${clienteId}/articulos/${articuloId}`, {});
  }

  // Consumo del endpoint para eliminar un solo articulo asociado a un cliente
  eliminarArticuloCliente(clienteId: number, articuloId: number): Observable<any> {
    return this.http.delete(`${this.url}/${clienteId}/articulos/${articuloId}`);
  }

  // Consumo del endpoint para eliminar todos los articulos asociados a un cliente
  // Y para simular la confirmacion de la compra de un cliente
  eliminarTodosArticulosCliente(clienteId: number): Observable<any> {
    return this.http.delete(`${this.url}/${clienteId}/articulos`);
  }
}
