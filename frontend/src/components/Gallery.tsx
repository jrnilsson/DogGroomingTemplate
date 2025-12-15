import { useState, useEffect } from 'react'
import './Gallery.css'

// Import the images
import image1 from '../assets/images/charlesdeluvio.jpg'
import image2 from '../assets/images/chevanon.jpg'
import image3 from '../assets/images/johann.jpg'

interface GalleryImage {
  id: number
  src: string
  alt: string
}

const Gallery = () => {
  const [currentIndex, setCurrentIndex] = useState(0)
  const [isAutoPlay, setIsAutoPlay] = useState(true)

  const images: GalleryImage[] = [
    {
      id: 1,
      src: image1,
      alt: "Plejet hund efter behandling",
    },
    {
      id: 2,
      src: image2,
      alt: "Sød hund under behandling",
    },
    {
      id: 3,
      src: image3,
      alt: "Velplejet hund",
    }
  ]

  // Auto-play functionality
  useEffect(() => {
    if (!isAutoPlay) return

    const interval = setInterval(() => {
      setCurrentIndex((prevIndex) =>
        prevIndex === images.length - 1 ? 0 : prevIndex + 1
      )
    }, 5000) // Change image every 5 seconds

    return () => clearInterval(interval)
  }, [isAutoPlay, images.length])

  const goToSlide = (index: number) => {
    setCurrentIndex(index)
  }

  const goToPrevious = () => {
    setCurrentIndex(currentIndex === 0 ? images.length - 1 : currentIndex - 1)
  }

  const goToNext = () => {
    setCurrentIndex(currentIndex === images.length - 1 ? 0 : currentIndex + 1)
  }

  const handleMouseEnter = () => {
    setIsAutoPlay(false)
  }

  const handleMouseLeave = () => {
    setIsAutoPlay(true)
  }

  return (
    <section id="gallery" className="gallery section-bg">
      <div className="container">
        <div className="section-header">
          <h2>Vores Arbejde</h2>
          <p>Se eksempler på vores professionelle hundepleje</p>
        </div>

        <div
          className="carousel-container"
          onMouseEnter={handleMouseEnter}
          onMouseLeave={handleMouseLeave}
        >
          <div className="carousel">
            <button
              className="carousel-btn carousel-btn-prev"
              onClick={goToPrevious}
              aria-label="Forrige billede"
            >
              ‹
            </button>

            <div className="carousel-track">
              {images.map((image, index) => (
                <div
                  key={image.id}
                  className={`carousel-slide ${index === currentIndex ? 'active' : ''}`}
                >
                  <img
                    src={image.src}
                    alt={image.alt}
                    className="carousel-image"
                  />
                </div>
              ))}
            </div>

            <button
              className="carousel-btn carousel-btn-next"
              onClick={goToNext}
              aria-label="Næste billede"
            >
              ›
            </button>
          </div>

          <div className="carousel-indicators">
            {images.map((_, index) => (
              <button
                key={index}
                className={`indicator ${index === currentIndex ? 'active' : ''}`}
                onClick={() => goToSlide(index)}
                aria-label={`Gå til billede ${index + 1}`}
              />
            ))}
          </div>
        </div>

        <div className="gallery-cta">
          <p>Ønsker du at se din hund se sådan ud?</p>
          <a href="#contact" className="btn btn-primary">Book tid nu</a>
        </div>
      </div>
    </section>
  )
}

export default Gallery
