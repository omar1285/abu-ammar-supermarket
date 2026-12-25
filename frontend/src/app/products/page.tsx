"use client";

import { useCallback, useEffect, useState } from "react";
import Link from "next/link";
import AddProductForm from "@/components/AddProductForm";
import { API_BASE_URL, getCategories, getProducts } from "@/lib/api";
import type { CategoryDto, ProductDto } from "@/types/catalog";

export default function ProductsPage() {
  const [products, setProducts] = useState<ProductDto[]>([]);
  const [categories, setCategories] = useState<CategoryDto[]>([]);
  const [showAddForm, setShowAddForm] = useState(true);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);

    try {
      const [productsData, categoriesData] = await Promise.all([
        getProducts(),
        getCategories(),
      ]);
      setProducts(productsData);
      setCategories(categoriesData);
    } catch (err) {
      const message =
        err instanceof Error ? err.message : "حدث خطأ غير متوقع أثناء الاتصال.";
      setError(message);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadData();
  }, [loadData]);

  function handleProductCreated(created: ProductDto) {
    setProducts((prev) => [...prev, created]);
  }

  return (
    <main className="mx-auto max-w-6xl px-6 py-10">
      <header className="mb-8 flex flex-wrap items-center justify-between gap-4">
        <div>
          <Link
            href="/"
            className="text-sm font-medium text-emerald-700 hover:underline"
          >
            العودة إلى الرئيسية
          </Link>
          <h1 className="mt-2 text-3xl font-bold text-slate-900">
            قائمة المنتجات
          </h1>
          <p className="mt-1 text-sm text-slate-600">
            سوبرماركت أبو عمار — البيانات محمّلة مباشرة من خادم البيانات
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-3">
          {!loading && !error && (
            <span className="rounded-full bg-emerald-100 px-3 py-1 text-sm font-medium text-emerald-800">
              عدد المنتجات: {products.length}
            </span>
          )}
          <button
            type="button"
            onClick={() => setShowAddForm((prev) => !prev)}
            className="rounded-lg bg-emerald-600 px-4 py-2 text-sm font-medium text-white transition hover:bg-emerald-700"
          >
            {showAddForm ? "إخفاء نموذج الإضافة" : "إضافة منتج جديد"}
          </button>
          <button
            type="button"
            onClick={() => void loadData()}
            disabled={loading}
            className="rounded-lg bg-slate-900 px-4 py-2 text-sm font-medium text-white transition hover:bg-slate-700 disabled:opacity-50"
          >
            {loading ? "جاري التحميل..." : "تحديث"}
          </button>
        </div>
      </header>

      {!loading && !error && showAddForm && (
        <AddProductForm
          categories={categories}
          onProductCreated={handleProductCreated}
        />
      )}

      {loading && (
        <div className="rounded-2xl border border-slate-200 bg-white p-8 text-center text-slate-600 shadow-sm">
          جاري تحميل المنتجات من السيرفر...
        </div>
      )}

      {!loading && error && (
        <div className="rounded-2xl border border-red-200 bg-red-50 p-6 text-red-900 shadow-sm">
          <h2 className="text-lg font-bold">تعذّر الاتصال بخادم البيانات</h2>
          <p className="mt-2 text-sm">{error}</p>
          <p className="mt-3 text-sm text-red-800">
            تأكد أن خادم الباك إند يعمل على العنوان {API_BASE_URL}، وافتح نافذة
            المطور في المتصفح بالضغط على F12 ثم تبويب Console لمشاهدة تفاصيل
            الخطأ.
          </p>
        </div>
      )}

      {!loading && !error && products.length === 0 && (
        <div className="rounded-2xl border border-slate-200 bg-white p-8 text-center text-slate-600 shadow-sm">
          لا توجد منتجات نشطة حاليًا.
        </div>
      )}

      {!loading && !error && products.length > 0 && (
        <div className="overflow-x-auto rounded-2xl border border-slate-200 bg-white shadow-sm">
          <table className="min-w-full divide-y divide-slate-200 text-right text-sm">
            <thead className="bg-slate-100 text-slate-700">
              <tr>
                <th className="px-4 py-3 font-semibold">#</th>
                <th className="px-4 py-3 font-semibold">اسم المنتج</th>
                <th className="px-4 py-3 font-semibold">الباركود</th>
                <th className="px-4 py-3 font-semibold">القسم</th>
                <th className="px-4 py-3 font-semibold">سعر البيع</th>
                <th className="px-4 py-3 font-semibold">الكمية المتاحة</th>
                <th className="px-4 py-3 font-semibold">حد التنبيه</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100">
              {products.map((product) => (
                <tr key={product.id} className="hover:bg-slate-50">
                  <td className="px-4 py-3 text-slate-500">{product.id}</td>
                  <td className="px-4 py-3 font-medium text-slate-900">
                    {product.name}
                  </td>
                  <td className="px-4 py-3 font-mono text-xs text-slate-600">
                    {product.barcode ?? "—"}
                  </td>
                  <td className="px-4 py-3 text-slate-700">
                    {product.categoryName}
                  </td>
                  <td className="px-4 py-3 font-semibold text-emerald-700">
                    {product.sellingPrice.toFixed(2)} ج.م
                  </td>
                  <td className="px-4 py-3 text-slate-700">
                    {product.quantity}
                  </td>
                  <td className="px-4 py-3 text-slate-600">
                    {product.lowStockThreshold}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </main>
  );
}
