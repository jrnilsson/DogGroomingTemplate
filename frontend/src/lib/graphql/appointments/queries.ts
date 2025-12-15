import { gql } from '@apollo/client'

// Queries for appointments
export const GET_APPOINTMENT_BY_ID = gql`
query GetAppointmentById($id: Int!) {
  appointmentById(id: $id) {
    created
    id
    notes
    client {
      id
      person {
        dateOfBirth
        firstName
        id
        lastName
      }
    }
    owner {
      id
      person {
        dateOfBirth
        firstName
        id
        lastName
      }
    }
    pet {
      id
      name
      breed {
        id
        name
        animal {
          id
          name
        }
      }
    }
    products {
      description
      id
      name
      price
      category {
        id
        name
      }
    }
    services {
      durationInMinutes
      id
      name
      price
      category {
        id
        name
      }
    }
    timeSlots {
      date
      endTime
      id
      isEnabled
      startTime
    }
  }
}
`