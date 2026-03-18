import type { Order } from '../models/Order';
import MaterialListItem from './MaterialListItem';
import { hexToImageSrc } from '../utils/imageUtils';

interface OrderSummaryPanelProps {
  order: Order | null;
  canSubmit: boolean;
  submitting: boolean;
  onSubmit: () => void;
}

const WAREHOUSE_PALETTE = {
  dark:  { main: '#845A3D', tan: '#E8CBB8', stripes: '#663C20', slot: '#26211E', button: '#D39E33', buttonBorder: '#111111' },
  light: { main: '#B08968', tan: '#EDE0D4', stripes: '#6A4A33', slot: '#6A4A33', button: '#FFB703', buttonBorder: '#2B2B2B' },
} as const;

const WarehouseIcon = ({ variant }: { variant: keyof typeof WAREHOUSE_PALETTE }) => {
  const c = WAREHOUSE_PALETTE[variant];
  return (
    <svg viewBox="0 0 1024 1024" width="100" height="100" xmlns="http://www.w3.org/2000/svg">
      <path d="M41.3 301.2h940.1v644.5H41.3z" fill={c.main} />
      <path d="M981.4 958.4H41.3c-7 0-12.6-5.7-12.6-12.6V301.2c0-7 5.7-12.6 12.6-12.6h940.1c7 0 12.6 5.7 12.6 12.6v644.5c0 7-5.6 12.7-12.6 12.7zM53.9 933.1h914.9V313.9H53.9v619.2z" fill="#141414" />
      <path d="M977.2 301.2H45.4c-1.8 0-2.8-2-1.8-3.4L201.2 71.9h620.2L979 297.8c1 1.5 0 3.4-1.8 3.4z" fill={c.main} />
      <path d="M977.2 313.9H45.4c-5.5 0-10.6-3-13.1-8-2.6-4.9-2.2-10.8 1-15.3L190.9 64.7c2.4-3.4 6.2-5.4 10.4-5.4h620.2c4.1 0 8 2 10.4 5.4l157.6 225.9c3.2 4.5 3.5 10.4 1 15.3-2.7 4.9-7.7 8-13.3 8zM65.5 288.6h891.7L814.8 84.5h-607L65.5 288.6z" fill="#141414" />
      <path d="M511.3 301.2V71.9" fill={c.main} />
      <path d="M511.3 313.9c-7 0-12.6-5.7-12.6-12.6V71.9c0-7 5.7-12.6 12.6-12.6S524 64.9 524 71.9v229.3c0 7-5.7 12.7-12.7 12.7z" fill="#141414" />
      <path d="M648.9 200.1H373.8l46.8-47.1h181.5z" fill={c.tan} />
      <path d="M95.8 301.2h18v644.5h-18zM212 301.2h18v644.5h-18zM328.1 301.2h18v644.5h-18zM444.3 301.2h18v644.5h-18zM560.4 301.2h18v644.5h-18zM792.7 301.2h18v644.5h-18zM676.5 301.2h18v644.5h-18zM908.8 301.2h18v644.5h-18z" fill={c.stripes} />
      <path d="M926.7 958.4H96c-37.1 0-67.3-30.2-67.3-67.3V355.9c0-37.1 30.2-67.3 67.3-67.3h830.7c37.1 0 67.3 30.2 67.3 67.3v535.2c0 37.1-30.2 67.3-67.3 67.3zM96 313.9c-23.2 0-42.1 18.9-42.1 42.1v535.2c0 23.2 18.9 42.1 42.1 42.1h830.7c23.2 0 42.1-18.9 42.1-42.1V355.9c0-23.2-18.9-42.1-42.1-42.1H96z" fill="#141414" />
      <path d="M676.8 561.4h-331c-24.8 0-45.1-20.3-45.1-45.1s20.3-45.1 45.1-45.1h331c24.8 0 45.1 20.3 45.1 45.1s-20.3 45.1-45.1 45.1z" fill={c.slot} />
      <path d="M676.8 574.1h-331c-31.9 0-57.8-25.9-57.8-57.8s25.9-57.8 57.8-57.8h331c31.9 0 57.8 25.9 57.8 57.8s-25.9 57.8-57.8 57.8z m-331-90.3c-17.9 0-32.5 14.6-32.5 32.5s14.6 32.5 32.5 32.5h331c17.9 0 32.5-14.6 32.5-32.5s-14.6-32.5-32.5-32.5h-331z" fill="#141414" />
      <path d="M830.1 876H730c-19.6 0-35.5-15.9-35.5-35.5V791c0-19.6 15.9-35.5 35.5-35.5h100c19.6 0 35.5 15.9 35.5 35.5v49.5c0 19.6-15.9 35.5-35.4 35.5z" fill={c.button} />
      <path d="M831.1 888.6H729c-26 0-47.1-21.1-47.1-47.1V790c0-26 21.1-47.1 47.1-47.1h102c26 0 47.1 21.1 47.1 47.1v51.5c0 26-21.1 47.1-47 47.1zM729 768.2c-12 0-21.8 9.8-21.8 21.8v51.5c0 12 9.8 21.8 21.8 21.8h102c12 0 21.8-9.8 21.8-21.8V790c0-12-9.8-21.8-21.8-21.8H729z" fill={c.buttonBorder} />
    </svg>
  );
};

const PhotoIcon = () => (
  <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 640 640" width="100" height="100" fill="#6b7280">
    <path d="M160 144C151.2 144 144 151.2 144 160L144 480C144 488.8 151.2 496 160 496L480 496C488.8 496 496 488.8 496 480L496 160C496 151.2 488.8 144 480 144L160 144zM96 160C96 124.7 124.7 96 160 96L480 96C515.3 96 544 124.7 544 160L544 480C544 515.3 515.3 544 480 544L160 544C124.7 544 96 515.3 96 480L96 160zM224 192C241.7 192 256 206.3 256 224C256 241.7 241.7 256 224 256C206.3 256 192 241.7 192 224C192 206.3 206.3 192 224 192zM360 264C368.5 264 376.4 268.5 380.7 275.8L460.7 411.8C465.1 419.2 465.1 428.4 460.8 435.9C456.5 443.4 448.6 448 440 448L200 448C191.1 448 182.8 443 178.7 435.1C174.6 427.2 175.2 417.6 180.3 410.3L236.3 330.3C240.8 323.9 248.1 320.1 256 320.1C263.9 320.1 271.2 323.9 275.7 330.3L292.9 354.9L339.4 275.9C343.7 268.6 351.6 264.1 360.1 264.1z" />
  </svg>
);

const CheckIcon = () => (
  <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" width="14" height="14">
    <polyline points="20 6 9 17 4 12" />
  </svg>
);

const OrderSummaryPanel = ({
  order,
  canSubmit,
  submitting,
  onSubmit,
}: OrderSummaryPanelProps) => {
  const imageSrc = order ? hexToImageSrc(order.image) : null;
  const normalizedImage = order?.image?.replace(/\s/g, '').toLowerCase() ?? '';
  const isZeroImage    = /^(0x)?0+$/i.test(normalizedImage);
  const isOneImage     = /^(0x)?0*1$/i.test(normalizedImage);

  return (
    <div className="bg-[#161b27] rounded-2xl p-5 flex flex-col gap-4 w-full lg:w-72">
      <h2 className="text-white font-semibold text-base">Apontamento da Ordem</h2>

      <div className="bg-[#1c2130] rounded-xl flex items-center justify-center" style={{ height: 156 }}>
        {!order ? (
          <PhotoIcon />
        ) : imageSrc ? (
          <img
            src={imageSrc}
            alt={order?.productDescription}
            className="max-h-full max-w-full object-contain rounded-xl"
          />
        ) : isZeroImage ? (
          <WarehouseIcon variant="light" />
        ) : isOneImage ? (
          <WarehouseIcon variant="dark" />
        ) : (
          <PhotoIcon />
        )}
      </div>

      {order ? (
        <>
          <h3 className="text-white font-medium text-sm">
            {order.order} - {order.productDescription}
          </h3>

          <div className="flex justify-between text-sm">
            <span className="text-gray-400">Código do produto:</span>
            <span className="text-white">{order.productCode}</span>
          </div>

          <div className="flex justify-between text-sm">
            <span className="text-gray-400">Quantidade:</span>
            <span className="text-white">{order.quantity}</span>
          </div>

          <div className="flex justify-between text-sm">
            <span className="text-gray-400">Tempo de ciclo:</span>
            <span className="text-white">{order.cycleTime} s</span>
          </div>

          <div>
            <h4 className="text-white font-medium text-sm mb-2">Materiais da Ordem</h4>
            <div className="bg-[#1c2130] rounded-xl px-3">
              {order.materials.map((material) => (
                <MaterialListItem key={material.materialCode} material={material} />
              ))}
            </div>
          </div>

          {canSubmit && (
            <div className="flex items-center gap-2 text-green-400 text-sm">
              <span className="bg-green-500 rounded-full p-0.5 text-white flex items-center justify-center">
                <CheckIcon />
              </span>
              <span className="font-medium">Pronto para enviar!</span>
            </div>
          )}

          <button
            onClick={onSubmit}
            disabled={!canSubmit || submitting}
            className="w-full py-3 rounded-xl font-semibold text-white text-sm transition-colors bg-blue-600 hover:bg-blue-500 disabled:opacity-40 disabled:cursor-not-allowed"
          >
            {submitting ? 'Enviando...' : 'Enviar Apontamento'}
          </button>
        </>
      ) : (
        <p className="text-gray-500 text-sm text-center py-6">
          Selecione uma Ordem para visualizar os detalhes.
        </p>
      )}
    </div>
  );
};

export default OrderSummaryPanel;
