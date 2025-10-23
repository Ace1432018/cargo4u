export interface PackageFormData {
  width: string;
  height: string;
  depth: string;
  weight: string;
}

export interface PriceResult {
  bestCourier: string;
  bestPrice: number;
}

export interface CustomerRequest {
  width: number;
  height: number;
  depth: number;
  weight: number;
  bestCourierName: string;
  bestPrice: number;
  requestedAt: string;
}

export interface AppState {
  formData: PackageFormData;
  result: PriceResult | null;
  requests: CustomerRequest[];
  showRequests: boolean;
  error: string;
}

export interface AppProps {}
