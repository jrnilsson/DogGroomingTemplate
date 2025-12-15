import './Services.css'
import { useQuery } from '@apollo/client/react'
import { GET_SERVICES, type Service } from '../lib/graphql'

const Services = () => {
  const { data, loading, error } = useQuery<{ services: { nodes: Service[] } }>(GET_SERVICES)

  // Get services from GraphQL query
  const services = data?.services?.nodes || []

  if (loading) {
    return (
      <section id="services" className="services section-bg">
        <div className="container">
          <div className="section-header">
            <h2>Vores Ydelser</h2>
            <p>Indlæser ydelser...</p>
          </div>
        </div>
      </section>
    )
  }

  if (error) {
    return (
      <section id="services" className="services section-bg">
        <div className="container">
          <div className="section-header">
            <h2>Vores Ydelser</h2>
            <p>Der opstod en fejl ved hentning af ydelser. Prøv igen senere.</p>
          </div>
        </div>
      </section>
    )
  }

  return (
    <section id="services" className="services section-bg">
      <div className="container">
        <div className="section-header">
          <h2>Vores Ydelser</h2>
          <p>Professionelle plejeydelser tilpasset din hunds behov</p>
        </div>

        <div className="services-grid">
          {services.map((service) => (
            <div key={service.id} className="service-card">
              <h3>{service.name}</h3>
              <div className="service-details">
                <span className="duration">{service.durationInMinutes || 0} min</span>
                <span className="price">{service.price || 0} kr</span>
              </div>
              <button className="btn-outline">Læs mere</button>
            </div>
          ))}
        </div>

        <div className="services-cta">
          <h3>Har du brug for en skræddersyet servicepakke?</h3>
          <p>Kontakt os for at diskutere din hunds specifikke behov</p>
          <a href="#contact" className="btn">Få skræddersyet tilbud</a>
        </div>
      </div>
    </section>
  )
}

export default Services
