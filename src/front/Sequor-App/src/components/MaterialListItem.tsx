import type { Material } from '../models/Material';

interface MaterialListItemProps {
  material: Material;
}

const LockIcon = () => (
  <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" strokeWidth="2">
    <rect x="3" y="11" width="18" height="11" rx="2" />
    <path d="M7 11V7a5 5 0 0 1 10 0v4" />
  </svg>
);

const ChevronRightIcon = () => (
  <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" strokeWidth="2">
    <path d="M9 18l6-6-6-6" />
  </svg>
);

const MaterialListItem = ({ material }: MaterialListItemProps) => (
  <div className="flex items-center justify-between py-3 px-1 border-b border-[#2a2f45] last:border-0">
    <div className="flex items-center gap-3 text-gray-300 text-sm">
      <span className="text-gray-500">
        <LockIcon />
      </span>
      <span>
        {material.materialCode} - {material.materialDescription}
      </span>
    </div>
    <span className="text-gray-500">
      <ChevronRightIcon />
    </span>
  </div>
);

export default MaterialListItem;
