import { Link } from 'react-router-dom'
import './Footer.css'
import { useQuery } from '@apollo/client/react'
// GraphQL
import {
  GET_COMPANY_DETAILS,
  type CompanyDetails
} from '../lib/graphql'

const Footer = () => {
  const { data, loading, error } = useQuery<{ companyDetails: CompanyDetails }>(GET_COMPANY_DETAILS)

  return (
    <footer className="footer">
      <div className="container">
        <div className="footer-content">
          <div className="footer-section">
            <h3>🐕 Hundesalon</h3>
            <p>
              Professionelle hundeplejeydelser med kærlighed og omhu.
              Din hunds komfort og glæde er vores prioritet.
            </p>
            <div className="social-links">
              <a href="#" aria-label="Facebook">📘</a>
              <a href="#" aria-label="Instagram">📸</a>
              <a href="#" aria-label="Twitter">🐦</a>
            </div>
          </div>

          <div className="footer-section">
            <h4>Ydelser</h4>
            <ul>
              <li><a href="#services">Komplet Pleje</a></li>
              <li><a href="#services">Bad & Børstning</a></li>
              <li><a href="#services">Negleklipning</a></li>
              <li><a href="#services">Tandrensning</a></li>
              <li><a href="#services">Loppebehandling</a></li>
            </ul>
          </div>

          <div className="footer-section">
            <h4>Hurtige Links</h4>
            <ul>
              <li><a href="#home">Hjem</a></li>
              <li><a href="#services">Ydelser</a></li>
              <li><a href="#gallery">Galleri</a></li>
              <li><a href="#about">Om os</a></li>
              <li><a href="#contact">Kontakt</a></li>
              <li><a href="#contact">Book nu</a></li>
            </ul>
          </div>
          {error ?
            (
              <div className="error-message">
                Der opstod en fejl ved hentning af oplysninger. Prøv igen senere eller kontakt os direkte.
              </div>
            ) : loading ? (
              <div className="loading-message">
                Indlæser kontaktoplysninger...
              </div>
            ) :
              (
                <div className="footer-section">
                  <h4>Kontaktinfo</h4>
                  <div className="contact-item">
                    <p>{data?.companyDetails.address.formatted}</p>
                  </div>
                  <div className="contact-item">
                    <p>{data?.companyDetails.phone}</p>
                  </div>
                  <div className="contact-item">
                    <p>{data?.companyDetails.email}</p>
                  </div>
                </div>)}
        </div>

        <div className="footer-bottom">
          <p>&copy; 2025 Hundesalon. Alle rettigheder forbeholdes.</p>
          <div className="footer-links">
            <Link to="/privatlivspolitik">Privatlivspolitik</Link>
            <a href="#">Servicevilkår</a>
          </div>
        </div>
      </div>
    </footer>
  )
}

export default Footer
