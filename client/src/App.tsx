import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import { Navbar } from './components/Navbar';
import { Catalog } from './pages/Catalog';
import { Checkout } from './pages/Checkout';
import { Confirmation } from './pages/Confirmation';
import { Orders } from './pages/Orders';
import { Distributors } from './pages/Distributors';
import { CartProvider } from './context/CartContext';

function App() {
  return (
    <CartProvider>
      <Router>
        <div className="min-h-screen bg-slate-50 font-sans text-slate-900">
          <Navbar />
          <Routes>
            <Route path="/" element={<Catalog />} />
            <Route path="/checkout" element={<Checkout />} />
            <Route path="/confirmation" element={<Confirmation />} />
            <Route path="/orders" element={<Orders />} />
            <Route path="/distributors" element={<Distributors />} />
          </Routes>
        </div>
      </Router>
    </CartProvider>
  );
}

export default App;
