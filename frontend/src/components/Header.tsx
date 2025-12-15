import { useState } from 'react'
import './Header.css'

const Header = () => {
  const [isMenuOpen, setIsMenuOpen] = useState(false)

  const toggleMenu = () => {
    setIsMenuOpen(!isMenuOpen)
  }

  return (
    <header className="header">
      <div className="container">
        <div className="nav-brand">
          <h1>Hundesalon</h1>
        </div>

        <nav className={`nav ${isMenuOpen ? 'nav-open' : ''}`}>
          <ul className="nav-links">
            <li><a href="#home">Hjem</a></li>
            <li><a href="#services">Ydelser</a></li>
            <li><a href="#gallery">Galleri</a></li>
            <li><a href="#facebook">Facebook</a></li>
            <li><a href="#about">Om os</a></li>
            <li><a href="#contact">Kontakt</a></li>
            <li><a href="#contact" className="btn-primary">Book nu</a></li>
          </ul>
        </nav>

        <button
          className="menu-toggle"
          onClick={toggleMenu}
          aria-label="Toggle menu"
        >
          <span></span>
          <span></span>
          <span></span>
        </button>
      </div>
    </header>
  )
}

export default Header
