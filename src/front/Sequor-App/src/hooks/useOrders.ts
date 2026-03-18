import { useState, useCallback } from 'react';
import { toast } from 'sonner';
import type { Order } from '../models/Order';
import { ordersService } from '../services/ordersService';

export function useOrders() {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(false);

  const fetchOrders = useCallback(async () => {
    setLoading(true);
    try {
      const data = await ordersService.getOrders();
      setOrders(Array.isArray(data) ? data : []);
    } catch {
      toast.error('Erro ao buscar ordens.', { id: 'fetch-orders-error' });
      setOrders([]);
    } finally {
      setLoading(false);
    }
  }, []);

  return { orders, loading, fetchOrders };
}
