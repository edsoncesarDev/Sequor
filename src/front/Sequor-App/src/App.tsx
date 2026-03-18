import './App.css';
import { Toaster } from 'sonner';
import ProductionPage from './pages/ProductionPage';

function App() {
  return (
    <>
      <Toaster position="top-right" richColors />
      <ProductionPage />
    </>
  );
}

export default App;
