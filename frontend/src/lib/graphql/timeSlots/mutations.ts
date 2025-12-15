import { gql } from '@apollo/client'

// Mutations for timeslot operations
export const ADD_TIME_SLOT = gql`
  mutation AddTimeSlot($input: TimeSlotInput!) {
    addTimeSlot(input: $input) {
      id
      date
      startTime
      endTime
      isEnabled
    }
  }
`