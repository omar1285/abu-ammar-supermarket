"use client";

import { useState, type FormEvent } from "react";
import { ApiError, createProduct } from "@/lib/api";
import type {
  CategoryDto,
  CreateProductInput,
  ProductDto,
} from "@/types/catalog";

interface AddProductFormProps {
  categories: CategoryDto[];
  onProductCreated: (product: ProductDto) => void;
}

interface FieldErrors {
  name?: string;
  barcode?: string;
  categoryId?: string;
  purchaseCost?: string;
  sellingPrice?: string;
  lowStockThreshold?: string;
}

export default function AddProductForm({
  categories,
  onProductCreated,
}: AddProductFormProps) {
  const [name, setName] = useState("");
  const [barcode, setBarcode] = useState("");
  const [categoryId, setCategoryId] = useState(
    categories.length > 0 ? String(categories[0].id) : ""
  );
  const [purchaseCost, setPurchaseCost] = useState("");
  const [sellingPrice, setSellingPrice] = useState("");
  const [lowStockThreshold, setLowStockThreshold] = useState("5");

  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [serverError, setServerError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  function validateForm(): {
    errors: FieldErrors;
    payload: CreateProductInput | null;
  } {
    const errors: FieldErrors = {};

    const trimmedName = name.trim();
    if (!trimmedName) {
      errors.name = "اسم المنتج مطلوب.";
    } else if (trimmedName.length > 200) {
      errors.name = "اسم المنتج يجب ألا يتجاوز 200 حرف.";
    }

    const trimmedBarcode = barcode.trim();
    if (trimmedBarcode.length > 100) {
      errors.barcode = "الباركود يجب ألا يتجاوز 100 حرف.";
    }

    const parsedCategoryId = Number(categoryId);
    if (!categoryId || !Number.isInteger(parsedCategoryId) || parsedCategoryId < 1) {
      errors.categoryId = "اختر قسمًا صحيحًا للمنتج.";
    }

    const parsedPurchaseCost = Number(purchaseCost);
    if (
      purchaseCost.trim() === "" ||
      Number.isNaN(parsedPurchaseCost) ||
      parsedPurchaseCost < 0
    ) {
      errors.purchaseCost = "سعر الشراء يجب أن يكون رقمًا أكبر من أو يساوي 0.";
    }

    const parsedSellingPrice = Number(sellingPrice);
    if (
      sellingPrice.trim() === "" ||
      Number.isNaN(parsedSellingPrice) ||
      parsedSellingPrice < 0
    ) {
      errors.sellingPrice = "سعر البيع يجب أن يكون رقمًا أكبر من أو يساوي 0.";
    }

    const parsedThreshold = Number(lowStockThreshold);
    if (
      lowStockThreshold.trim() === "" ||
      Number.isNaN(parsedThreshold) ||
      parsedThreshold < 0
    ) {
      errors.lowStockThreshold =
        "حد التنبيه يجب أن يكون رقمًا أكبر من أو يساوي 0.";
    }

    if (Object.keys(errors).length > 0) {
      return { errors, payload: null };
    }

    return {
      errors: {},
      payload: {
        name: trimmedName,
        barcode: trimmedBarcode === "" ? null : trimmedBarcode,
        categoryId: parsedCategoryId,
        purchaseCost: parsedPurchaseCost,
        sellingPrice: parsedSellingPrice,
        lowStockThreshold: parsedThreshold,
      },
    };
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setServerError(null);
    setSuccessMessage(null);

    const { errors, payload } = validateForm();
    setFieldErrors(errors);

    if (!payload) {
      return;
    }

    setSubmitting(true);
    try {
      const created = await createProduct(payload);
      onProductCreated(created);
      setSuccessMessage(`تم إضافة المنتج "${created.name}" بنجاح (رقم #${created.id}).`);

      setName("");
      setBarcode("");
      setPurchaseCost("");
      setSellingPrice("");
      setLowStockThreshold("5");
    } catch (err) {
      if (err instanceof ApiError) {
        setServerError(`رفض السيرفر الطلب (HTTP ${err.status}): ${err.message}`);
      } else if (err instanceof Error) {
        setServerError(err.message);
      } else {
        setServerError("حدث خطأ غير متوقع أثناء حفظ المنتج.");
      }
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <section className="mb-8 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
      <div className="mb-5">
        <h2 className="text-xl font-bold text-slate-900">إضافة منتج جديد</h2>
        <p className="mt-1 text-sm text-slate-600">
          يتم التحقق من صحة البيانات في الواجهة أولًا، ثم يتحقق منها الباك إند
          مرة أخرى قبل الحفظ في قاعدة البيانات.
        </p>
      </div>

      {serverError && (
        <div className="mb-4 rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-900">
          <p className="font-semibold">خطأ من السيرفر</p>
          <p className="mt-1">{serverError}</p>
        </div>
      )}

      {successMessage && (
        <div className="mb-4 rounded-xl border border-emerald-200 bg-emerald-50 p-4 text-sm font-medium text-emerald-900">
          {successMessage}
        </div>
      )}

      <form onSubmit={handleSubmit} noValidate className="grid gap-4 sm:grid-cols-2">
        <div>
          <label
            htmlFor="product-name"
            className="mb-1 block text-sm font-medium text-slate-700"
          >
            اسم المنتج *
          </label>
          <input
            id="product-name"
            type="text"
            value={name}
            onChange={(e) => setName(e.target.value)}
            placeholder="مثال: مكرونة قلم 400 جم"
            className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-emerald-600 focus:outline-none"
          />
          {fieldErrors.name && (
            <p className="mt-1 text-xs font-medium text-red-600">
              {fieldErrors.name}
            </p>
          )}
        </div>

        <div>
          <label
            htmlFor="product-barcode"
            className="mb-1 block text-sm font-medium text-slate-700"
          >
            الباركود (اختياري)
          </label>
          <input
            id="product-barcode"
            type="text"
            value={barcode}
            onChange={(e) => setBarcode(e.target.value)}
            placeholder="مثال: DEMO-0021"
            className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-emerald-600 focus:outline-none"
          />
          {fieldErrors.barcode && (
            <p className="mt-1 text-xs font-medium text-red-600">
              {fieldErrors.barcode}
            </p>
          )}
        </div>

        <div>
          <label
            htmlFor="product-category"
            className="mb-1 block text-sm font-medium text-slate-700"
          >
            القسم *
          </label>
          <select
            id="product-category"
            value={categoryId}
            onChange={(e) => setCategoryId(e.target.value)}
            className="w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-900 focus:border-emerald-600 focus:outline-none"
          >
            <option value="">اختر القسم</option>
            {categories.map((cat) => (
              <option key={cat.id} value={cat.id}>
                {cat.name}
              </option>
            ))}
          </select>
          {fieldErrors.categoryId && (
            <p className="mt-1 text-xs font-medium text-red-600">
              {fieldErrors.categoryId}
            </p>
          )}
        </div>

        <div>
          <label
            htmlFor="product-purchase-cost"
            className="mb-1 block text-sm font-medium text-slate-700"
          >
            سعر الشراء بالجنيه *
          </label>
          <input
            id="product-purchase-cost"
            type="number"
            step="0.01"
            value={purchaseCost}
            onChange={(e) => setPurchaseCost(e.target.value)}
            placeholder="مثال: 12.50"
            className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-emerald-600 focus:outline-none"
          />
          {fieldErrors.purchaseCost && (
            <p className="mt-1 text-xs font-medium text-red-600">
              {fieldErrors.purchaseCost}
            </p>
          )}
        </div>

        <div>
          <label
            htmlFor="product-selling-price"
            className="mb-1 block text-sm font-medium text-slate-700"
          >
            سعر البيع بالجنيه *
          </label>
          <input
            id="product-selling-price"
            type="number"
            step="0.01"
            value={sellingPrice}
            onChange={(e) => setSellingPrice(e.target.value)}
            placeholder="مثال: 16.00"
            className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-emerald-600 focus:outline-none"
          />
          {fieldErrors.sellingPrice && (
            <p className="mt-1 text-xs font-medium text-red-600">
              {fieldErrors.sellingPrice}
            </p>
          )}
        </div>

        <div>
          <label
            htmlFor="product-threshold"
            className="mb-1 block text-sm font-medium text-slate-700"
          >
            حد التنبيه لانخفاض المخزون *
          </label>
          <input
            id="product-threshold"
            type="number"
            step="1"
            value={lowStockThreshold}
            onChange={(e) => setLowStockThreshold(e.target.value)}
            placeholder="مثال: 5"
            className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-emerald-600 focus:outline-none"
          />
          {fieldErrors.lowStockThreshold && (
            <p className="mt-1 text-xs font-medium text-red-600">
              {fieldErrors.lowStockThreshold}
            </p>
          )}
        </div>

        <div className="sm:col-span-2 flex items-center justify-between pt-2">
          <p className="text-xs text-slate-500">
            ملاحظة: الكمية المتاحة تبدأ بصفر وتُحسب تلقائيًا من دفعات المخزون
            الواردة لاحقًا.
          </p>
          <button
            type="submit"
            disabled={submitting || categories.length === 0}
            className="rounded-xl bg-emerald-600 px-5 py-2.5 text-sm font-semibold text-white transition hover:bg-emerald-700 disabled:opacity-50"
          >
            {submitting ? "جاري الحفظ..." : "حفظ المنتج"}
          </button>
        </div>
      </form>
    </section>
  );
}
