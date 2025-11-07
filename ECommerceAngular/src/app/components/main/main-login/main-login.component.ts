import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ClienteService } from '../../../services/cliente.service';
import { ClienteStateService } from '../../../services/cliente-state.service';

@Component({
  selector: 'app-main-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './main-login.component.html',
  styleUrls: ['./main-login.component.css']
})
export class MainLoginComponent {

  private fb = inject(FormBuilder);
  private router = inject(Router);
  private clienteService = inject(ClienteService);
  private clienteState = inject(ClienteStateService);

  // Validaciones
  form = this.fb.group({
    nombreCompleto: ['', [Validators.required, Validators.minLength(5)]]
  });

  loading = false;
  message = '';
  errorMessage = '';

  // Funcion para las validaciones
  hasError(control: string, error: string): boolean {
    return this.form.get(control)?.hasError(error) && this.form.get(control)?.touched || false;
  }

  // Funcion para logear un cliente
  login() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    const nombreIngresado = this.form.value.nombreCompleto?.trim().toLowerCase();

    // usamos el getAll de cleinteService
    this.clienteService.getAll().subscribe({
      next: (clientes) => {
        const clienteEncontrado = clientes.find(c =>
          `${c.nombre} ${c.apellidos}`.trim().toLowerCase() === nombreIngresado
        );

        if (clienteEncontrado) {
          this.message = `Bienvenido, ${clienteEncontrado.nombre}`;

          // Guardamos cliente en localStorage y actualizamos el BehaviorSubject
          this.clienteState.setCliente(clienteEncontrado);

          // Redirigimos a teindas
          setTimeout(() => this.router.navigate(['/tiendas']), 1500);
        } else {
          // En caso de no encontrar coincidencias con ese nombre
          this.errorMessage = 'No se encontró un cliente con ese nombre completo.';
        }

        this.loading = false;
      },
      // En caso de error
      error: (err) => {
        this.errorMessage = 'Error al conectar con el servidor.';
        console.error(err);
        this.loading = false;
      }
    });
  }
}
