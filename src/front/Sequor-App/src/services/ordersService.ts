import type { Order } from "../models/Order";
import type { Production } from "../models/Production";
import type { SetProductionRequest } from "../models/SetProductionRequest";
import type { ApiResponse } from "../models/Response";
import { api } from "./api";

const ENDPOINTS = {
  getOrders: '/Orders/GetOrders',
  getProduction: '/Orders/GetProduction',
  setProduction: '/Orders/SetProduction',
} as const;

export const ordersService = {

  async getOrders(): Promise<Order[]> {
    const response = await api.get(ENDPOINTS.getOrders);
    return response.data.orders;
  },

  async getProduction(email: string): Promise<Production[]> {
    const response = await api.get(ENDPOINTS.getProduction, {
      params: { Email: email },
    });
    return response.data.productions;
  },

  async setProduction(data: SetProductionRequest): Promise<ApiResponse> {
    const response = await api.post(ENDPOINTS.setProduction, data);
    return response.data;
  },
};