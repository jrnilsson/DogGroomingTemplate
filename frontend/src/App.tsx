import { BrowserRouter as Router, Routes, Route } from 'react-router-dom'
import { ApolloProvider } from '@apollo/client/react'
import apolloClient from './lib/apollo-client'
import './App.css'
import Header from './components/Header'
import Hero from './components/Hero'
import Services from './components/Services'
import Gallery from './components/Gallery'
import FacebookSection from './components/FacebookSection'
import About from './components/About'
import Contact from './components/Contact'
import Footer from './components/Footer'
import PrivacyPolicy from './components/PrivacyPolicy'
import CookieBanner from './components/CookieBanner'
import AIChatWidget from './components/AIChatWidget'

function App() {
  return (
    <ApolloProvider client={apolloClient}>
      <Router>
        <div className="App">
          <Routes>
            <Route path="/" element={
              <>
                <Header />
                <Hero />
                <Services />
                <Gallery />
                <FacebookSection />
                <About />
                <Contact />
                <Footer />
              </>
            } />
            <Route path="/privatlivspolitik" element={<PrivacyPolicy />} />
          </Routes>
          <CookieBanner />
        </div>
        {/* AI Chat Widget - positioned outside routes so it appears on all pages */}
        <AIChatWidget />
      </Router>
    </ApolloProvider>
  )
}

export default App
