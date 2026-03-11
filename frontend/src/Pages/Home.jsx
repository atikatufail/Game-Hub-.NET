import { useEffect, useState } from "react";
import { getGames, deleteGame } from "../Api/GamesApi";
import GameCard from "../Components/GameCard";

export default function Home() {
  const [games, setGames] = useState([]);

  const loadGames = async () => {
    setGames(await getGames());
  };

  const handleDelete = async (id) => {
    await deleteGame(id);
    loadGames();
  };

  useEffect(() => {
    loadGames();
  }, []);

  return (
    <div className="p-8 grid sm:grid-cols-2 lg:grid-cols-3 gap-6">
      {games.map((g) => (
        <GameCard key={g.id} game={g} onDelete={handleDelete} />
      ))}
    </div>
  );
}
