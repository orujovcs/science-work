export const DOCTOR_POSITION_TYPES: DoctorPositionTypes = {
  DOCTOR: { id: 1, name: "Həkim" },
  ARB: { id: 2, name: "ARB" },
  PEDIATR: { id: 3, name: "Pediatr" },
  NEUROLOG: { id: 4, name: "Nevroloq" },
} as const;

export const DOCTOR_POSITION_BY_ID: { id: number; name: string }[] = [
  { id: 1, name: "Həkim" },
  { id: 2, name: "ARB" },
  { id: 3, name: "Pediatr" },
  { id: 4, name: "Nevroloq" },
];

interface PositionType {
  id: number;
  name: string;
}

interface DoctorPositionTypes {
  readonly [key: string]: PositionType;
}