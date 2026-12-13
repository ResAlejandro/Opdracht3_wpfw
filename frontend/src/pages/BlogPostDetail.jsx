import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { getBlogPost } from "../api/blogPosts";

export default function BlogPostDetail() {
  const { id } = useParams();
  // key={id}: bij een ander id start React een nieuwe component met lege state
  return <BlogPostDetailContent key={id} id={id} />;
}

function BlogPostDetailContent({ id }) {
  const [blogPost, setBlogPost] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const controller = new AbortController();

    getBlogPost(id, controller.signal)
      .then(setBlogPost)
      .catch((error) => {
        if (error.name !== "AbortError") setError(error);
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, [id]);

  if (loading) return <p role="status">BlogPost laden…</p>;
  if (error?.status === 404) return <p role="alert">Dit blogPost bestaat niet.</p>;
  if (error) return <p role="alert">BlogPost kon niet worden geladen: {error.message}</p>;

  
  return (
     <article className="mx-auto max-w-3xl rounded-3xl border border-white/10 bg-white/5 p-8 shadow-2xl sm:p-12">
      <p className="mb-5 text-sm font-bold uppercase tracking-[0.25em] text-amber-400">Blogpost {blogPost.id}</p>
      <h1 className="mb-6 text-4xl font-black tracking-tight text-white sm:text-5xl">{blogPost.title}</h1>
      <p className="mb-5 text-lg text-slate-300"> <span className="font-semibold text-white">{blogPost.text}</span></p>
      <p className="mb-5 text-lg text-slate-300">Publicatie datum: <span className="font-semibold text-white">{blogPost.publicationDate.slice(0, 10)}</span></p>
     
      <Link to="/blogposts" className="inline-flex rounded-lg border border-amber-400/60 px-5 py-3 font-semibold text-amber-300 transition hover:bg-amber-400 hover:text-slate-950">
        ← Terug naar blogposts
      </Link>
    </article>
  
  );
}