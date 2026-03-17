import type { Material } from "./Material";

export interface Order {
  order: string;
  quantity: number;
  productCode: string;
  productDescription: string;
  image: string;
  cycleTime: number;
  materials: Material[];
}