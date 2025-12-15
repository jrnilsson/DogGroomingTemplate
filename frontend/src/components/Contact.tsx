// ============================================
// 1. IMPORTS
// ============================================
import { useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import { useMutation, useQuery } from '@apollo/client/react'
import {
  Input,
  Select,
  Button,
  Checkbox
} from 'antd'
import type { CheckboxChangeEvent } from 'antd/es/checkbox'
import dayjs from 'dayjs'

// Utilities
import { calculateTotalServiceDuration, formatDuration } from '../utils/serviceDurationUtils'
import { getAvailableDates, getTimeSlotsForDate, findConsecutiveAvailableSlots, getRequiredTimeSlots, hasEnoughConsecutiveSlots } from '../utils/timeSlotUtils'

// GraphQL
import {
  GET_SERVICES,
  GET_PRODUCTS,
  GET_BREEDS,
  GET_TIME_SLOTS_FROM_NOW,
  GET_COMPANY_DETAILS,
  ADD_APPOINTMENT,
  ADD_PERSON,
  ADD_CLIENT,
  ADD_OWNER,
  ADD_PET,
  type Service,
  type Breed,
  type Product,
  type Person,
  type Owner,
  type Client,
  type Pet,
  type TimeSlot,
  type Appointment,
  type CompanyDetails,
  type PersonInput,
  type OwnerInput,
  type ClientInput,
  type PetInput,
  type AppointmentInput

} from '../lib/graphql'

// Styles
import './Contact.css'

const { TextArea } = Input

// ============================================
// 2. TYPES & INTERFACES
// ============================================
interface FormData {
  firstName: string
  lastName: string
  petName: string
  breedId: number | null
  serviceIds: number[]
  productIds: number[]
  selectedStartTimeSlotId: number | null
  selectedDate: string | null
  message: string
  privacyConsent: boolean
}

// ============================================
// 3. COMPONENT
// ============================================
const Contact = () => {
  // ==========================================
  // STATE
  // ==========================================
  const [formData, setFormData] = useState<FormData>({
    firstName: '',
    lastName: '',
    petName: '',
    breedId: null,
    serviceIds: [],
    productIds: [],
    selectedStartTimeSlotId: null,
    selectedDate: null,
    message: '',
    privacyConsent: false
  })

  const [isSubmitting, setIsSubmitting] = useState(false)
  const [validationErrors, setValidationErrors] = useState<{ [key: string]: boolean }>({})

  // ==========================================
  // QUERIES (Data Fetching)
  // ==========================================
  const timeSlotQueryVariables = useMemo(() => ({
    currentDate: dayjs().format('YYYY-MM-DD'),
    currentTime: dayjs().format('HH:mm:ss')
  }), [])

  const { data: servicesData, loading: servicesLoading, error: servicesError } =
    useQuery<{ services: { nodes: Service[] } }>(GET_SERVICES)

  const { data: breedsData, loading: breedsLoading, error: breedsError } =
    useQuery<{ breeds: { nodes: Breed[] } }>(GET_BREEDS)

  const { data: productsData, loading: productsLoading, error: productsError } =
    useQuery<{ products: { nodes: Product[] } }>(GET_PRODUCTS)

  const { data: timeSlotsData, loading: timeSlotsLoading, error: timeSlotsError } =
    useQuery<{ timeSlots: { nodes: TimeSlot[] } }>(GET_TIME_SLOTS_FROM_NOW, {
      variables: timeSlotQueryVariables
    })

  const { data: companyDetailsData, loading: companyDetailsLoading, error: companyDetailsError } =
    useQuery<{ companyDetails: CompanyDetails }>(GET_COMPANY_DETAILS)

  // ==========================================
  // MUTATIONS (Data Changing)
  // ==========================================
  const [addPerson] = useMutation<{ addPerson: Person }, { input: PersonInput }>(ADD_PERSON)
  const [addOwner] = useMutation<{ addOwner: Owner }, { input: OwnerInput }>(ADD_OWNER)
  const [addClient] = useMutation<{ addClient: Client }, { input: ClientInput }>(ADD_CLIENT)
  const [addPet] = useMutation<{ addPet: Pet }, { input: PetInput }>(ADD_PET)
  const [addAppointment] = useMutation<{ addAppointment: Appointment }, { input: AppointmentInput }>(ADD_APPOINTMENT)

  // ==========================================
  // COMPUTED VALUES (Memoized)
  // ==========================================
  // Calculate total duration using utility function (memoized)
  const totalDurationMinutes = useMemo(() => {
    return calculateTotalServiceDuration(
      servicesData?.services?.nodes || [],
      formData.serviceIds
    )
  }, [servicesData?.services?.nodes, formData.serviceIds])

  // Get available dates using utility function (memoized)
  const availableDates = useMemo(() => {
    return getAvailableDates(timeSlotsData?.timeSlots?.nodes || [])
  }, [timeSlotsData?.timeSlots?.nodes])

  // Get available time slots for selected date using utility function (memoized)
  const availableTimeSlotsForDate = useMemo(() => {
    if (!formData.selectedDate) return []
    return getTimeSlotsForDate(
      timeSlotsData?.timeSlots?.nodes || [],
      formData.selectedDate
    )
  }, [timeSlotsData?.timeSlots?.nodes, formData.selectedDate])

  // ==========================================
  // HELPER FUNCTIONS
  // ==========================================
  // Clear validation error for a specific field
  const clearValidationError = (fieldName: string) => {
    if (validationErrors[fieldName]) {
      setValidationErrors(prev => {
        const newErrors = { ...prev }
        delete newErrors[fieldName]
        return newErrors
      })
    }
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()

    setIsSubmitting(true)

    // Validate required fields
    const errors: { [key: string]: boolean } = {}

    if (!formData.firstName.trim()) errors.firstName = true
    if (!formData.lastName.trim()) errors.lastName = true
    if (!formData.petName.trim()) errors.petName = true
    if (!formData.breedId) errors.breedId = true
    if (formData.serviceIds.length === 0) errors.serviceIds = true
    if (!formData.selectedDate) errors.selectedDate = true
    if (!formData.selectedStartTimeSlotId) errors.selectedStartTimeSlotId = true
    if (!formData.privacyConsent) errors.privacyConsent = true

    // Validate that selected time slot has enough consecutive available slots
    if (formData.selectedStartTimeSlotId && formData.selectedDate) {
      const hasEnoughSlots = hasEnoughConsecutiveSlots(
        timeSlotsData?.timeSlots?.nodes || [],
        formData.selectedDate,
        formData.selectedStartTimeSlotId,
        totalDurationMinutes
      )

      if (!hasEnoughSlots) {
        errors.selectedStartTimeSlotId = true
      }
    }

    if (Object.keys(errors).length > 0) {
      setValidationErrors(errors)  // Show red borders
      setIsSubmitting(false)       // Stop loading
      return                       // Exit function (don't submit)
    }

    try {
      // 1. Create person
      const personInput: PersonInput = {
        firstName: formData.firstName,
        lastName: formData.lastName
      }
      const personResult = await addPerson({ variables: { input: personInput } })
      if (!personResult.data?.addPerson) throw new Error('Failed to create person')

      // 2. Create owner
      const ownerInput: OwnerInput = { personId: personResult.data.addPerson.id }
      const ownerResult = await addOwner({ variables: { input: ownerInput } })
      if (!ownerResult.data?.addOwner) throw new Error('Failed to create owner')

      // 3. Create client
      const clientInput: ClientInput = { personId: personResult.data.addPerson.id }
      const clientResult = await addClient({ variables: { input: clientInput } })
      if (!clientResult.data?.addClient) throw new Error('Failed to create client')

      // 4. Create pet
      const petInput: PetInput = {
        name: formData.petName,
        ownerId: ownerResult.data.addOwner.id,
        breedId: formData.breedId || undefined
      }
      const petResult = await addPet({ variables: { input: petInput } })
      if (!petResult.data?.addPet) throw new Error('Failed to create pet')

      // 5. Get required time slots
      const requiredSlots = getRequiredTimeSlots(
        timeSlotsData?.timeSlots?.nodes || [],
        formData.selectedDate!,
        formData.selectedStartTimeSlotId,
        totalDurationMinutes
      )

      // 6. Create appointment
      const appointmentInput: AppointmentInput = {
        notes: formData.message,
        petId: petResult.data.addPet.id,
        clientId: clientResult.data.addClient.id,
        ownerId: ownerResult.data.addOwner.id,
        serviceIds: formData.serviceIds,
        productIds: formData.productIds,
        timeSlotIds: requiredSlots.map(slot => slot.id),
        isCancelled: false
      }
      const appointmentResult = await addAppointment({ variables: { input: appointmentInput } })
      if (!appointmentResult.data?.addAppointment) throw new Error('Failed to create appointment')

      alert('Tak! Din tidsbestilling er oprettet. Vi kontakter dig snart for at bekræfte.')

      // Reset form
      setFormData({
        firstName: '',
        lastName: '',
        petName: '',
        breedId: null,
        serviceIds: [],
        productIds: [],
        selectedStartTimeSlotId: null,
        selectedDate: null,
        message: '',
        privacyConsent: false
      })
      setValidationErrors({})

    } catch (error) {
      console.error('Error creating appointment:', error)
      alert('Der opstod en fejl. Prøv venligst igen eller kontakt os direkte.')
    } finally {
      setIsSubmitting(false)
    }
  }

  // ==========================================
  // RENDER
  // ==========================================
  return (
    <section id="contact" className="contact">
      <div className="container">
        <div className="section-header">
          <h2>Book Din Tid</h2>
          <p>Klar til at forkæle din hund? Kontakt os i dag!</p>
        </div>

        <div className="contact-content">
          <div className="contact-info">
            <h3>Besøg Vores Salon</h3>

            {companyDetailsError ? (
              <div className="error-message">
                Der opstod en fejl ved hentning af oplysninger. Prøv igen senere eller kontakt os direkte.
              </div>
            ) : companyDetailsLoading ? (
              <div className="loading-message">
                Indlæser kontaktoplysninger...
              </div>
            ) : (
              <>
                <div className="info-item">
                  <span className="icon">📍</span>
                  <div>
                    <h4>Adresse</h4>
                    <p>{companyDetailsData?.companyDetails.address.formatted}</p>
                  </div>
                </div>

                <div className="info-item">
                  <span className="icon">📞</span>
                  <div>
                    <h4>Telefon</h4>
                    <p><a href={`tel:${companyDetailsData?.companyDetails.phone}`}>{companyDetailsData?.companyDetails.phone}</a></p>
                  </div>
                </div>

                <div className="info-item">
                  <span className="icon">✉️</span>
                  <div>
                    <h4>E-mail</h4>
                    <p>Email: <a href={`mailto:${companyDetailsData?.companyDetails.email}`}>{companyDetailsData?.companyDetails.email}</a></p>
                  </div>
                </div>

                <div className="info-item">
                  <span className="icon">🕒</span>
                  <div>
                    <h4>Åbningstider</h4>
                    <p>
                      Man & Lør: 08:00 - 18:00<br />
                    </p>
                  </div>
                </div>
              </>
            )}
          </div>

          <form className="contact-form" onSubmitCapture={handleSubmit}>
            <div className="form-row">
              <div className={`antd-form-group ${validationErrors.firstName ? 'error' : ''}`}>
                <label>Fornavn</label>
                <Input
                  placeholder="Indtast dit fornavn"
                  value={formData.firstName}
                  onChange={(e) => {
                    setFormData(prev => ({ ...prev, firstName: e.target.value }))
                    clearValidationError('firstName')
                  }}
                  required
                />
              </div>
              <div className={`antd-form-group ${validationErrors.lastName ? 'error' : ''}`}>
                <label>Efternavn</label>
                <Input
                  placeholder="Indtast dit efternavn"
                  value={formData.lastName}
                  onChange={(e) => {
                    setFormData(prev => ({ ...prev, lastName: e.target.value }))
                    clearValidationError('lastName')
                  }}
                  required
                />
              </div>
            </div>

            <div className="form-row">
              <div className={`antd-form-group ${validationErrors.petName ? 'error' : ''}`}>
                <label>Hundens navn</label>
                <Input
                  placeholder="Indtast hundens navn"
                  value={formData.petName}
                  onChange={(e) => {
                    setFormData(prev => ({ ...prev, petName: e.target.value }))
                    clearValidationError('petName')
                  }}
                  required
                />
              </div>
              <div className={`antd-form-group ${validationErrors.breedId ? 'error' : ''}`}>
                <label>Hunderace</label>
                {breedsError ? (
                  <div className="error-message">
                    Der opstod en fejl ved hentning af racer. Prøv igen senere eller kontakt os direkte.
                  </div>
                ) : (
                  <Select
                    placeholder={breedsLoading ? "Indlæser racer..." : "Vælg en race"}
                    options={[
                      ...(breedsData?.breeds?.nodes
                        ?.filter((breed: Breed) => breed.animal?.name?.toLowerCase() === 'dog')
                        ?.map((breed: Breed) => ({
                          value: breed.id.toString(),
                          label: breed.name || ''
                        })) || [])
                    ]}
                    value={formData.breedId ? formData.breedId.toString() : null}
                    onChange={(value) => {
                      const breedId = value === 'custom' ? null : (value ? parseInt(value) : null)
                      setFormData(prev => ({ ...prev, breedId }))
                      clearValidationError('breedId')
                    }}
                    disabled={breedsLoading}
                    showSearch
                    allowClear
                  />
                )}
              </div>
              <div className="antd-form-group">
                <label>Ønskede ydelser</label>
                {servicesError ? (
                  <div className="error-message">
                    Der opstod en fejl ved hentning af services. Prøv igen senere eller kontakt os direkte.
                  </div>
                ) : (
                  <Select
                    mode="multiple"
                    placeholder={servicesLoading ? "Indlæser ydelser..." : "Søg og vælg ydelser..."}
                    options={servicesData?.services?.nodes?.map((service: Service) => ({
                      value: service.id.toString(),
                      label: `${service.name}${service.durationInMinutes ? ` (${service.durationInMinutes}min)` : ''}${service.price ? ` - ${service.price} DKK` : ''}`
                    })) || []}
                    value={formData.serviceIds.map(id => id.toString())}
                    onChange={(values: string[]) => {
                      const serviceIds = values.map(value => parseInt(value))
                      setFormData(prev => ({ ...prev, serviceIds }))
                      clearValidationError('serviceIds')
                    }}
                    disabled={servicesLoading}
                    showSearch
                    allowClear
                  />
                )}
                {totalDurationMinutes > 0 && (
                  <div className="service-duration-info">
                    <strong>Samlet varighed: {formatDuration(totalDurationMinutes)}</strong>
                  </div>
                )}
              </div>
              <div className="antd-form-group">
                <label>Ønskede produkter</label>
                {productsError ? (
                  <div className="error-message">
                    Der opstod en fejl ved hentning af produkter. Prøv igen senere eller kontakt os direkte.
                  </div>
                ) : (
                  <Select
                    mode="multiple"
                    placeholder={productsLoading ? "Indlæser produkter..." : "Søg og vælg produkter..."}
                    options={productsData?.products?.nodes?.map((product: Product) => ({
                      value: product.id.toString(),
                      label: `${product.name}${product.price ? ` - ${product.price} DKK` : ''}`
                    })) || []}
                    value={formData.productIds.map(id => id.toString())}
                    onChange={(values: string[]) => {
                      const productIds = values.map(value => parseInt(value))
                      setFormData(prev => ({ ...prev, productIds }))
                    }}
                    disabled={productsLoading}
                    showSearch
                    allowClear
                  />
                )}
              </div>
            </div>

            <div className="form-row">
              <div className="antd-form-group">
                <label>Vælg dato</label>
                {timeSlotsError ? (
                  <div className="error-message">
                    Der opstod en fejl ved hentning af datoer. Prøv igen senere eller kontakt os direkte.
                  </div>
                ) : (
                  <Select
                    placeholder={timeSlotsLoading ? "Indlæser tilgængelige datoer..." : "Vælg en dato"}
                    options={availableDates.map(date => ({
                      value: date,
                      label: dayjs(date).format('DD/MM/YYYY - dddd')
                    }))}
                    value={formData.selectedDate}
                    onChange={(value) => {
                      setFormData(prev => ({
                        ...prev,
                        selectedDate: value,
                        selectedStartTimeSlotId: null // Reset start time when date changes
                      }))
                      clearValidationError('selectedDate')
                    }}
                    disabled={timeSlotsLoading}
                    allowClear
                  />
                )}
              </div>
              {formData.selectedDate && (
                <div className="antd-form-group">
                  <label>Vælg starttidspunkt</label>
                  {timeSlotsError ? (
                    <div className="error-message">
                      Der opstod en fejl ved hentning af tidslots. Prøv igen senere eller kontakt os direkte.
                    </div>
                  ) : (
                    <Select
                      placeholder="Vælg ønsket starttidspunkt..."
                      options={availableTimeSlotsForDate.map(slot => {
                        const wouldHaveEnoughSlots = findConsecutiveAvailableSlots(timeSlotsData?.timeSlots?.nodes || [], formData.selectedDate, slot.id, totalDurationMinutes).length > 0
                        return {
                          value: slot.id.toString(),
                          label: `${slot.startTime}${!wouldHaveEnoughSlots && totalDurationMinutes > 0 ? ' (Ikke nok tid)' : ''}`,
                          disabled: !wouldHaveEnoughSlots && totalDurationMinutes > 0
                        }
                      })}
                      value={formData.selectedStartTimeSlotId?.toString()}
                      onChange={(value: string) => {
                        const selectedStartTimeSlotId = value ? parseInt(value) : null
                        setFormData(prev => ({ ...prev, selectedStartTimeSlotId }))
                        clearValidationError('selectedStartTimeSlotId')
                      }}
                      allowClear
                    />
                  )}
                </div>
              )}
            </div>
            <div className="antd-form-group">
              <label>Yderligere bemærkninger</label>
              <TextArea
                placeholder="Eventuelle særlige ønsker eller information om din hund..."
                value={formData.message}
                onChange={(e) => setFormData(prev => ({ ...prev, message: e.target.value }))}
                rows={4}
              />
            </div>

            <div className={`antd-form-group-checkbox ${validationErrors.privacyConsent ? 'error' : ''}`}>
              <Checkbox
                checked={formData.privacyConsent}
                onChange={(event: CheckboxChangeEvent) => {
                  const checked = event.target.checked;
                  setFormData(prev => ({ ...prev, privacyConsent: checked }));
                  clearValidationError('privacyConsent')
                }}
              >
                Jeg accepterer{' '}
                <Link to="/privatlivspolitik" target="_blank" rel="noopener noreferrer" className="privacy-link">
                  privatlivspolitikken
                </Link>
                {' '}og giver samtykke til behandling af mine personoplysninger
              </Checkbox>
            </div>

            <Button
              type="primary"
              htmlType="submit"
              size="large"
              disabled={!formData.privacyConsent || isSubmitting}
              loading={isSubmitting}
              className="antd-form-group"
            >
              {isSubmitting ? 'Opretter tidsbestilling...' : 'Book tid'}
            </Button>
          </form>
        </div>
      </div>
    </section>
  )
}

// ============================================
// 4. EXPORTS
// ============================================
export default Contact
