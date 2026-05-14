import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'vehiculos/listado',
    loadComponent: () =>
      import('./components/vehiculo.component/vehiculos.component'),
  },
  {
    path: 'vehiculos/registro',
    loadComponent: () =>
      import('./components/vehiculo.component/vehiculo-registro.component/vehiculo-registro.component'),
  },
  {
    path: '**',
    redirectTo: 'vehiculos/listado',
  },
];
