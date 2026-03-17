import type { Order } from "../models/Order";
import type { Production } from "../models/Production";
import type { SetProductionRequest } from "../models/SetProductionRequest";
import { api } from "./Api";

export const ordersService = {

  async getOrders(email: string): Promise<Order[]> {
    const response = await api.get(`/Orders/GetOrders`, {
      params: { Email: email },
    });

    return response.data.orders;
  },

  async getProduction(email: string): Promise<Production[]> {
    const response = await api.get(`/Orders/GetProduction`, {
      params: { Email: email },
    });

    return response.data.productions;
  },

  async setProduction(data: SetProductionRequest): Promise<Response> {
    const response = await api.post(`/Orders/SetProduction`, data);

    return response.data;
  },
};