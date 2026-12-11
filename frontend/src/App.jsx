import { Link, Navigate, Route, Routes, useLocation } from 'react-router-dom';
import { AuthProvider, useAuth } from "./auth/AuthContext.jsx";
import LoginPage from './pages/LoginPage.jsx';
import RegisterPage from './pages/RegisterPage.jsx';
import ProjectList from './pages/ProjectList';
import ProjectDetail from './pages/ProjectDetail';
import BlogPostList from './pages/BlogPostList';
import BlogPostDetail from './pages/BlogPostDetail';


function Layout() {
  const { user, authStatus, logout } = useAuth();
  const { pathname } = useLocation();

  const inBlogposts = pathname.startsWith("/blogposts");
  const naam = inBlogposts ? "Blogpost" : "Project";
  const home = inBlogposts ? "/blogposts" : "/projects";

  return (
    <div className="flex min-h-screen flex-col">
      <header className="border-b border-white/10 bg-slate-950/40">
        <div className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-4 px-6 py-6">
          <Link to={home} className="text-2xl font-black tracking-tight text-white">
            {naam}<span className="text-amber-400">Lab</span>
          </Link>
          <nav aria-label="Hoofdnavigatie" className="flex flex-wrap items-center gap-3">
            <Link to="/projects" className="rounded-full border border-white/15 px-5 py-2 text-sm font-medium text-slate-200 transition hover:border-amber-400 hover:text-amber-300">
              Projecten
            </Link>
            
            <Link to="/blogposts" className="rounded-full border border-white/15 px-5 py-2 text-sm font-medium text-slate-200 transition hover:border-amber-400 hover:text-amber-300">
              Blogposts
            </Link>

            {authStatus === "ready" && (user ? <>
              <span className="break-all text-sm text-slate-300">{user.username} · {user.roles.join(", ")}</span>
              <button className="btn-secondary" onClick={logout}>Uitloggen</button>
            </> : <>
              <Link className="btn-secondary" to="/login">Inloggen</Link>
              <Link className="btn-secondary" to="/register">Registreren</Link>
            </>)}
          </nav>
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl flex-1 px-6 py-14">
       <Routes>
          <Route path="/" element={<Navigate to="/projects" replace />} />
          <Route path="/projects" element={<ProjectList />} />
          <Route path="/projects/:id" element={<ProjectDetail />} />
          <Route path="/blogposts" element={<BlogPostList />} />
          <Route path="/blogposts/:id" element={<BlogPostDetail />} />
          <Route path="/login" element={user ? <Navigate to={home} replace /> : <LoginPage />} />
          <Route path="/register" element={user ? <Navigate to={home} replace /> : <RegisterPage />} />
          <Route path="*" element={<p>Pagina niet geonden</p>} />
        </Routes>
      </main>

      <footer className="border-t border-white/10 px-6 py-6 text-center text-sm text-slate-500">
        Opdracht 5 WPFW 
      </footer>
    </div>
  );
}

// Plaats de pagina’s onder AuthProvider zodat ze dezelfde sessie kunnen lezen.
export default function App() {
  return <AuthProvider><Layout /></AuthProvider>;
}
