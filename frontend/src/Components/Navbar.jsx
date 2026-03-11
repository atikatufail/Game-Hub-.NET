import { Link } from "react-router-dom";

export default function Navbar() {
  return (
    <nav className="bg-gradient-to-r from-indigo-600 to-purple-600 shadow-lg">
      <div className="max-w-7xl mx-auto px-4 py-4 flex justify-between items-center">
        <h1 className="text-white text-2xl font-bold tracking-wide">
          🎮 Game Store
        </h1>
        <div className="space-x-6">
          <Link to="/" className="text-white hover:text-yellow-300 transition">
            Home
          </Link>
          <Link
            to="/create"
            className="text-white bg-yellow-400 hover:bg-yellow-500 px-3 py-1 rounded-lg transition"
          >
            Add Game
          </Link>
        </div>
      </div>
    </nav>
  );
}
