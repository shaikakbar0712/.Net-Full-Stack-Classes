export interface Appointment {
  id: string;
  patientName: string;
  email: string;
  phone: string;
  age: number;
  gender: string;
  department: string;
  doctorName: string;
  appointmentDate: string;
  appointmentTime: string;
  reason: string;
  status: 'Confirmed' | 'Cancelled';
}

export const DOCTORS: Record<string, string[]> = {
  'General Medicine': ['Dr. Ravi Kumar', 'Dr. Priya Sharma'],
  Cardiology: ['Dr. Arjun Reddy', 'Dr. Meera Rao'],
  Dermatology: ['Dr. Sneha', 'Dr. Kiran'],
  Orthopedics: ['Dr. Vikram', 'Dr. Anil Kumar'],
  Neurology: ['Dr. Suresh', 'Dr. Divya'],
};

export const DEPARTMENTS = Object.keys(DOCTORS);
