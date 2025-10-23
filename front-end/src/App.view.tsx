import { PackageFormData, PriceResult, CustomerRequest } from './App.props';

interface AppViewProps {
  formData: PackageFormData;
  result: PriceResult | null;
  requests: CustomerRequest[];
  showRequests: boolean;
  error: string;
  onFormChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
  onSubmit: (e: React.FormEvent) => void;
  onViewRequests: () => void;
}

export const AppView = ({
  formData,
  result,
  requests,
  showRequests,
  error,
  onFormChange,
  onSubmit,
  onViewRequests
}: AppViewProps) => {
  return (
    <div className="App">
      <div className="container">
        <h1>Cargo4You Price Calculator</h1>

        <form onSubmit={onSubmit} className="calculator-form">
          <div className="form-group">
            <label>Width (cm):</label>
            <input
              type="number"
              name="width"
              value={formData.width}
              onChange={onFormChange}
              required
              step="0.01"
            />
          </div>

          <div className="form-group">
            <label>Height (cm):</label>
            <input
              type="number"
              name="height"
              value={formData.height}
              onChange={onFormChange}
              required
              step="0.01"
            />
          </div>

          <div className="form-group">
            <label>Depth (cm):</label>
            <input
              type="number"
              name="depth"
              value={formData.depth}
              onChange={onFormChange}
              required
              step="0.01"
            />
          </div>

          <div className="form-group">
            <label>Weight (kg):</label>
            <input
              type="number"
              name="weight"
              value={formData.weight}
              onChange={onFormChange}
              required
              step="0.01"
            />
          </div>

          <button type="submit" className="btn-primary">Calculate Price</button>
        </form>

        {error && <div className="error">{error}</div>}

        {result && (
          <div className="result">
            <h2>Best Option</h2>
            <p><strong>Courier:</strong> {result.bestCourier}</p>
            <p><strong>Price:</strong> €{result.bestPrice.toFixed(2)}</p>
          </div>
        )}

        <button onClick={onViewRequests} className="btn-secondary">
          View All Requests
        </button>

        {showRequests && (
          <div className="requests-section">
            <h2>All Requests</h2>
            {requests.length === 0 ? (
              <p>No requests found</p>
            ) : (
              <table className="requests-table">
                <thead>
                  <tr>
                    <th>Width</th>
                    <th>Height</th>
                    <th>Depth</th>
                    <th>Weight</th>
                    <th>Courier</th>
                    <th>Price</th>
                    <th>Date</th>
                  </tr>
                </thead>
                <tbody>
                  {requests.map((req, index) => (
                    <tr key={index}>
                      <td>{req.width}</td>
                      <td>{req.height}</td>
                      <td>{req.depth}</td>
                      <td>{req.weight}</td>
                      <td>{req.bestCourierName}</td>
                      <td>€{req.bestPrice.toFixed(2)}</td>
                      <td>{new Date(req.requestedAt).toLocaleString()}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>
        )}
      </div>
    </div>
  );
};
