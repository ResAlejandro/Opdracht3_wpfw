import { useEffect, useState } from "react";
import BlogPostCard from "../components/BlogPostCard.jsx";
import BlogPostForm from "../components/BlogPostForm.jsx";
import { useAuth } from "../auth/AuthContext.jsx";
import { getBlogPosts, createBlogPost, updateBlogPost, deleteBlogPost } from "../api/blogPosts.js";

export default function BlogPostList() {
  // Lees de schrijfrechten en houd blogPosts, laadstatus, formulier en meldingen bij in React-state.
  const { canEdit } = useAuth();
  const [blogPosts, setBlogPosts] = useState([]);
  const [status, setStatus] = useState("loading");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [editing, setEditing] = useState(undefined);
  const [busy, setBusy] = useState(false);

  const showButton = true; // Om knop add,create en delete te tonen voor test mogelijkheden

  // Haal blogposts op. Sla een geannuleerd antwoord over. Bewaar de lijst en kies success of empty.
  async function loadBlogPosts(signal) {
    const data = await getBlogPosts(signal);
    if (signal?.aborted) {
      return;
    }
    setBlogPosts(data);
    if (data.length > 0) {
      setStatus("success");
    } else {
      setStatus("empty");
    }
  }
  // Start het ophalen na de eerste render. Toon echte fouten en annuleer bij opruimen.
  useEffect(() => {
    const controller = new AbortController();
    loadBlogPosts(controller.signal).catch((error) => {
      if (error.name !== "AbortError") {
        setError(error.message);
        setStatus("error");
      }
    });
    return () => {
      controller.abort();
    };
  }, []);

  // Als editing een blogpost is: wijzig die. Anders: voeg toe. Sluit bij succes het formulier en laad de lijst opnieuw.
  async function saveBlogPost(blogpost) {
    setBusy(true);
    setError("");
    setMessage("");
    try {
      if (editing) {
        // editing bevat een bestaande blogpost met een id: wijzigen (PUT).
        await updateBlogPost(editing.id, blogpost);
      } else {
        // editing is null: een nieuwe blogpost toevoegen (POST).
        await createBlogPost(blogpost);
      }

      // Beide paden komen hier weer samen.
      setEditing(undefined);
      await loadBlogPosts();
      setMessage("BlogPost opgeslagen.");
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }
  // Vraag bevestiging, verwijder op id en laad de lijst opnieuw. Toon de uitkomst.
  async function removeBlogPost(blogpost) {
    if (!window.confirm(`Weet je zeker dat je blogpost '${blogpost.title}' wilt verwijderen?`)) {
      return;
    }
    setBusy(true);
    setError("");
    setMessage("");
    try {
      await deleteBlogPost(blogpost.id);
      await loadBlogPosts();
      setMessage("BlogPost verwijderd.");
    } catch (error) {
      setError(error.message);
    } finally {
      setBusy(false);
    }
  }

  // Toon de laadstatus en meldingen. Toon per blogpost een kaart en, bij schrijfrechten, beheerknoppen.
  return (
    <section aria-label="Blogposts">
      
      {message && <p role="status" className="success">{message}</p>}
      {error && <p role="alert">{error}</p>}

      {showButton && (
        <>
          <button
            className="btn-primary mb-7"
            onClick={() => setEditing(null)}
            disabled={busy}
          >
            Nieuwe blogpost toevoegen
          </button>

          {/* undefined = formulier dicht; null = nieuwe blogpost; object = wijzigen */}
          {editing !== undefined && (
            <BlogPostForm
              blogpost={editing}
              onSave={saveBlogPost}
              onCancel={() => setEditing(undefined)}
              busy={busy}
            />
          )}
        </>
      )}

      {status === "loading" && <p role="status">blogposts laden…</p>}
      {status === "error" && <p>De lijst is niet beschikbaar.</p>}
      {status === "empty" && <p>Er zijn nog geen blogposts.</p>}

      {status === "success" && (
        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {blogPosts.map((blogpost) => (
            <div key={blogpost.id} className="grid content-start gap-2">
              <BlogPostCard blogpost={blogpost} />

              {showButton && (
                <div className="actions">
                  <button
                    className="btn-secondary"
                    onClick={() => setEditing(blogpost)}
                    disabled={busy}
                  >
                    Wijzigen
                  </button>
                  <button
                    className="btn-secondary"
                    onClick={() => removeBlogPost(blogpost)}
                    disabled={busy}
                  >
                    Verwijderen
                  </button>
                </div>
              )}
            </div>
          ))}
        </div>
      )}
    </section>
  );
}
