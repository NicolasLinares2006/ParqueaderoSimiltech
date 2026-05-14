import { ParqueaderoList, ParqueaderoResponse } from '../interfaces/parqueadero.interface';

export class ParqueaderoMapper {
  static mapToParqueaderoEntity(parqueaderoItem: ParqueaderoList) {
    return parqueaderoItem.data.map((item) => ({
      id: item.id,
      placa: item.placa,
      tipoVehiculo: item.tipoVehiculo,
      minutosTranscurridos: item.minutosTranscurridos,
      fechaIngreso: item.fechaIngreso,
    }));
  }

  static mapToParqueaderoReponse(parqueaderoItem: ParqueaderoResponse) {
    const item = parqueaderoItem.data;

    return {
      id: item.id,
      placa: item.placa,
      tipoVehiculo: item.tipoVehiculo,
      fechaIngreso: item.fechaIngreso,
      minutosTranscurridos: item.tiempoMinutos ?? item.minutosTranscurridos,
      valorPagar: item.valorPagar,
      fechaSalida: item.fechaSalida,
    };
  }
}
