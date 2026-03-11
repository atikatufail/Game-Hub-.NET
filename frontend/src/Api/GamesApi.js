const API_URL = "http://localhost:5140/games"; // Change if backend port differs

export const getGames = async () => {
  const res = await fetch(API_URL);
  return res.json();
};

export const getGame = async (id) => {
  const res = await fetch(`${API_URL}/${id}`);
  return res.json();
};

export const createGame = async (game) => {
  await fetch(API_URL, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(game),
  });
};

export const updateGame = async (id, game) => {
  await fetch(`${API_URL}/${id}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(game),
  });
};

export const deleteGame = async (id) => {
  await fetch(`${API_URL}/${id}`, { method: "DELETE" });
};
