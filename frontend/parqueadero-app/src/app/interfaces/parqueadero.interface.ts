export interface ParqueaderoList {
  success: boolean;
  data: Datum[];
}

export interface ParqueaderoResponse {
  success: boolean;
  message: string;
  data: Datum;
}

export interface Datum {
  id: number;
  placa: string;
  tipoVehiculo: string;
  fechaIngreso: Date;
  minutosTranscurridos: number;
  fechaSalida?: Date | string;
  valorPagar?: number;
  tiempoMinutos?: number;
}
