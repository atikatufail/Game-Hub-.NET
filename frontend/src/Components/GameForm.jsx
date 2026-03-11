import { useEffect, useState } from "react";
import { getGenres } from "../Api/GenresApi";

export default function GameForm({ initialData = {}, onSubmit }) {
  const [genres, setGenres] = useState([]);
  const [formData, setFormData] = useState({
    name: initialData.name || "",
    genreId: initialData.genreId || "",
    price: initialData.price || "",
    releaseDate: initialData.releaseDate || "",
  });

  useEffect(() => {
    getGenres().then(setGenres);
  }, []);

  const handleChange = (e) => {
    setFormData((prev) => ({ ...prev, [e.target.name]: e.target.value }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    onSubmit({
      name: formData.name,
      genreId: Number(formData.genreId),
      price: Number(formData.price),
      releaseDate: formData.releaseDate,
    });
  };

  return (
    <form
      onSubmit={handleSubmit}
      className="max-w-lg mx-auto bg-white p-6 rounded-xl shadow-lg"
    >
      <div className="mb-4">
        <label className="block mb-1 font-semibold">Game Name</label>
        <input
          name="name"
          value={formData.name}
          onChange={handleChange}
          className="w-full border px-3 py-2 rounded-lg"
          required
        />
      </div>
      <div className="mb-4">
        <label className="block mb-1 font-semibold">Genre</label>
        <select
          name="genreId"
          value={formData.genreId}
          onChange={handleChange}
          className="w-full border px-3 py-2 rounded-lg"
          required
        >
          <option value="">Select Genre</option>
          {genres.map((g) => (
            <option key={g.id} value={g.id}>
              {g.name}
            </option>
          ))}
        </select>
      </div>
      <div className="mb-4">
        <label className="block mb-1 font-semibold">Price</label>
        <input
          type="number"
          step= "0.01"
          name="price"
          value={formData.price}
          onChange={handleChange}
          className="w-full border px-3 py-2 rounded-lg"
          min="1"
          max="100"
          required
        />
      </div>
      <div className="mb-6">
        <label className="block mb-1 font-semibold">Release Date</label>
        <input
          type="date"
          name="releaseDate"
          value={formData.releaseDate}
          onChange={handleChange}
          className="w-full border px-3 py-2 rounded-lg"
          required
        />
      </div>
      <button
        type="submit"
        className="bg-gradient-to-r from-indigo-500 to-purple-500 text-white px-6 py-2 rounded-lg hover:scale-105 transition"
      >
        Save Game
      </button>
    </form>
  );
}
