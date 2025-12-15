import { gql } from '@apollo/client'

// Mutations for creating appointments
export const ADD_APPOINTMENT = gql`
mutation AddAppointment($input: AppointmentInput!) {
  addAppointment(input: $input) {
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
    isCancelled
  }
}
`