export interface ClienteCreateDTO {
  nombre: string;
  apellidos: string;
  direccion: string;
}

export interface ClienteReadDTO {
  id: number;
  nombre: string;
  apellidos: string;
  direccion: string;
}