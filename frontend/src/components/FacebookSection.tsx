import { useEffect } from 'react'
import './FacebookSection.css'

// Extend Window interface for Facebook SDK
declare global {
  interface Window {
    FB: {
      XFBML: {
        parse: () => void
      }
    } | undefined
  }
}

const FacebookSection = () => {
  const FACEBOOK_APP_ID = '1326538595672487' // Your Facebook App ID

  useEffect(() => {
    // Load Facebook SDK
    const loadFacebookSDK = () => {
      // Check if SDK is already loaded
      if (window.FB) {
        return
      }

      // Create script element with App ID
      const script = document.createElement('script')
      script.src = `https://connect.facebook.net/da_DK/sdk.js#xfbml=1&version=v18.0&appId=${FACEBOOK_APP_ID}`
      script.async = true
      script.defer = true
      script.crossOrigin = 'anonymous'

      // Add to head
      document.head.appendChild(script)

      // Initialize when loaded
      script.onload = () => {
        if (window.FB) {
          window.FB.XFBML.parse()
          console.log('Facebook SDK loaded successfully')
        }
      }

      // Error handling
      script.onerror = () => {
        console.error('Failed to load Facebook SDK')
      }
    }

    loadFacebookSDK()
  }, [])

  return (
    <section id="facebook" className="facebook-section section-bg">
      <div className="container">
        <div className="section-header">
          <h2>Følg os på Facebook</h2>
          <p>Se de seneste opdateringer og billeder fra vores salon</p>
        </div>

        <div className="facebook-content two-column-grid">
          <div className="facebook-plugin-container">
            {/* Facebook Page Plugin */}
            <div
              className="fb-page"
              data-href="https://www.facebook.com/profile.php?id=61576008075351"
              data-tabs="timeline,events"
              data-width="500"
              data-height="600"
              data-small-header="false"
              data-adapt-container-width="true"
              data-hide-cover="false"
              data-show-facepile="true"
            >
              {/* Fallback content while loading */}
              <blockquote
                cite="https://www.facebook.com/profile.php?id=61576008075351"
                className="fb-xfbml-parse-ignore"
              >
                <div className="facebook-fallback">
                  <h3>🐕 Hundesalon</h3>
                  <p>
                    Facebook indhold indlæses...<br />
                    <small style={{ color: '#6b7280', fontSize: '0.85rem' }}>
                      (Facebook plugin virker bedst på HTTPS domæner i produktion)
                    </small>
                  </p>
                  <a
                    href="https://www.facebook.com/profile.php?id=61576008075351"
                    target="_blank"
                    rel="noopener noreferrer"
                    className="btn btn-primary"
                  >
                    Besøg vores Facebook side
                  </a>
                </div>
              </blockquote>
            </div>
          </div>

          <div className="facebook-info">
            <h3>Bliv en del af vores fællesskab</h3>
            <div className="social-benefits">
              <div className="benefit">
                <span className="benefit-icon">📸</span>
                <div className="benefit-content">
                  <h4>Se vores arbejde</h4>
                  <p>Få inspiration fra billeder af vores seneste plejebehandlinger</p>
                </div>
              </div>
              <div className="benefit">
                <span className="benefit-icon">💡</span>
                <div className="benefit-content">
                  <h4>Tips & Råd</h4>
                  <p>Modtag nyttige tips til hundepleje og sundhed</p>
                </div>
              </div>
              <div className="benefit">
                <span className="benefit-icon">🎉</span>
                <div className="benefit-content">
                  <h4>Specialtilbud</h4>
                  <p>Vær den første til at høre om tilbud og arrangementer</p>
                </div>
              </div>
              <div className="benefit">
                <span className="benefit-icon">👥</span>
                <div className="benefit-content">
                  <h4>Fællesskab</h4>
                  <p>Connect med andre hundeejere i området</p>
                </div>
              </div>
            </div>

            <div className="social-actions">
              <a
                href="https://www.facebook.com/profile.php?id=61576008075351"
                target="_blank"
                rel="noopener noreferrer"
                className="btn btn-primary"
              >
                👍 Like vores side
              </a>
              <a
                href="#contact"
                className="btn btn-secondary"
              >
                📞 Kontakt os direkte
              </a>
            </div>
          </div>
        </div>

        {/* Privacy Notice */}
        <div className="privacy-notice">
          <p>
            <small>
              Ved at interagere med Facebook indholdet accepterer du Facebooks{' '}
              <a href="https://www.facebook.com/privacy/explanation" target="_blank" rel="noopener noreferrer">
                privatlivspolitik
              </a>.
            </small>
          </p>
        </div>
      </div>
    </section>
  )
}

export default FacebookSection
