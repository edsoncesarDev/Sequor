import { useState, useEffect } from 'react';
import type { ProductionRecord } from '../models/productionRecord';
import { ordersService } from '../services/ordersService';

const SpinnerIcon = () => (
  <svg className="animate-spin" viewBox="0 0 24 24" width="18" height="18" fill="none">
    <circle cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="3" strokeOpacity="0.25" />
    <path d="M22 12a10 10 0 0 0-10-10" stroke="currentColor" strokeWidth="3" strokeLinecap="round" />
  </svg>
);

const formatDate = (dateStr: string) => {
  if (!dateStr) return '-';
  const d = new Date(dateStr);
  if (isNaN(d.getTime())) return dateStr;
  return d.toLocaleString('pt-BR', {
    day: '2-digit', month: '2-digit', year: 'numeric',
    hour: '2-digit', minute: '2-digit',
  }).replace(',', '');
};

const HEADERS = [
  { key: 'order',        label: 'Ordem' },
  { key: 'materialCode', label: 'Material' },
  { key: 'date',         label: 'Data' },
  { key: 'quantity',     label: 'Quantidade' },
  { key: 'cycleTime',    label: 'Ciclo (s)' },
] as const;

const ProductionListPanel = () => {
  const [productions, setProductions] = useState<ProductionRecord[]>([]);
  const [loading, setLoading]         = useState(true);
  const [error, setError]             = useState<string | null>(null);

  useEffect(() => {
    ordersService.getProduction()
      .then((data) => setProductions(data ?? []))
      .catch(() => setError('Erro ao buscar apontamentos. Tente novamente.'))
      .finally(() => setLoading(false));
  }, []);

  return (
    <div className="bg-[#161b27] rounded-2xl p-6 flex flex-col gap-5">
      <div className="flex items-center gap-3">
        <h2 className="text-white font-semibold text-base">Apontamentos Realizados</h2>
        {loading && <SpinnerIcon />}
      </div>

      {error && (
        <p className="text-red-400 text-sm">{error}</p>
      )}

      {!loading && !error && (
        productions.length === 0 ? (
          <div className="flex flex-col items-center gap-3 py-8">
            <i className="fa-solid fa-circle-exclamation text-5xl text-gray-500 opacity-50" />
            <p className="text-gray-400 text-sm">Nenhum apontamento registrado.</p>
          </div>
        ) : (
          <div className="overflow-x-auto rounded-xl">
            <table className="w-full text-sm border-collapse">
              <thead>
                <tr className="bg-[#1c2130]">
                  {HEADERS.map((h) => (
                    <th
                      key={h.key}
                      className="text-left text-gray-400 font-medium px-4 py-3 whitespace-nowrap first:rounded-tl-xl last:rounded-tr-xl"
                    >
                      {h.label}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {productions.map((p, i) => (
                  <tr
                    key={i}
                    className="border-t border-[#2a2f45] hover:bg-[#1c2130] transition-colors"
                  >
                    <td className="px-4 py-3 text-white whitespace-nowrap">{p.order}</td>
                    <td className="px-4 py-3 text-gray-300 whitespace-nowrap">{p.materialCode}</td>
                    <td className="px-4 py-3 text-gray-300 whitespace-nowrap">{formatDate(p.date)}</td>
                    <td className="px-4 py-3 text-gray-300 whitespace-nowrap">{p.quantity}</td>
                    <td className="px-4 py-3 text-gray-300 whitespace-nowrap">{p.cycleTime}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )
      )}
    </div>
  );
};

export default ProductionListPanel;
