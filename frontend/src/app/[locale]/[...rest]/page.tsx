import { notFound } from 'next/navigation';

/** Without this route an unknown address would show the untranslated page of Next.js. */
export default function UnknownPage() {
  notFound();
}
