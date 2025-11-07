import { Routes } from '@angular/router';
import { MainLoginComponent } from './components/main/main-login/main-login.component';
import { MainRegisterComponent } from './components/main/main-register/main-register.component';
import { ListadoTiendaComponent } from './components/listado-tienda/listado-tienda.component';
import { ListadoArticuloComponent } from './components/listado-articulo/listado-articulo.component';
import { CarritoComponent } from './components/carrito/carrito.component';

// Rutas necesarias para la funcionalidad de esta aplicacion
export const routes: Routes = [
    {path: '', component: MainLoginComponent},
    {path: 'login', component: MainLoginComponent},
    {path: 'register', component: MainRegisterComponent},
    {path: 'tiendas', component: ListadoTiendaComponent},
    {path: 'tiendas/:id/articulos', component: ListadoArticuloComponent},
    {path: 'carrito', component: CarritoComponent}
];
