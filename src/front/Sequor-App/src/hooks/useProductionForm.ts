import { useState, useMemo } from 'react';
import type { Order } from '../models/Order';
import type { SetProductionRequest } from '../models/SetProductionRequest';
import type { ApiResponse } from '../models/Response';
import { ordersService } from '../services/ordersService';

function getTodayDate(): string {
  return new Date().toISOString().split('T')[0];
}

function getCurrentTime(): string {
  const now = new Date();
  return `${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}`;
}

export function useProductionForm(email: string, orders: Order[]) {
  const [selectedOrderId, setSelectedOrderId] = useState('');
  const [productionDate, setProductionDate] = useState(getTodayDate());
  const [productionTime, setProductionTime] = useState(getCurrentTime());
  const [quantity, setQuantity] = useState<number>(1);
  const [materialCode, setMaterialCode] = useState('');
  const [response, setResponse] = useState<ApiResponse | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const selectedOrder = useMemo(
    () => orders.find((o) => o.order === selectedOrderId) ?? null,
    [orders, selectedOrderId],
  );

  const selectOrder = (orderId: string) => {
    setSelectedOrderId(orderId);
    const order = orders.find((o) => o.order === orderId);
    setMaterialCode(order?.materials[0]?.materialCode ?? '');
    setResponse(null);
  };

  const reset = () => {
    setSelectedOrderId('');
    setProductionDate(getTodayDate());
    setProductionTime(getCurrentTime());
    setQuantity(1);
    setMaterialCode('');
    setResponse(null);
  };

  const submit = async (elapsed: number) => {
    if (!selectedOrder || !email) return;
    setSubmitting(true);
    try {
      const payload: SetProductionRequest = {
        email,
        order: selectedOrder.order,
        productionDate,
        productionTime: `${productionTime}:00`,
        quantity,
        materialCode,
        cycleTime: elapsed,
      };
      const result = await ordersService.setProduction(payload);
      setResponse(result);
      if (result.type === 'S') {
        reset();
      }
    } catch {
      setResponse({
        status: 500,
        type: 'E',
        description: 'Erro ao enviar o apontamento. Tente novamente.',
      });
    } finally {
      setSubmitting(false);
    }
  };

  const canSubmit = (elapsed: number): boolean =>
    !!selectedOrder &&
    elapsed >= (selectedOrder.cycleTime ?? 0) &&
    !!materialCode &&
    !!productionDate &&
    !!productionTime;

  return {
    selectedOrder,
    selectedOrderId,
    productionDate,
    productionTime,
    quantity,
    materialCode,
    response,
    submitting,
    canSubmit,
    selectOrder,
    setProductionDate,
    setProductionTime,
    setQuantity,
    setMaterialCode,
    submit,
    reset,
  };
}
