const Header = () => (
  <div>
  <div className="flex items-center justify-between py-4 px-6">
    <div className="flex items-center gap-2">
      <i className="fa-brands fa-files-pinwheel text-blue-400 text-2xl"></i>
      <span className="text-white text-2xl font-semibold tracking-wide">Sequor</span>
    </div>
    <button className="py-2 px-4 rounded-xl font-semibold text-white text-sm transition-colors bg-blue-600 hover:bg-blue-500">
      Consultar apontamentos
    </button>
  </div>
  <hr className="border-t border-gray-700 mb-8" />
  </div>
);

export default Header;
