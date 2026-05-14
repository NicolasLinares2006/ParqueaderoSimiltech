import { Component, inject, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ParqueaderoService } from '../../services/parqueadero.service';
import { ToastrService } from 'ngx-toastr';
import VehiculoRegistroComponent from './vehiculo-registro.component/vehiculo-registro.component';

@Component({
  selector: 'app-vehiculos',
  standalone: true,
  imports: [CommonModule, FormsModule, VehiculoRegistroComponent],
  templateUrl: './vehiculos.component.html'
})
export default class VehiculosComponent {
  parqueaderoService = inject(ParqueaderoService);
  private toastr = inject(ToastrService);

  terminoBusqueda = '';
  vehiculosFiltrados: any[] = [];
  paginaActual = 1;
  itemsPorPagina = 5;

  // obtener vehiculos api
  get vehiculosActivos() {
    return this.parqueaderoService.listParqueadero();
  }

  // lista de vehiculos paginada
  get vehiculosPaginados() {
    const inicio = (this.paginaActual - 1) * this.itemsPorPagina;
    const fin = inicio + this.itemsPorPagina;
    return this.vehiculosFiltrados.slice(inicio, fin);
  }

  get totalPaginas() {
    return Math.ceil(this.vehiculosFiltrados.length / this.itemsPorPagina);
  }

  constructor() {
    effect(() => {
      const vehiculos = this.vehiculosActivos;
      this.filtrarVehiculos();
    });
  }

  // filtro de vehiculos por placa
  filtrarVehiculos() {
    const vehiculosActuales = this.vehiculosActivos;

    if (!this.terminoBusqueda) {
      this.vehiculosFiltrados = [...vehiculosActuales];
    } else {
      const busqueda = this.terminoBusqueda.toLowerCase();
      this.vehiculosFiltrados = vehiculosActuales.filter((vehiculo) =>
        vehiculo.placa.toLowerCase().includes(busqueda),
      );
    }
    this.paginaActual = 1;
  }

  limpiarBusqueda() {
    this.terminoBusqueda = '';
    this.filtrarVehiculos();
  }

  // Cambiar la pagina en la tabla
  cambiarPagina(pagina: number) {
    if (pagina >= 1 && pagina <= this.totalPaginas) {
      this.paginaActual = pagina;
    }
  }

  // Obtener paginas tabla registros
  obtenerPaginas(): number[] {
    const paginas: number[] = [];
    const total = this.totalPaginas;
    const actual = this.paginaActual;

    if (total <= 5) {
      for (let i = 1; i <= total; i++) {
        paginas.push(i);
      }
    } else {
      if (actual <= 3) {
        for (let i = 1; i <= 5; i++) {
          paginas.push(i);
        }
      } else if (actual >= total - 2) {
        for (let i = total - 4; i <= total; i++) {
          paginas.push(i);
        }
      } else {
        for (let i = actual - 2; i <= actual + 2; i++) {
          paginas.push(i);
        }
      }
    }
    return paginas;
  }

  // Metodo registra salida
  registrarSalida(placa: string) {
    if (confirm(`¿Está seguro de marcar la salida del vehículo ${placa}?`)) {
      this.parqueaderoService.marcarSalida(placa).subscribe({
        next: (response) => {
          this.toastr.success(
            `Vehículo ${response.data.placa} ha salido del parqueadero. Total a pagar: $${response.data.valorPagar}`,
            'Salida Exitosa',
          );
        },
        error: (error) => {
          this.toastr.error(error.message, 'Error en la Salida');
        },
      });
    }
  }
}
