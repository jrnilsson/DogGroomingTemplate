import './About.css'
import salonImage from '../assets/images/grooming-salon-ai.png'

const About = () => {
  return (
    <section id="about" className="about section-bg">
      <div className="container">
        <div className="about-content two-column-grid">
          <div className="about-text">
            <h2>Om Hundesalon</h2>
            <p>
              Med over 10 års erfaring inden for professionel hundepleje har vi bygget
              vores ry på at yde enestående pleje til dine elskede kæledyr. Vores
              certificerede hundefriser brænder for dyrevelfærd og er dedikeret til
              at gøre hver plejebehandling stressfri og behagelig.
            </p>

            <div className="about-features">
              <div className="feature-card">
                <h4>🏅 Certificerede Fagfolk</h4>
                <p>Vores team har professionelle plejecertifikater og fortsætter uddannelsen</p>
              </div>
              <div className="feature-card">
                <h4>🏥 Rent & Sikkert Miljø</h4>
                <p>Steriliseret udstyr og faciliteter efter branchens bedste praksis</p>
              </div>
              <div className="feature-card">
                <h4>🐕 Alle Racer Velkommen</h4>
                <p>Erfaring med alle hunderacer, størrelser og temperamenter</p>
              </div>
              <div className="feature-card">
                <h4>📞 Personlig Pleje</h4>
                <p>Individuel opmærksomhed og plejeplaner for hvert kæledyrs unikke behov</p>
              </div>
            </div>
          </div>

          <div className="about-image">
            <img
              src={salonImage}
              alt="Professionel hundeplejesalon"
              className="salon-image"
            />
          </div>
        </div>

        <div className="stats">
          <div className="stat">
            <h3>5000+</h3>
            <p>Glade Hunde Plejet</p>
          </div>
          <div className="stat">
            <h3>10+</h3>
            <p>Års Erfaring</p>
          </div>
          <div className="stat">
            <h3>98%</h3>
            <p>Kundetilfredshed</p>
          </div>
          <div className="stat">
            <h3>7</h3>
            <p>Dage om Ugen</p>
          </div>
        </div>
      </div>
    </section>
  )
}

export default About
