import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import ArtistList from './components/ArtistList';
import Login from './components/Login';
import Register from './components/Register';
import Navbar from './components/Navbar';
import AdminPage from './pages/AdminPage';
import PrivateRoute from './components/PrivateRoute';

function App() {
  return (
    <Router>
      <Navbar />
      <div style={{ padding: 20 }}>
        <Routes>
          <Route path="/" element={<ArtistList />} />
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route
            path="/admin"
            element={
              <PrivateRoute>
                <AdminPage />
              </PrivateRoute>
            }
          />
        </Routes>
      </div>
    </Router>
  );
}

export default App;
