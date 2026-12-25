import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "سوبرماركت أبو عمار",
  description: "نظام إدارة سوبرماركت أبو عمار",
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <html lang="ar" dir="rtl" className="h-full">
      <body
        suppressHydrationWarning
        className="min-h-full bg-slate-50 text-slate-900 antialiased"
      >
        {children}
      </body>
    </html>
  );
}
