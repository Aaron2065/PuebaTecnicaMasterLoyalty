import { Component, inject, OnInit } from '@angular/core';
import { TiendaReadDTO } from '../../Interfaces/Tienda';
import { TiendaService } from '../../services/tienda.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-listado-tienda',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './listado-tienda.component.html',
  styleUrl: './listado-tienda.component.css'
})
export class ListadoTiendaComponent implements OnInit{
  tiendas: TiendaReadDTO[] = [];
  loading = true;

  // Inyectamos el servicio de tienda y router
  private tiendaService = inject(TiendaService);
  private router = inject(Router);

  // funcion que se ejecuta al cargar el componente
  ngOnInit(): void {
    this.tiendaService.getAll().subscribe({
      next: (data) => {
        this.tiendas = data;
        this.loading = false;
      },
      // En caso de error
      error: (err) => {
        console.error('Error cargando tiendas:', err);
        this.loading = false;
      }
    });
  }

  // Funcion para redirigir y ver los articulos asociados a esa tienda
  verArticulos(tienda: TiendaReadDTO) {
    this.router.navigate(['/tiendas', tienda.id, 'articulos']);
  }
}
