import { inject, Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { ClienteService } from './cliente.service';

@Injectable({
  providedIn: 'root'
})
export class CarritoStateService {

  public contadorSubject = new BehaviorSubject<number>(0);
  contador$ = this.contadorSubject.asObservable();

  private clienteService = inject(ClienteService)

  // Metodo para actualizar el conador del carrito en el header
  actualizarContador(clienteId: number): void {
    this.clienteService.getArticulosByCliente(clienteId).subscribe({
      next: (articulos) => {
        this.contadorSubject.next(articulos.length);
      },
      error: (err) => {
        console.error('Error al actualizar contador del carrito:', err);
      }
    });
  }

  limpiarContador(): void {
    this.contadorSubject.next(0);
  }
}
