import type {
  CategoryDto,
  CreateProductInput,
  ProductDto,
} from "@/types/catalog";

export const API_BASE_URL =
  process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5009";

export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.name = "ApiError";
    this.status = status;
  }
}

async function extractErrorMessage(
  response: Response,
  fallbackMessage: string
): Promise<string> {
  try {
    const body = (await response.json()) as {
      message?: string;
      title?: string;
      errors?: Record<string, string[]>;
    };

    if (body.message) {
      return body.message;
    }

    if (body.errors) {
      const firstError = Object.values(body.errors).flat()[0];
      if (firstError) {
        return firstError;
      }
    }

    if (body.title) {
      return body.title;
    }
  } catch {
    // Ignore non-JSON error bodies and fall back to default message.
  }

  return `${fallbackMessage} (HTTP ${response.status})`;
}

export async function getCategories(): Promise<CategoryDto[]> {
  const response = await fetch(`${API_BASE_URL}/api/categories`, {
    cache: "no-store",
  });

  if (!response.ok) {
    const message = await extractErrorMessage(
      response,
      "فشل تحميل الأقسام من السيرفر"
    );
    throw new ApiError(response.status, message);
  }

  return (await response.json()) as CategoryDto[];
}

export async function getProducts(): Promise<ProductDto[]> {
  const response = await fetch(`${API_BASE_URL}/api/products`, {
    cache: "no-store",
  });

  if (!response.ok) {
    const message = await extractErrorMessage(
      response,
      "فشل تحميل المنتجات من السيرفر"
    );
    throw new ApiError(response.status, message);
  }

  return (await response.json()) as ProductDto[];
}

export async function createProduct(
  input: CreateProductInput
): Promise<ProductDto> {
  const response = await fetch(`${API_BASE_URL}/api/products`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(input),
  });

  if (!response.ok) {
    const message = await extractErrorMessage(
      response,
      "فشل إضافة المنتج في السيرفر"
    );
    throw new ApiError(response.status, message);
  }

  return (await response.json()) as ProductDto;
}
