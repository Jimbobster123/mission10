import { useEffect, useState } from "react";
import "./App.css";
import Heading from "./components/Heading";
import BowlerTable from "./components/BowlerTable";
import type { Bowler } from "./types/Bowler";

function App() {
  // State to hold the list of bowlers from the API
  const [bowlers, setBowlers] = useState<Bowler[]>([]);

  // State for loading and error handling
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  // Load bowler data when the component first appears
  useEffect(() => {
    const fetchBowlers = async () => {
      try {
        const response = await fetch("http://localhost:5000/api/Bowlers");

        if (!response.ok) {
          throw new Error("Failed to fetch bowler data.");
        }

        const data = await response.json();
        setBowlers(data);
      } catch (err) {
        setError("There was a problem loading the bowlers.");
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    fetchBowlers();
  }, []);

  return (
    <div className="app-container">
      <Heading />

      {loading && <p>Loading bowlers...</p>}
      {error && <p>{error}</p>}

      {!loading && !error && <BowlerTable bowlers={bowlers} />}
    </div>
  );
}

export default App;