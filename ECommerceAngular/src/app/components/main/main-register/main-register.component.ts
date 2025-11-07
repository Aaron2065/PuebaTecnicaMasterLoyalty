import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Component, inject } from '@angular/core';
import { ClienteService } from '../../../services/cliente.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-main-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './main-register.component.html',
  styleUrl: './main-register.component.css'
})
export class MainRegisterComponent {

  private fb = inject(FormBuilder);
  private clienteService = inject(ClienteService)

  // Validaciones
  form: FormGroup = this.fb.group({
    nombre: ['', [Validators.required, Validators.minLength(3)]],
    apellidos: ['', [Validators.required, Validators.minLength(5)]],
    direccion: ['', [Validators.required, Validators.minLength(10)]]
  });

  loading = false;
  message = '';
  router!: Router;

  // Funcion para crear un cliente
  register(){
    if(this.form.invalid){
      this.form.markAllAsTouched();
      return;
    }

    this.loading = true;

    const cliente = this.form.value;

    // Creacion del cliente
    this.clienteService.create(cliente).subscribe({
      next: () => {
        this.message = 'Cliente registrado correctamente';
        this.form.reset();
        this.loading = false;
        
        // Redirecciona al login
        this.router.navigate(['/login'])
      },
      // Si ocurre un error al crear el cliente
      error: (er) => {
        this.message = 'Error al registrar el cliente';
        this.loading = false;
      }
    });
  }

  // Funcion para la validacion de errores
  hasError(controlName: string, error: string) {
    const control = this.form.get(controlName);
    return control?.touched && control?.hasError(error);
  }
}
