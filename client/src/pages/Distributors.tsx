import { useState, useEffect } from 'react';

export const Distributors = () => {
  const [products, setProducts] = useState<any[]>([]);
  const [selectedProduct, setSelectedProduct] = useState<string>('');
  const [quotes, setQuotes] = useState<any[]>([]);
  const API_URL = 'http://localhost:5185';

  useEffect(() => {
    // Fetch products for dropdown
    fetch(`${API_URL}/api/products`)
      .then(res => res.json())
      .then(data => {
        setProducts(data);
        if (data.length > 0) setSelectedProduct(data[0].id);
      })
      .catch(console.error);
  }, []);

  const fetchQuotes = async () => {
    if (!selectedProduct) return;
    try {
      const response = await fetch(`${API_URL}/api/distributors/quote?productId=${selectedProduct}&quantity=1`);
      if (response.ok) {
        const data = await response.json();
        setQuotes(data);
      }
    } catch (error) {
      console.error('Failed to fetch quotes', error);
    }
  };

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <div className="mb-10">
        <h1 className="text-3xl font-extrabold text-slate-900 tracking-tight">Distributor Monitor</h1>
        <p className="mt-2 text-slate-600">Real-time Service Oriented Computing (SOC) demonstration.</p>
      </div>
      
      <div className="bg-white rounded-2xl shadow-sm border border-slate-200 p-8 mb-12">
        <h2 className="text-lg font-semibold text-slate-900 mb-6">Select Product to Compare</h2>
        <div className="flex flex-col sm:flex-row gap-4">
          <div className="flex-1 relative">
            <select 
              value={selectedProduct} 
              onChange={(e) => setSelectedProduct(e.target.value)}
              className="block w-full pl-4 pr-10 py-3 text-base border-gray-200 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 sm:text-sm rounded-xl bg-slate-50 transition-shadow"
            >
              {products.map(p => (
                <option key={p.id} value={p.id}>{p.name}</option>
              ))}
            </select>
          </div>
          <button 
            onClick={fetchQuotes}
            className="inline-flex justify-center items-center px-6 py-3 border border-transparent text-base font-medium rounded-xl text-white bg-indigo-600 hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-indigo-500 transition-colors shadow-lg shadow-indigo-200"
          >
            Get Live Quotes
          </button>
        </div>
      </div>

      {quotes.length > 0 && (
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          {quotes.map((quote, idx) => {
            const isBestPrice = quote.price === Math.min(...quotes.map(q => q.price));
            return (
              <div key={idx} className={`relative rounded-2xl p-6 transition-all duration-300 ${isBestPrice ? 'bg-white ring-2 ring-emerald-500 shadow-xl shadow-emerald-100 scale-105 z-10' : 'bg-white border border-slate-100 shadow-sm hover:shadow-md'}`}>
                {isBestPrice && (
                  <div className="absolute -top-3 left-1/2 transform -translate-x-1/2 bg-emerald-500 text-white text-xs font-bold px-3 py-1 rounded-full shadow-sm">
                    BEST OFFER
                  </div>
                )}
                <h3 className="text-lg font-semibold text-slate-900 mb-1">{quote.distributorName}</h3>
                <div className="flex items-baseline mt-4">
                  <span className="text-4xl font-extrabold text-slate-900 tracking-tight">${quote.price}</span>
                  <span className="ml-1 text-slate-500 text-sm">/unit</span>
                </div>
                <div className="mt-6 pt-6 border-t border-slate-50">
                   <div className="flex items-center justify-between text-sm">
                      <span className="text-slate-500">Delivery</span>
                      <span className="font-medium text-slate-900">{quote.estimatedDeliveryDays} days</span>
                   </div>
                </div>
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
};
