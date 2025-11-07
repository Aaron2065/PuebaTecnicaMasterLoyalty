import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ArticuloService } from '../../services/articulo.service';
import { ClienteService } from '../../services/cliente.service';
import { ClienteStateService } from '../../services/cliente-state.service';

import { CommonModule } from '@angular/common';
import { CarritoStateService } from '../../services/carrito-state.service';

@Component({
  selector: 'app-listado-articulo',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './listado-articulo.component.html',
  styleUrls: ['./listado-articulo.component.css']
})
export class ListadoArticuloComponent implements OnInit {

  articulos: any[] = [];
  loading = true;
  tiendaId!: number;

  // Inyeccion de servicios
  private route = inject(ActivatedRoute);
  private articuloService = inject(ArticuloService);
  private clienteService = inject(ClienteService);
  private clienteState = inject(ClienteStateService);
  private carritoState = inject(CarritoStateService);

  // funcion que se ejecuta al cargar el componente
  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.tiendaId = +params['id'];
      this.cargarArticulos();
    });
  }

  // Funcion para cargar articulos y que a su vez es mandada a llamar en en ngOnInit para que se inicialicen los productos
  cargarArticulos(): void {
    this.loading = true;
    this.articuloService.getByTienda(this.tiendaId).subscribe({
      next: data => {
        this.articulos = data;
        this.loading = false;
      },
      // En caso de error
      error: err => {
        console.error('Error al cargar artículos:', err);
        this.loading = false;
      }
    });
  }

  // Funcion para agregar un producto al carrito de compras
  agregarAlCarrito(articulo: any): void {
    const cliente = this.clienteState.clienteSubject.value;
    if (!cliente) {
      alert('Debes iniciar sesion para agregar articulos al carrito');
      return;
    }

    this.clienteService.asociarArticulo(cliente.id, articulo.id).subscribe({
      next: () => {
        // Actualiza el contador
        this.carritoState.actualizarContador(cliente.id);
      },
      // En caso de error
      error: (err) => {
        console.error('Error al agregar al carrito:', err);
      }
    });
  }
}
