import { Component, OnInit, inject } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ClienteService } from '../../../services/cliente.service';
import { ClienteStateService } from '../../../services/cliente-state.service';
import { CarritoStateService } from '../../../services/carrito-state.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './header.component.html',
  styleUrl: './header.component.css'
})
export class HeaderComponent implements OnInit {

  contador = 0;
  cliente: any = null;

  // Inyeccion de servicios
  private router = inject(Router);
  private clienteState = inject(ClienteStateService);
  private carritoState = inject(CarritoStateService);

  // funcion que se ejecuta al cargar el componente
  ngOnInit(): void {
    this.clienteState.cliente$.subscribe(cliente => {
      this.cliente = cliente;

      if (cliente) {
        // Actualiza el contador
        this.carritoState.actualizarContador(cliente.id);
      } else {
        // Limpia el contador a 0
        this.carritoState.limpiarContador();
      }
    });

    this.carritoState.contador$.subscribe(contador => {
      this.contador = contador;
    });
  }

  // Funcion para redirigir al carrito de compras
  verCarrito(): void {
    this.router.navigate(['/carrito']);
  }

  // Funcion para salir a la pagina inicial 
  logout(): void {
    this.clienteState.clearCliente();
    this.carritoState.limpiarContador();
    this.router.navigate(['/login']);
  }
}
