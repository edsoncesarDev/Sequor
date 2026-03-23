import { useState, useMemo } from 'react';
import { toast } from 'sonner';
import type { Order } from '../models/Order';
import type { SetProductionRequest } from '../models/SetProductionRequest';
import { ordersService } from '../services/ordersService';
import { isValidEmail, getDateError, getTimeError, getMaterialError, getQuantityError } from '../utils/validators';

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
  const [quantityInput, setQuantityInputState] = useState<string>('1');
  const [materialCode, setMaterialCode] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const selectedOrder = useMemo(
    () => orders.find((o) => o.order === selectedOrderId) ?? null,
    [orders, selectedOrderId],
  );

  const selectOrder = (orderId: string) => {
    setSelectedOrderId(orderId);
    const order = orders.find((o) => o.order === orderId);
    setMaterialCode(order?.materials[0]?.materialCode ?? '');
  };

  const setQuantityInput = (value: string) => {
    setQuantityInputState(value);
    const n = Number(value);
    if (value !== '' && n >= 1) setQuantity(n);
  };

  const reset = () => {
    setSelectedOrderId('');
    setProductionDate(getTodayDate());
    setProductionTime(getCurrentTime());
    setQuantity(1);
    setQuantityInputState('1');
    setMaterialCode('');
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
      if (result.type === 'E') {
        toast.error(result.description);
      } else {
        toast.success(result.description);
        reset();
      }
    } catch {
      toast.error('Erro ao enviar o apontamento. Tente novamente.');
    } finally {
      setSubmitting(false);
    }
  };

  const canSubmit = (elapsed: number): boolean =>
    !!email &&
    isValidEmail(email) &&
    !!selectedOrder &&
    elapsed >= (selectedOrder.cycleTime ?? 0) &&
    getMaterialError(materialCode, !!selectedOrder) === null &&
    getDateError(productionDate) === null &&
    getTimeError(productionTime) === null &&
    getQuantityError(quantityInput, selectedOrder.quantity) === null;

  return {
    selectedOrder,
    selectedOrderId,
    productionDate,
    productionTime,
    quantity,
    quantityInput,
    materialCode,
    submitting,
    canSubmit,
    selectOrder,
    setProductionDate,
    setProductionTime,
    setQuantity,
    setQuantityInput,
    setMaterialCode,
    submit,
    reset,
  };
}
