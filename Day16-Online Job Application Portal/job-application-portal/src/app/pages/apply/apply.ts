import { Component, OnInit, inject } from '@angular/core';

import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';

import { ApplicationService } from '../../services/application';

import { NewJobApplication } from '../../models/application.model';

import { nameValidator } from '../../validators/name.validator';
import { emailDomainValidator } from '../../validators/email-domain.validator';
import { passwordStrengthValidator } from '../../validators/password-strength.validator';
import { passwordMatchValidator } from '../../validators/password-match.validator';
import { minimumAgeValidator } from '../../validators/age.validator';
import { usernameValidator } from '../../validators/username.validator';

// Prevent duplicate skill names
function noDuplicateSkillsValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!(control instanceof FormArray)) {
      return null;
    }

    const skillNames = control.controls
      .map((item) =>
        String(item.get('skillName')?.value || '')
          .trim()
          .toLowerCase(),
      )
      .filter((name) => name.length > 0);

    const uniqueNames = new Set(skillNames);

    return skillNames.length === uniqueNames.size ? null : { duplicateSkills: true };
  };
}

@Component({
  selector: 'app-apply',
  imports: [ReactiveFormsModule],
  templateUrl: './apply.html',
  styleUrl: './apply.css',
})
export class Apply implements OnInit {
  private fb = inject(FormBuilder);
  private applicationService = inject(ApplicationService);

  submitted = false;
  successMessage = '';

  qualifications = ['B.Tech', 'B.E', 'B.Sc', 'BCA', 'MCA', 'M.Tech', 'MBA'];

  jobRoles = [
    'Frontend Developer',
    'Backend Developer',
    'Full Stack Developer',
    'Software Tester',
    'Data Analyst',
    'UI/UX Designer',
  ];

  experienceTypes = ['Fresher', 'Experienced'];

  proficiencyLevels = ['Beginner', 'Intermediate', 'Advanced'];

  noticePeriods = ['Immediate', '15 Days', '30 Days', '60 Days', '90 Days'];

  currentYear = new Date().getFullYear();

  // Main Reactive Form
  applicationForm: FormGroup = this.fb.group({
    personalInformation: this.fb.group({
      fullName: [
        '',
        [Validators.required, Validators.minLength(3), Validators.maxLength(60), nameValidator()],
      ],

      email: [
        '',
        [
          Validators.required,
          Validators.email,
          emailDomainValidator(['gmail.com', 'outlook.com', 'yahoo.com']),
        ],
      ],

      phone: ['', [Validators.required, Validators.pattern(/^\d{10}$/)]],

      dateOfBirth: ['', [Validators.required, minimumAgeValidator(18)]],

      gender: ['', Validators.required],

      address: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(250)]],

      city: ['', Validators.required],

      pinCode: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
    }),

    educationalInformation: this.fb.group({
      qualification: ['', Validators.required],

      specialization: ['', [Validators.required, Validators.maxLength(100)]],

      college: ['', [Validators.required, Validators.maxLength(150)]],

      graduationYear: [
        '',
        [Validators.required, Validators.min(1950), Validators.max(this.currentYear)],
      ],

      percentage: ['', [Validators.required, Validators.min(0), Validators.max(100)]],
    }),

    professionalInformation: this.fb.group({
      jobRole: ['', Validators.required],

      experienceType: ['Fresher', Validators.required],

      yearsOfExperience: [null],

      previousCompany: [''],

      expectedSalary: ['', [Validators.required, Validators.min(15000)]],

      preferredLocation: ['', Validators.required],

      noticePeriod: [''],
    }),

    accountInformation: this.fb.group(
      {
        username: ['', [Validators.required, Validators.minLength(5), usernameValidator()]],

        password: ['', [Validators.required, Validators.minLength(6), passwordStrengthValidator()]],

        confirmPassword: ['', Validators.required],

        termsAccepted: [false, Validators.requiredTrue],
      },
      {
        validators: passwordMatchValidator(),
      },
    ),

    skills: this.fb.array([this.createSkill()], {
      validators: noDuplicateSkillsValidator(),
    }),

    projects: this.fb.array([]),
  });

  ngOnInit(): void {
    this.updateExperienceValidators();

    this.professionalInformation.get('experienceType')?.valueChanges.subscribe(() => {
      this.updateExperienceValidators();
    });
  }

  // Nested FormGroup getters
  get personalInformation(): FormGroup {
    return this.applicationForm.get('personalInformation') as FormGroup;
  }

  get educationalInformation(): FormGroup {
    return this.applicationForm.get('educationalInformation') as FormGroup;
  }

  get professionalInformation(): FormGroup {
    return this.applicationForm.get('professionalInformation') as FormGroup;
  }

  get accountInformation(): FormGroup {
    return this.applicationForm.get('accountInformation') as FormGroup;
  }

  // FormArray getters
  get skills(): FormArray {
    return this.applicationForm.get('skills') as FormArray;
  }

  get projects(): FormArray {
    return this.applicationForm.get('projects') as FormArray;
  }

  // Create skill FormGroup
  createSkill(): FormGroup {
    return this.fb.group({
      skillName: new FormControl('', Validators.required),

      proficiencyLevel: new FormControl('', Validators.required),
    });
  }

  // Create project FormGroup
  createProject(): FormGroup {
    return this.fb.group({
      projectTitle: ['', Validators.required],

      technologiesUsed: ['', Validators.required],

      projectDescription: ['', [Validators.required, Validators.minLength(20)]],

      githubUrl: [
        '',
        Validators.pattern(/^https?:\/\/(www\.)?github\.com\/[A-Za-z0-9_.-]+\/[A-Za-z0-9_.-]+\/?$/),
      ],
    });
  }

  // Add skill
  addSkill(): void {
    if (this.skills.length < 10) {
      this.skills.push(this.createSkill());
    }
  }

  // Remove skill
  removeSkill(index: number): void {
    if (this.skills.length > 1) {
      this.skills.removeAt(index);
    }
  }

  // Add project
  addProject(): void {
    this.projects.push(this.createProject());
  }

  // Remove project
  removeProject(index: number): void {
    this.projects.removeAt(index);
  }

  // Dynamic experience validators
  updateExperienceValidators(): void {
    const experienceType = this.professionalInformation.get('experienceType')?.value;

    const years = this.professionalInformation.get('yearsOfExperience');

    const company = this.professionalInformation.get('previousCompany');

    const notice = this.professionalInformation.get('noticePeriod');

    if (experienceType === 'Experienced') {
      years?.setValidators([Validators.required, Validators.min(0.01)]);

      company?.setValidators([Validators.required]);

      notice?.setValidators([Validators.required]);
    } else {
      years?.clearValidators();
      company?.clearValidators();
      notice?.clearValidators();

      years?.reset(null, { emitEvent: false });
      company?.reset('', { emitEvent: false });
      notice?.reset('', { emitEvent: false });
    }

    years?.updateValueAndValidity({ emitEvent: false });
    company?.updateValueAndValidity({ emitEvent: false });
    notice?.updateValueAndValidity({ emitEvent: false });
  }

  // Check whether validation message should appear
  shouldShowError(control: AbstractControl | null): boolean {
    return !!control && control.invalid && (control.touched || control.dirty || this.submitted);
  }

  // Check whether valid styling should appear
  shouldShowSuccess(control: AbstractControl | null): boolean {
    return !!control && control.valid && (control.touched || control.dirty);
  }

  // Get a control from a FormGroup
  getControl(group: FormGroup, controlName: string): AbstractControl | null {
    return group.get(controlName);
  }

  // Set complete sample form values
  loadSampleData(): void {
    this.skills.clear();
    this.skills.push(this.createSkill());

    this.projects.clear();
    this.projects.push(this.createProject());

    this.applicationForm.setValue({
      personalInformation: {
        fullName: 'Shaik Akbar',
        email: 'akbar@gmail.com',
        phone: '9876543210',
        dateOfBirth: '2002-05-15',
        gender: 'Male',
        address: 'Gudlavalleru Engineering College Road',
        city: 'Gudlavalleru',
        pinCode: '521356',
      },

      educationalInformation: {
        qualification: 'B.Tech',
        specialization: 'Information Technology',
        college: 'Seshadri Rao Gudlavalleru Engineering College',
        graduationYear: this.currentYear,
        percentage: 86,
      },

      professionalInformation: {
        jobRole: 'Frontend Developer',
        experienceType: 'Fresher',
        yearsOfExperience: null,
        previousCompany: '',
        expectedSalary: 25000,
        preferredLocation: 'Hyderabad',
        noticePeriod: '',
      },

      accountInformation: {
        username: 'akbar_01',
        password: 'Job@123',
        confirmPassword: 'Job@123',
        termsAccepted: true,
      },

      skills: [
        {
          skillName: 'Java',
          proficiencyLevel: 'Intermediate',
        },
      ],

      projects: [
        {
          projectTitle: 'Job Application Portal',
          technologiesUsed: 'Angular, TypeScript, Bootstrap',
          projectDescription:
            'Developed a responsive job application portal using Angular Reactive Forms.',
          githubUrl: 'https://github.com/example/job-portal',
        },
      ],
    });

    this.updateExperienceValidators();
  }

  // Demonstrate patchValue for selected fields
  // Demonstrate patchValue for selected fields
demoPatchValue(): void {
  this.applicationForm.patchValue({
    personalInformation: {
      fullName: 'Akbar Shaik',
      email: 'akbar@gmail.com',
    },

    educationalInformation: {
      qualification: 'B.Tech',
    },

    professionalInformation: {
      jobRole: 'Full Stack Developer',
    },
  });
}

  // Reset form
  resetForm(): void {
    this.applicationForm.reset();

    this.skills.clear();
    this.skills.push(this.createSkill());

    this.projects.clear();

    this.applicationForm.patchValue({
      professionalInformation: {
        experienceType: 'Fresher',
      },
      accountInformation: {
        termsAccepted: false,
      },
    });

    this.updateExperienceValidators();

    this.submitted = false;
    this.successMessage = '';
  }

  // Submit application
  submitApplication(): void {
    this.submitted = true;

    this.applicationForm.markAllAsTouched();

    if (this.applicationForm.invalid) {
      return;
    }

    // Get the complete form values
    const formValue = this.applicationForm.getRawValue();

    // Password and confirmPassword are not stored
    const newApplication: NewJobApplication = {
      personalInformation: formValue.personalInformation,

      educationalInformation: formValue.educationalInformation,

      professionalInformation: formValue.professionalInformation,

      accountInformation: {
        username: formValue.accountInformation.username,
        termsAccepted: formValue.accountInformation.termsAccepted,
      },

      skills: formValue.skills,

      projects: formValue.projects,
    };

    // Save application
    this.applicationService.addApplication(newApplication);

    // Show success message on the same page
    this.successMessage = 'Application submitted successfully!';

    // Reset form after successful submission
    this.applicationForm.reset();

    this.skills.clear();
    this.skills.push(this.createSkill());

    this.projects.clear();

    this.applicationForm.patchValue({
      professionalInformation: {
        experienceType: 'Fresher',
      },
      accountInformation: {
        termsAccepted: false,
      },
    });

    this.updateExperienceValidators();

    this.submitted = false;
  }
}
