import React from 'react';
import { useLocation, Link } from 'react-router-dom';
import { CheckCircle } from 'lucide-react';

export const Confirmation = () => {
  const location = useLocation();
  const order = location.state?.order;

  if (!order) return <div className="p-8">No order details found.</div>;

  return (
    <div className="max-w-3xl mx-auto px-4 py-16 text-center">
      <div className="flex justify-center mb-6">
        <CheckCircle className="h-24 w-24 text-green-500" />
      </div>
      <h1 className="text-4xl font-bold text-gray-900 mb-4">Order Confirmed!</h1>
      <p className="text-xl text-gray-600 mb-8">
        Thank you for your purchase. We are processing your order.
      </p>

      <div className="bg-white shadow-lg rounded-lg p-8 text-left max-w-lg mx-auto">
        <div className="space-y-4">
          <div className="flex justify-between border-b pb-2">
            <span className="text-gray-600">Order ID:</span>
            <span className="font-mono font-medium">{order.orderId}</span>
          </div>
          <div className="flex justify-between border-b pb-2">
            <span className="text-gray-600">Total Amount:</span>
            <span className="font-bold">${order.totalAmount}</span>
          </div>
          <div className="flex justify-between border-b pb-2">
            <span className="text-gray-600">Status:</span>
            <span className="text-green-600 font-medium">{order.status}</span>
          </div>
          <div className="bg-blue-50 p-4 rounded-md mt-4">
            <h3 className="font-semibold text-blue-900 mb-1">Fulfillment Details</h3>
            <p className="text-sm text-blue-800">
              Your order is being fulfilled by: <span className="font-bold">{order.assignedDistributor}</span>
            </p>
          </div>
        </div>
      </div>

      <div className="mt-8">
        <Link to="/" className="text-blue-600 hover:text-blue-800 font-medium">
          Continue Shopping
        </Link>
      </div>
    </div>
  );
};
