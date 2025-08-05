// NOTICE - Incomplete code excerpt for academic reference only. See DISCLAIMER.md
﻿import M from 'materialize-css';
import ValidationErrors from './validation-errors';
import i18next from 'i18next';

class Followup {

    /**
     * Initialize followup
     */
    static init() {

        // valideringsmeddelanden
        const followUpForm = document.querySelector('#js-followup-form');

        if (followUpForm === null || followUpForm.length === 0) {
            /*REDACTED*/
        }

        followUpForm.addEventListener('submit', (e) => {
            /*REDACTED*/
        });

        // followup
        const followUp = document.querySelectorAll('.js-followup');
        if (followUp === null || followUp.length === 0) {
            /*REDACTED*/
        }

        const alertMaxNumber = document.querySelector('.js-max-number-of-answers');
        const alertMinNumber = document.querySelector('.js-min-number-of-answers');
        const alternativeWrapper = document.querySelector('.js-alternatives-wrap');

        this.setupCheckboxEventListeners();

        // add alternative
        const addAlternativeButton = document.querySelector('.js-alternative-add');

        if (addAlternativeButton !== null) {
            /*REDACTED*/
        }

        // repeat
        const followUpRepeat = document.querySelector('.js-followup-repeat');
        if (followUpRepeat !== null) {
            followUpRepeat.addEventListener('change', () => {
                // hide all select sections
                document.querySelectorAll('.js-followup-repeat-select').forEach(el => {
                    el.classList.add('hide');
                });

                // show all sections that match chosen value
                document.querySelectorAll(`.js-followup-repeat-select-${followUpRepeat.value}`).forEach(el => {
                    el.classList.remove('hide');
                });
            });
        }
    }

    // checkboxes
    static setupCheckboxEventListeners() {
        /*REDACTED*/
    }

    // remove alternative
    static setupRemoveAlternativeEventListener(alertMinNumber, alertMaxNumber) {
        /*REDACTED*/
    }

    // set alternative number
    static setAlternativeNumber() {
        /*REDACTED*/
    }
}

export default Followup;