import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClienteService } from '../../services/cliente.service';
import { ClienteStateService } from '../../services/cliente-state.service';
import { CarritoStateService } from '../../services/carrito-state.service';

@Component({
  selector: 'app-carrito',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './carrito.component.html',
  styleUrls: ['./carrito.component.css']
})
export class CarritoComponent implements OnInit {

  articulos: any[] = [];
  cliente: any = null;
  loading = true;
  total = 0;

  // Inyeccion de servicios
  private clienteService = inject(ClienteService);
  private clienteState = inject(ClienteStateService);
  private carritoState = inject(CarritoStateService);

  // funcion que se ejecuta al cargar el componente
  ngOnInit(): void {
    this.clienteState.cliente$.subscribe(cliente => {
      this.cliente = cliente;
      if (cliente) {
        this.cargarArticulos();
      }
    });
  }

  // Funcion para cargar los articulos y que a su vez es llamada en el ngOnInit
  cargarArticulos(): void {
    if (!this.cliente) return;

    this.loading = true;
    // Mandamos a llamar el metodo getArticulosByCliente de clienteService
    this.clienteService.getArticulosByCliente(this.cliente.id).subscribe({
      next: (data) => {
        this.articulos = data;
        this.calcularTotal();
        this.loading = false;
      },
      // En caso de error
      error: (err) => {
        console.error('Error al cargar el carrito:', err);
        this.loading = false;
      }
    });
  }

  // Funcion para mostrar el total de la compra
  calcularTotal(): void {
    this.total = this.articulos.reduce((sum, art) => sum + art.precio, 0);
  }

  // Funcion para eliminar un articulo asociado a un cliente
  eliminarArticulo(articuloId: number): void {
    if (!confirm('¿Deseas eliminar este artículo del carrito?')) return;

    // Mandamos a llamar el metodo eliminarArticuloCliente de clienteService
    this.clienteService.eliminarArticuloCliente(this.cliente.id, articuloId).subscribe({
      next: () => {
        this.articulos = this.articulos.filter(a => a.articuloId !== articuloId);
        this.calcularTotal();
        // Y se actualiza el contador descontando una unidad
        this.carritoState.actualizarContador(this.cliente.id);
      },
      // En caso de error
      error: (err) => console.error('Error al eliminar artículo:', err)
    });
  }

  // Funcion para eliminar todos los articulos asociados a un cliente
  // Y para simular la compra de los articulos en el carrito
  eliminarTodos(): void {
    if (!confirm('¿Deseas eliminar todos los artículos del carrito?')) return;

    // Mandamos a llamar el metodo eliminarTodosArticulosCliente de clienteService
    this.clienteService.eliminarTodosArticulosCliente(this.cliente.id).subscribe({
      next: () => {
        this.articulos = [];
        this.total = 0;
        // Limpia el contador a 0
        this.carritoState.limpiarContador();
        alert('Todos los artículos han sido eliminados del carrito.');
      },
      // En caso de error
      error: (err) => console.error('Error al eliminar todos los artículos:', err)
    });
  }

  // Funcion para eliminar la compra 
  finalizarCompra(): void {
    if (this.articulos.length === 0) {
      alert('Tu carrito está vacío.');
      return;
    }

    // Si se confirma la compra
    if (!confirm('¿Deseas finalizar tu compra?')) return;

    // Entonces mandamos a llamar el metodo eliminarTodosArticulosCliente de clienteService
    this.clienteService.eliminarTodosArticulosCliente(this.cliente.id).subscribe({
      next: () => {
        this.articulos = [];
        this.total = 0;
        // Limpia el contador a 0
        this.carritoState.limpiarContador();
        alert('¡Gracias por tu compra! 🎉');
      },
      // En caso de error
      error: (err) => console.error('Error al finalizar compra:', err)
    });
  }
}
