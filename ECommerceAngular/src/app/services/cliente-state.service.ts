import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { ClienteReadDTO } from '../Interfaces/Cliente';

@Injectable({
  providedIn: 'root'
})
export class ClienteStateService {

  public clienteSubject = new BehaviorSubject<ClienteReadDTO | null>(this.obtenerClienteLocal());
  cliente$ = this.clienteSubject.asObservable();

  // Verifica si estamos en navegador antes de acceder a localStorage
  private obtenerClienteLocal(): ClienteReadDTO | null {
    if (typeof window !== 'undefined' && typeof localStorage !== 'undefined') {
      const clienteGuardado = localStorage.getItem('cliente');
      return clienteGuardado ? JSON.parse(clienteGuardado) : null;
    }
    return null;
  }

  // Actualiza el estado y localStorage
  setCliente(cliente: ClienteReadDTO): void {
    this.clienteSubject.next(cliente);
    if (typeof window !== 'undefined' && typeof localStorage !== 'undefined') {
      localStorage.setItem('cliente', JSON.stringify(cliente));
    }
  }

  // Elimina sesion del cliente
  clearCliente(): void {
    this.clienteSubject.next(null);
    if (typeof window !== 'undefined' && typeof localStorage !== 'undefined') {
      localStorage.removeItem('cliente');
    }
  }
}