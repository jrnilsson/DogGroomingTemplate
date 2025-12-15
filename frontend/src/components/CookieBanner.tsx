import { useState, useEffect } from 'react'
import './CookieBanner.css'

const CookieBanner = () => {
  const [showBanner, setShowBanner] = useState(false)

  useEffect(() => {
    const cookieConsent = localStorage.getItem('cookieConsent')
    if (!cookieConsent) {
      setShowBanner(true)
    }
  }, [])

  const acceptCookies = () => {
    localStorage.setItem('cookieConsent', 'accepted')
    setShowBanner(false)
  }

  const declineCookies = () => {
    localStorage.setItem('cookieConsent', 'declined')
    setShowBanner(false)
  }

  if (!showBanner) return null

  return (
    <div className="cookie-banner">
      <div className="cookie-content">
        <div className="cookie-text">
          <h4>🍪 Vi bruger cookies</h4>
          <p>
            Vi bruger cookies og lignende teknologier til at forbedre din oplevelse, 
            analysere trafik og personliggøre indhold. Du kan læse mere i vores{' '}
            <a href="/privatlivspolitik" target="_blank" rel="noopener noreferrer">
              privatlivspolitik
            </a>.
          </p>
        </div>
        <div className="cookie-buttons">
          <button onClick={declineCookies} className="btn btn-outline">
            Afvis
          </button>
          <button onClick={acceptCookies} className="btn btn-primary">
            Accepter
          </button>
        </div>
      </div>
    </div>
  )
}

export default CookieBanner