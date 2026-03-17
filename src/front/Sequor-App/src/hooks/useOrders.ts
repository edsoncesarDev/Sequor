import { useState, useCallback } from 'react';
import type { Order } from '../models/Order';
import { ordersService } from '../services/ordersService';

export function useOrders() {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchOrders = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await ordersService.getOrders();
      setOrders(Array.isArray(data) ? data : []);
    } catch {
      setError('Erro ao buscar ordens.');
      setOrders([]);
    } finally {
      setLoading(false);
    }
  }, []);

  return { orders, loading, error, fetchOrders };
}
