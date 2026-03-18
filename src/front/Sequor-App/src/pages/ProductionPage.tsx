import { useState, useEffect } from 'react';
import Header from '../components/Header';
import ProductionFormPanel from '../components/ProductionFormPanel';
import OrderSummaryPanel from '../components/OrderSummaryPanel';
import ProductionListPanel from '../components/ProductionListPanel';
import { useOrders } from '../hooks/useOrders';
import { useProductionForm } from '../hooks/useProductionForm';
import { useCycleTimer } from '../hooks/useCycleTimer';

const ProductionPage = () => {
  const [email, setEmail] = useState('teste@sequor.com.br');
  const [showList, setShowList] = useState(false);
  const { orders, fetchOrders } = useOrders();
  const form = useProductionForm(email, orders);
  const elapsed = useCycleTimer(!!form.selectedOrder, form.selectedOrderId);

  const canSubmit = form.canSubmit(elapsed);

  useEffect(() => {
    fetchOrders();
  }, [fetchOrders]);

  const handleSubmit = () => {
    form.submit(elapsed);
  };

  return (
    <div className="min-h-screen bg-[#0d1117] px-4 py-4 md:px-16 md:py-8">
      <div className="max-w-4xl mx-auto">
      <Header onConsultar={() => { form.reset(); setShowList((prev) => !prev); }} showList={showList} />
      {showList ? (
        <div>
          <ProductionListPanel />
        </div>
      ) : (
        <div className="flex flex-col lg:flex-row gap-6 items-start">
          <div className="w-full flex-1 min-w-0">
            <ProductionFormPanel
              email={email}
              onEmailChange={setEmail}
              orders={orders}
              formState={{
                selectedOrderId: form.selectedOrderId,
                onOrderChange: form.selectOrder,
                productionDate: form.productionDate,
                onDateChange: form.setProductionDate,
                productionTime: form.productionTime,
                onTimeChange: form.setProductionTime,
                quantityInput: form.quantityInput,
                onQuantityInputChange: form.setQuantityInput,
                materialCode: form.materialCode,
                onMaterialChange: form.setMaterialCode,
                selectedOrder: form.selectedOrder,
              }}
              elapsed={elapsed}
            />
          </div>
          <div className="w-full lg:w-auto lg:shrink-0">
            <OrderSummaryPanel
              order={form.selectedOrder}
              canSubmit={canSubmit}
              submitting={form.submitting}
              onSubmit={handleSubmit}
            />
          </div>
        </div>
      )}
      </div>
    </div>
  );
};

export default ProductionPage;
