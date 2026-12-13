import { Link } from "react-router";

// Ontvang een blogpost als prop, toon titel en jaar en bouw de link met het id.
export default function BlogPostCard({ blogpost }) {
  return (
    <article className="group flex flex-col justify-between rounded-2xl border border-white/10 bg-white/5 p-7 shadow-xl shadow-black/10 transition hover:-translate-y-1 hover:border-amber-400/50 hover:bg-white/10">
      <div>
        <p className="mb-5 text-xs font-bold uppercase tracking-[0.2em] text-amber-400">Blogpost {blogpost.id} · {blogpost.publicationDate.slice(0, 10)}</p>
        <h3 className="mb-3 text-2xl font-bold tracking-tight text-white">{blogpost.title}</h3>
        <p className="text-sm text-slate-400">Ontdek meer over dit blogpost.</p>
      </div>
      <Link to={`/blogposts/${blogpost.id}`} className="mt-10 inline-flex w-fit items-center rounded-lg bg-amber-400 px-5 py-3 text-sm font-bold text-slate-950 transition group-hover:bg-amber-300">
        Bekijk blogpost <span aria-hidden="true" className="ml-3">→</span>
      </Link>
    </article>
  );
}
