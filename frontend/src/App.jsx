import { BrowserRouter, Routes, Route } from "react-router-dom";
import Navbar from "./Components/Navbar";
import Home from "./Pages/Home";
import CreateGame from "./Pages/CreateGame";
import EditGame from "./Pages/EditGame";

export default function App() {
  return (
    <BrowserRouter>
      <Navbar />
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/create" element={<CreateGame />} />
        <Route path="/edit/:id" element={<EditGame />} />
      </Routes>
    </BrowserRouter>
  );
}
