
import { useState } from 'react';
import type { Order } from '../models/Order';
import CycleTimerWidget from './CycleTimerWidget';
import { formatSeconds } from '../utils/formatTime';
import { getEmailError, getDateError, getTimeError, getMaterialError, getQuantityError } from '../utils/validators';
import ErrorMessage from '../utils/ErrorMessage';

export interface FormState {
  selectedOrderId: string;
  onOrderChange: (id: string) => void;
  productionDate: string;
  onDateChange: (value: string) => void;
  productionTime: string;
  onTimeChange: (value: string) => void;
  quantityInput: string;
  onQuantityInputChange: (value: string) => void;
  materialCode: string;
  onMaterialChange: (value: string) => void;
  selectedOrder: Order | null;
}

interface ProductionFormPanelProps {
  email: string;
  onEmailChange: (value: string) => void;
  orders: Order[];
  formState: FormState;
  elapsed: number;
}

const inputClass =
  'w-full bg-[#1c2130] border border-[#2a2f45] text-white rounded-lg px-4 py-2.5 text-sm focus:outline-none focus:border-blue-500';
const labelClass = 'block text-white text-sm font-medium mb-1.5';

const ChevronDownIcon = () => (
  <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2">
    <path d="M6 9l6 6 6-6" />
  </svg>
);

const ProductionFormPanel = ({
  email,
  onEmailChange,
  orders,
  formState,
  elapsed,
}: ProductionFormPanelProps) => {
  const {
    selectedOrderId,
    onOrderChange,
    productionDate,
    onDateChange,
    productionTime,
    onTimeChange,
    quantityInput,
    onQuantityInputChange,
    materialCode,
    onMaterialChange,
    selectedOrder,
  } = formState;
  const [emailTouched, setEmailTouched] = useState(false);
  const [dateTouched, setDateTouched] = useState(false);
  const [timeTouched, setTimeTouched] = useState(false);
  const [quantityTouched, setQuantityTouched] = useState(false);
  const [materialTouched, setMaterialTouched] = useState(false);

  const cycleTime = selectedOrder?.cycleTime ?? 0;
  const remaining = Math.max(0, Math.ceil(cycleTime) - elapsed);
  const isReady = !!selectedOrder && elapsed >= cycleTime;

  return (
    <div className="bg-[#161b27] rounded-2xl p-6 flex flex-col gap-5">
      <div>
        <label className={labelClass}>E-mail:</label>
        <input
          type="email"
          value={email}
          onChange={(e) => onEmailChange(e.target.value)}
          onBlur={() => setEmailTouched(true)}
          placeholder="usuario@sequor.com.br"
          onInvalid={(e) => e.preventDefault()}
          className={`${inputClass}${emailTouched && getEmailError(email) ? ' border-red-500' : ''}`}
        />
        {emailTouched && getEmailError(email) && (
          <ErrorMessage message={getEmailError(email)!} />
        )}
      </div>

      <div>
        <label className={labelClass}>Ordem:</label>
        <div className="relative">
          <select
            value={selectedOrderId}
            onChange={(e) => onOrderChange(e.target.value)}
            disabled={orders.length === 0}
            className={`${inputClass} cursor-pointer pr-10 appearance-none`}
          >
            <option value="">Selecione uma Ordem</option>
            {orders.map((o) => (
              <option key={o.order} value={o.order}>
                {o.order}
              </option>
            ))}
          </select>
          <span className="pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 text-gray-400">
            <ChevronDownIcon />
          </span>
        </div>
      </div>

      <div>
        <label className={labelClass}>Data de Apontamento</label>
        <input
          type="date"
          value={productionDate}
          onChange={(e) => onDateChange(e.target.value)}
          onBlur={() => setDateTouched(true)}
          className={`${inputClass}${dateTouched && getDateError(productionDate) ? ' border-red-500' : ''}`}
        />
        {dateTouched && getDateError(productionDate) && (
          <ErrorMessage message={getDateError(productionDate)!} />
        )}
      </div>

      <div>
        <label className={labelClass}>Hora de Apontamento</label>
        <input
          type="time"
          value={productionTime}
          onChange={(e) => onTimeChange(e.target.value)}
          onBlur={() => setTimeTouched(true)}
          className={`${inputClass}${timeTouched && getTimeError(productionTime) ? ' border-red-500' : ''}`}
        />
        {timeTouched && getTimeError(productionTime) && (
          <ErrorMessage message={getTimeError(productionTime)!} />
        )}
      </div>

      <div>
        <label className={labelClass}>Quantidade</label>
        <div className="relative">
          <input
            type="number"
            min={1}
            value={quantityInput}
            onChange={(e) => onQuantityInputChange(e.target.value)}
            onBlur={() => setQuantityTouched(true)}
            onInvalid={(e) => e.preventDefault()}
            className={`${inputClass}${quantityTouched && !!selectedOrder && getQuantityError(quantityInput, selectedOrder.quantity) ? ' border-red-500' : ''}`}
          />
        </div>
        {quantityTouched && !!selectedOrder && getQuantityError(quantityInput, selectedOrder.quantity) && (
          <ErrorMessage message={getQuantityError(quantityInput, selectedOrder.quantity)!} />
        )}
      </div>

      <div>
        <label className={labelClass}>Material</label>
        <div className="relative">
          <select
            value={materialCode}
            onChange={(e) => onMaterialChange(e.target.value)}
            onBlur={() => setMaterialTouched(true)}
            disabled={!selectedOrder}
            className={`${inputClass} cursor-pointer pr-10 appearance-none disabled:opacity-50${materialTouched && getMaterialError(materialCode, !!selectedOrder) ? ' border-red-500' : ''}`}
          >
            <option value="">Selecione um Material</option>
            {selectedOrder?.materials.map((m) => (
              <option key={m.materialCode} value={m.materialCode}>
                {m.materialCode} - {m.materialDescription}
              </option>
            ))}
          </select>
          <span className="pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 text-gray-400">
            <ChevronDownIcon />
          </span>
        </div>
        {materialTouched && getMaterialError(materialCode, !!selectedOrder) && (
          <ErrorMessage message={getMaterialError(materialCode, !!selectedOrder)!} />
        )}
      </div>

      {selectedOrder && (
        <div className="flex items-center justify-between gap-4 pt-2">
          <div>
            <p className="text-white font-medium text-sm">
              Tempo de Ciclo:{' '}
              <span className={`font-bold ${isReady ? 'text-green-400' : 'text-yellow-400'}`}>
                {formatSeconds(elapsed)}
              </span>
              <span className="text-gray-400"> / {formatSeconds(Math.ceil(cycleTime))}</span>
            </p>
            <p className="text-gray-400 text-sm mt-1">
              {isReady
                ? 'Ciclo concluído, pronto para enviar!'
                : `Aguarde ${formatSeconds(remaining)} para enviar.`}
            </p>
          </div>
          <CycleTimerWidget elapsed={elapsed} cycleTime={cycleTime} />
        </div>
      )}
    </div>
  );
};

export default ProductionFormPanel;
