import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { getBlogPost } from "../api/blogPosts";

export default function BlogPostDetail() {
  const { id } = useParams();
  return <BlogPostDetailContent key={id} id={id} />;
}

function BlogPostDetailContent({ id }) {
  const [post, setPost] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const controller = new AbortController();

    getBlogPost(id, controller.signal)
      .then(setPost)
      .catch((error) => {
        if (error.name !== "AbortError") setError(error);
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, [id]);

  if (loading) return <p role="status">Blogpost laden…</p>;
  if (error?.status === 404) return <p role="alert">Deze blogpost bestaat niet.</p>;
  if (error) return <p role="alert">Blogpost kon niet worden geladen: {error.message}</p>;

  return (
    <article>
      <h1>{post.title}</h1>
      <p>Gepubliceerd op {new Date(post.publicationDate).toLocaleDateString("nl-NL")}</p>
      <p>{post.text}</p>
      <br />
      <Link to="/blogposts">← Terug naar overzicht</Link>
    </article>
  );
}