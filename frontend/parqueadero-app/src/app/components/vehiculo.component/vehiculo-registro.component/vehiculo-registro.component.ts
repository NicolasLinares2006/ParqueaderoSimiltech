import {
  Component,
  inject,
  signal,
  ElementRef,
  ViewChild,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ParqueaderoService } from '../../../services/parqueadero.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-vehiculo-registro',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './vehiculo-registro.component.html'
})
export default class VehiculoRegistroComponent {
  private toastr = inject(ToastrService);
  private parqueaderoService = inject(ParqueaderoService);

  // Variables para el formulario
  placa = signal('');
  tipoVehiculo = signal('Carro');

  // Referencias a elementos del DOM
  @ViewChild('txtPlaca') txtPlacaInput!: ElementRef<HTMLInputElement>;

  // Formato de placas por tipo de vehículo
  private readonly patronesPlaca = {
    Carro: {
      particular: /^[A-Z]{3}\d{3}$/,
      publico: /^[A-Z]{3}\d{3}$/,
      diplomatico: /^[A-Z]{2}\d{4}$/,
    },
    Moto: {
      standard: /^[A-Z]{3}\d{2}[A-Z]$/,
    },
  };

  // Función para validar placa según el tipo de vehículo
  validarPlaca(placa: string, tipo: string): { valido: boolean; mensaje: string } {
    // Eliminar espacios, guiones y convertir a mayúsculas
    const placaLimpia = placa.trim().toUpperCase().replace(/[\s-]/g, '');

    if (placaLimpia.length === 0) {
      return { valido: false, mensaje: 'La placa es requerida' };
    }

    if (tipo === 'Carro') {
      // Validar formato de carro (3 letras + 3 números)
      if (this.patronesPlaca.Carro.particular.test(placaLimpia)) {
        return { valido: true, mensaje: 'Formato válido para vehículo particular' };
      }
      // Validar formato diplomático (2 letras + 4 números)
      else if (this.patronesPlaca.Carro.diplomatico.test(placaLimpia)) {
        return { valido: true, mensaje: 'Formato válido para vehículo diplomático' };
      } else {
        return {
          valido: false,
          mensaje:
            'Formato inválido para Carro. Ejemplos: ABC123 (particular) o CC1234 (diplomático)',
        };
      }
    } else {
      // Moto
      // Validar formato de moto (3 letras + 2 números + 1 letra)
      if (this.patronesPlaca.Moto.standard.test(placaLimpia)) {
        return { valido: true, mensaje: 'Formato válido para motocicleta' };
      } else {
        return {
          valido: false,
          mensaje: 'Formato inválido para Moto. Ejemplo: MNO45A (3 letras, 2 números, 1 letra)',
        };
      }
    }
  }

  // Formatear placa automáticamente mientras escribe
  formatearPlaca(event: Event, tipo: string) {
    const input = event.target as HTMLInputElement;
    let valor = input.value.toUpperCase().replace(/[^A-Z0-9]/g, '');

    if (tipo === 'Carro') {
      // Para carro: ABC123
      if (valor.length > 3 && valor.length <= 6) {
        valor = valor.substring(0, 3) + valor.substring(3);
      }
    } else if (tipo === 'Moto') {
      // Para moto: MNO45A
      if (valor.length > 3 && valor.length <= 5) {
        valor = valor.substring(0, 3) + valor.substring(3);
      }
    }

    this.placa.set(valor);
    input.value = valor;
  }

  // Método principal para registrar ingreso
  registrarIngreso(placa: string, tipoVehiculo: string) {
    // Limpiar y formatear placa
    const placaLimpia = placa.trim().toUpperCase().replace(/[\s-]/g, '');

    // Validaciones básicas
    if (!placaLimpia) {
      this.toastr.warning('Por favor ingrese la placa del vehículo', 'Campos Incompletos');
      return;
    }

    // Validar formato de placa según tipo
    const validacion = this.validarPlaca(placaLimpia, tipoVehiculo);
    if (!validacion.valido) {
      this.toastr.error(validacion.mensaje, 'Formato de Placa Inválido');
      return;
    }

    // Registrar el vehículo
    this.parqueaderoService.marcarEntrada(placaLimpia, tipoVehiculo).subscribe({
      next: (response) => {
        this.toastr.success(
          `Vehículo ${response.data.placa} registrado con éxito`,
          'Ingreso Exitoso',
        );
        this.limpiarFormulario();
      },
      error: (error) => {
        let mensajeError = 'Error al registrar el ingreso';
        if (error.error?.message) {
          mensajeError = error.error.message;
        } else if (error.message) {
          mensajeError = error.message;
        }
        this.toastr.error(mensajeError, 'Error en el Ingreso');
      },
    });
  }

  // Limpiar todos los campos del formulario
  limpiarFormulario() {
    this.placa.set('');
    this.tipoVehiculo.set('Carro');
    this.txtPlacaInput.nativeElement.value = '';
  }
}
