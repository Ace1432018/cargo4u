import { useState } from 'react';
import './App.css';
import { PackageFormData, PriceResult, CustomerRequest } from './App.props';
import { calculatePrice, fetchAllRequests } from './App.logic';
import { AppView } from './App.view';

function App() {
  const [formData, setFormData] = useState<PackageFormData>({
    width: '',
    height: '',
    depth: '',
    weight: ''
  });
  const [result, setResult] = useState<PriceResult | null>(null);
  const [requests, setRequests] = useState<CustomerRequest[]>([]);
  const [showRequests, setShowRequests] = useState<boolean>(false);
  const [error, setError] = useState<string>('');

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setResult(null);

    try {
      const data = await calculatePrice(formData);
      setResult(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to connect to the API');
    }
  };

  const handleViewRequests = async () => {
    setError('');

    try {
      const data = await fetchAllRequests();
      setRequests(data);
      setShowRequests(true);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to connect to the API');
    }
  };

  return (
    <AppView
      formData={formData}
      result={result}
      requests={requests}
      showRequests={showRequests}
      error={error}
      onFormChange={handleChange}
      onSubmit={handleSubmit}
      onViewRequests={handleViewRequests}
    />
  );
}

export default App;
