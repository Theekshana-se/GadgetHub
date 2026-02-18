import React from 'react';
import { useCart } from '../context/CartContext';
import { Plus } from 'lucide-react';

export const Catalog = () => {
  const { addToCart } = useCart();
  const [products, setProducts] = React.useState<any[]>([]);
  const [loading, setLoading] = React.useState(true);

  // Helper to determine API URL
  const API_URL = 'http://localhost:5185';

  React.useEffect(() => {
    const fetchProducts = async () => {
      try {
        const response = await fetch(`${API_URL}/api/products`);
        if (!response.ok) throw new Error('Failed to fetch products');
        const data = await response.json();
        setProducts(data);
      } catch (error) {
        console.error('Error fetching products:', error);
      } finally {
        setLoading(false);
      }
    };

    fetchProducts();
  }, []);

  if (loading) {
    return (
      <div className="max-w-7xl mx-auto px-4 py-8 text-center">
        <h2 className="text-xl">Loading products...</h2>
      </div>
    );
  }

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
      <div className="text-center mb-12">
        <h1 className="text-4xl font-extrabold text-slate-900 mb-4 tracking-tight">Latest Gadgets</h1>
        <p className="text-lg text-slate-600 max-w-2xl mx-auto">
          Explore our curated collection of premium tech. Parallel quoted for the best price.
        </p>
      </div>
      
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-8">
        {products.map((product) => (
          <div key={product.id} className="group bg-white rounded-2xl shadow-sm hover:shadow-xl transition-all duration-300 border border-slate-100 overflow-hidden hover:-translate-y-1">
            <div className="relative aspect-square overflow-hidden bg-gray-100">
              <img 
                src={product.imageUrl} 
                alt={product.name} 
                className="w-full h-full object-cover group-hover:scale-110 transition-transform duration-500" 
              />
              <div className="absolute inset-0 bg-gradient-to-t from-black/50 to-transparent opacity-0 group-hover:opacity-100 transition-opacity duration-300 flex items-end p-4">
                 <span className="text-white text-sm font-medium">View Details</span>
              </div>
            </div>
            <div className="p-6">
              <div className="flex justify-between items-start mb-2">
                <h2 className="text-lg font-bold text-slate-900 leading-tight">{product.name}</h2>
                <span className="bg-indigo-50 text-indigo-700 text-xs font-bold px-2.5 py-1 rounded-full border border-indigo-100">
                  ${product.price}
                </span>
              </div>
              <p className="text-slate-500 text-sm mb-6 line-clamp-2">{product.description}</p>
              
              <button
                onClick={() => addToCart({ productId: product.id, name: product.name, price: product.price, quantity: 1 })}
                className="w-full flex items-center justify-center space-x-2 bg-slate-900 text-white py-2.5 rounded-xl hover:bg-indigo-600 active:bg-indigo-700 transition-colors font-medium"
              >
                <Plus className="h-5 w-5" />
                <span>Add to Cart</span>
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
