export default function GameCard({ game, onDelete }) {
  return (
    <div className="bg-gradient-to-br from-purple-500 to-indigo-600 text-white rounded-xl shadow-lg transform transition-all hover:scale-105 hover:shadow-2xl p-6">
      <h2 className="text-2xl font-bold mb-1">{game.name}</h2>
      <p className="text-sm opacity-90">{game.genre}</p>
      <p className="text-lg font-semibold mt-2">${game.price}</p>
      <p className="text-sm mt-1">Release: {game.releaseDate}</p>
      <div className="flex gap-2 mt-4">
        <a
          href={`/edit/${game.id}`}
          className="bg-yellow-400 hover:bg-yellow-500 text-black px-3 py-1 rounded-lg transition"
        >
          Edit
        </a>
        <button
          onClick={() => onDelete(game.id)}
          className="bg-red-500 hover:bg-red-600 px-3 py-1 rounded-lg transition"
        >
          Delete
        </button>
      </div>
    </div>
  );
}
