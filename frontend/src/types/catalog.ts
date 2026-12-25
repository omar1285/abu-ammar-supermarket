export interface CategoryDto {
  id: number;
  name: string;
  isActive: boolean;
}

export interface ProductDto {
  id: number;
  name: string;
  barcode: string | null;
  categoryId: number;
  categoryName: string;
  purchaseCost: number;
  sellingPrice: number;
  quantity: number;
  lowStockThreshold: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface CreateProductInput {
  name: string;
  barcode: string | null;
  categoryId: number;
  purchaseCost: number;
  sellingPrice: number;
  lowStockThreshold: number;
}
