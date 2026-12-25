import Link from "next/link";

export default function Home() {
  return (
    <main className="mx-auto flex min-h-screen max-w-3xl flex-col justify-center px-6 py-12">
      <section className="rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
        <span className="inline-block rounded-full bg-emerald-100 px-3 py-1 text-sm font-medium text-emerald-800">
          تأسيس الواجهة — المستوى السادس
        </span>

        <h1 className="mt-4 text-3xl font-bold text-slate-900">
          سوبرماركت أبو عمار
        </h1>

        <p className="mt-3 text-base leading-7 text-slate-600">
          واجهة النظام المبدئية باللغة العربية ومن اليمين إلى اليسار، مبنية
          باستخدام Next.js و TypeScript و Tailwind CSS على البورت 3000.
        </p>

        <div className="mt-6 flex flex-wrap items-center gap-4">
          <Link
            href="/products"
            className="rounded-xl bg-emerald-600 px-5 py-3 text-sm font-semibold text-white transition hover:bg-emerald-700"
          >
            عرض المنتجات
          </Link>
        </div>
      </section>
    </main>
  );
}
