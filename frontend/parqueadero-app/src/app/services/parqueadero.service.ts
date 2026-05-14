// parqueadero.service.ts
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { Datum, ParqueaderoList, ParqueaderoResponse } from '../interfaces/parqueadero.interface';
import { ParqueaderoMapper } from '../mapper/parqueadero.mapper';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ParqueaderoService {
  private http = inject(HttpClient);
  listParqueadero = signal<Datum[]>([]);

  constructor() {
    this.loadParqueadero();
  }

  loadParqueadero() {
    this.http
      .get<ParqueaderoList>(`${environment.apiUrl}/Parqueadero/activos`)
      .subscribe((response) => {
        console.log(response);
        const parqueadero = ParqueaderoMapper.mapToParqueaderoEntity(response);
        this.listParqueadero.set(parqueadero);
      });
  }

  marcarEntrada(placa: string, tipoVehiculo: string): Observable<ParqueaderoResponse> {
    return this.http
      .post<ParqueaderoResponse>(`${environment.apiUrl}/Parqueadero/ingreso`, {
        placa: placa,
        tipoVehiculo: tipoVehiculo,
      })
      .pipe(
        tap((response) => {
          this.loadParqueadero();
        }),
        catchError((err: HttpErrorResponse) => {
          const errorMsg = err.error?.message || 'No se pudo procesar el ingreso';
          return throwError(() => new Error(errorMsg));
        }),
      );
  }

  marcarSalida(placa: string): Observable<ParqueaderoResponse> {
    return this.http
      .post<ParqueaderoResponse>(`${environment.apiUrl}/Parqueadero/salida`, {
        placa: placa,
      })
      .pipe(
        tap((response) => {
          this.loadParqueadero();
        }),
        catchError((err: HttpErrorResponse) => {
          const errorMsg = err.error?.message || 'No se pudo procesar la salida';
          return throwError(() => new Error(errorMsg));
        }),
      );
  }
}
