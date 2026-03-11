import { useNavigate } from "react-router-dom";
import { createGame } from "../Api/GamesApi";
import GameForm from "../Components/GameForm";

export default function CreateGame() {
  const navigate = useNavigate();

  const handleCreate = async (game) => {
    await createGame(game);
    navigate("/");
  };

  return (
    <div className="p-8">
      <h2 className="text-2xl font-bold mb-6">Add New Game</h2>
      <GameForm onSubmit={handleCreate} />
    </div>
  );
}
