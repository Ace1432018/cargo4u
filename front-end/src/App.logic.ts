import { PackageFormData } from './App.props';

const API_BASE_URL = 'http://localhost:5144/api/package';

export const calculatePrice = async (formData: PackageFormData) => {
  const response = await fetch(`${API_BASE_URL}/calculate`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({
      width: parseFloat(formData.width),
      height: parseFloat(formData.height),
      depth: parseFloat(formData.depth),
      weight: parseFloat(formData.weight)
    })
  });

  const data = await response.json();

  if (!response.ok) {
    throw new Error(data.error || 'Failed to calculate price');
  }

  return data;
};

export const fetchAllRequests = async () => {
  const response = await fetch(`${API_BASE_URL}/requests`);
  const data = await response.json();

  if (!response.ok) {
    throw new Error('Failed to fetch requests');
  }

  return data;
};
