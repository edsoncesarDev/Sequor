interface HeaderProps {
  onConsultar: () => void;
  showList: boolean;
}

const SearchIcon = () => (
  <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2">
    <circle cx="11" cy="11" r="8" />
    <path d="M21 21l-4.35-4.35" />
  </svg>
);

const PlusIcon = () => (
  <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2">
    <path d="M12 5v14M5 12h14" />
  </svg>
);

const Header = ({ onConsultar, showList }: HeaderProps) => (
  <div>
  <div className="flex items-center justify-between py-4 px-6">
    <div className="flex items-center gap-2">
      <i className="fa-brands fa-files-pinwheel text-blue-400 text-2xl"></i>
      <span className="text-white text-2xl font-semibold tracking-wide">Sequor</span>
    </div>
    <button
      onClick={onConsultar}
      className="flex items-center gap-2 py-2 px-3 sm:px-4 rounded-xl font-semibold text-white text-sm transition-colors bg-blue-600 hover:bg-blue-500 shrink-0"
    >
      {showList ? <PlusIcon /> : <SearchIcon />}
      <span className="hidden sm:inline">{showList ? 'Adicionar apontamento' : 'Consultar apontamentos'}</span>
    </button>
  </div>
  <hr className="border-t border-gray-700 mb-8" />
  </div>
);

export default Header;
