import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { getGame, updateGame } from "../Api/GamesApi";
import GameForm from "../Components/GameForm";

export default function EditGame() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [game, setGame] = useState(null);

  useEffect(() => {
    getGame(id).then(setGame);
  }, [id]);

  const handleUpdate = async (updatedGame) => {
    await updateGame(id, updatedGame);
    navigate("/");
  };

  if (!game) return <p className="p-8">Loading...</p>;

  return (
    <div className="p-8">
      <h2 className="text-2xl font-bold mb-6">Edit Game</h2>
      <GameForm initialData={game} onSubmit={handleUpdate} />
    </div>
  );
}
