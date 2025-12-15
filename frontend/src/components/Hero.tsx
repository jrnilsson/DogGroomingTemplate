import './Hero.css'
import johannImage from '../assets/images/johann.jpg'

const Hero = () => {
  return (
    <section id="home" className="hero">
      <div className="hero-content">
        <div className="hero-text">
          <h1>Professionel Hundepleje</h1>
          <p>
            Giv din hund den forkælelse, de fortjener. Vores erfarne hundefrisør
            yder skånsom, professionel pleje i et rent og komfortabelt miljø.
          </p>
          <div className="hero-buttons">
            <a href="#contact" className="btn btn-primary">Book tid</a>
            <a href="#services" className="btn btn-secondary">Se ydelser</a>
          </div>
        </div>
        <div className="hero-image">
          <img src={johannImage} alt="Professionelt plejet hund" />
        </div>
      </div>

      <div className="hero-features">
        <div className="feature">
          <span className="feature-icon">✂️</span>
          <h3>Professionel Pleje</h3>
          <p>Ekspert hundeplejeydelser</p>
        </div>
        <div className="feature">
          <span className="feature-icon">🏆</span>
          <h3>Prisbelønnet</h3>
          <p>Anerkendt kvalitet</p>
        </div>
        <div className="feature">
          <span className="feature-icon">❤️</span>
          <h3>Omsorgsfuld Pleje</h3>
          <p>Kærlig opmærksomhed til hvert kæledyr</p>
        </div>
      </div>
    </section>
  )
}

export default Hero
