const API_URL = "http://localhost:5140/genres";

export const getGenres = async () => {
  const res = await fetch(API_URL);
  return res.json();
};
