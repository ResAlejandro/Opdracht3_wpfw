import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { getBlogPosts } from "../api/blogPosts";

export default function BlogPostList() {
  const [posts, setPosts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const controller = new AbortController();

    getBlogPosts(controller.signal)
      .then(setPosts)
      .catch((error) => {
        if (error.name !== "AbortError") setError(error);
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, []);

  if (loading) return <p role="status">Blogposts laden…</p>;
  if (error) return <p role="alert">Blogposts konden niet worden geladen: {error.message}</p>;
  if (posts.length === 0) return <p>Er zijn nog geen blogposts.</p>;

  return (
    <section>
     
      <ul>
        {posts.map((p) => (
          <li key={p.id}>
            <Link to={`/blogposts/${p.id}`}>{p.title}</Link>{" "}
            ({new Date(p.publicationDate).toLocaleDateString("nl-NL")})
          </li>
        ))}
      </ul>
    </section>
  );
}