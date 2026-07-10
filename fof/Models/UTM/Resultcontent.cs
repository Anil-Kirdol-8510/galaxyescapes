using Antlr.Runtime.Tree;
using Elmah.ContentSyndication;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.EnterpriseServices.CompensatingResourceManager;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Lifetime;
using System.Security.Policy;
using System.ServiceModel.Channels;
using System.Web;
using System.Web.Helpers;
using System.Web.Services.Description;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;

namespace fof.Models.UTM
{
    public class FCcontentEN
    {
        public static string filteryourresult
        {
            get { return "Filter Your Result"; }
        }
        public static string modifysearch
        {
            get { return "Modify"; }
        }
        public static string hoursaday
        {
            get { return "24 Hours A Day"; }
        }
        public static string daysaweek
        {
            get { return "7 Days a week"; }
        }
        public static string direct
        {
            get { return " Direct"; }
        }
        public static string person
        {
            get { return "PP"; }
        }
        public static string select
        {
            get { return "Select"; }
        }
        public static string flightdetails
        {
            get { return "Flight Details"; }
        }
        public static string moreflights
        {
            get { return "More Flights"; }
        }
        public static string stop
        {
            get { return " Stop"; }
        }
        public static string traveller
        {
            get { return "Traveller"; }
        }
        public static string economy
        {
            get { return "Economy"; }
        }
        public static string premiumeconomy
        {
            get { return "Premium Economy"; }
        }
        public static string roundtrip
        {
            get { return "Round Trip"; }
        }
        public static string oneway
        {
            get { return "One Way"; }
        }
        public static string business
        {
            get { return "Business"; }
        }
        public static string firstclass
        {
            get { return "First Class"; }
        }
        public static string children
        {
            get { return "Children"; }
        }

        public static string below
        {
            get { return "Below"; }
        }
        public static string years
        {
            get { return "Year"; }
        }
        public static string clearall
        {
            get { return "Clear All"; }
        }
        public static string stops
        {
            get { return " Stops"; }
        }
        public static string airlines
        {
            get { return "Airlines"; }
        }
        public static string times
        {
            get { return "Times"; }
        }
        public static string takeoff
        {
            get { return "Take Off"; }
        }
        public static string landing
        {
            get { return "Landing"; }
        }
        public static string landingat
        {
            get { return "Landing in"; }
        }
        public static string price
        {
            get { return "$ Price"; }
        }
        public static string selectall
        {
            get { return "Select All"; }
        }
        public static string Return
        {
            get { return "RETURN"; }
        }
        public static string Adult
        {
            get { return "Adults"; }
        }
        public static string Child
        {
            get { return "Child"; }
        }
        public static string infant
        {
            get { return "Infant "; }
        }
        public static string businessclass
        {
            get { return "Business Class"; }
        }
        public static string Search
        {
            get { return "Search"; }
        }
        
       
        public static string paxtypevalidation
        {
            get { return "You Cannot Enter More Than 9 Passengers"; }
        }
        public static string LeavingdValidation
        {
            
            get { return "Please Enter Leaving From."; }
        }
        public static string Validleavingcode
        {

            get { return "Please Enter Valid Leaving From !!!"; }
        }
        public static string GoingdValidation
        {

            get { return " Please Enter Going To !!!"; }
        }
        public static string Validgoingcode
        {

            get { return "Please Enter Valid Going To !!!"; }
        }
        public static string Departuredate
        {

            get { return "Please Enter Departure Date !!!"; }
        }
        public static string Returnvalidate
        {

            get { return "Please Enter Return Date !!!"; }
        }

        //Pasenger Detils Startfrom here
        public static string SearchFlights
        {
            get { return "Search Flights"; }
            
        }
        public static string Departure
        {

            get { return "DEPARTURE"; }
        }
        public static string Journeytime
        {

            get { return "JOURNEY TIME"; }
        }
        public static string Baggageinsurance
        {

            get { return "Baggage Insurance"; }
        }
        public static string ContactDetails
        {

            get { return "Contact Details"; }
        }
        public static string LeadPassenger
        {

            get { return "Lead Passenger"; }
        }
        public static string Email
        {

            get { return "Email"; }
        }
        public static string VerifyEmailAddress
        {

            get { return "Verify Email Address"; }
        }
        public static string MainContactNumber
        {

            get { return "Main Contact Number"; }
        }
        public static string MobileNumber
        {

            get { return "Mobile Number"; }
        }
        
        public static string PassengerNames
        {

            get { return "PassengerNames"; }
        }
        public static string paxnamemsg
        {

            get { return "Please enter all details as shown on the passport."; }
        }
        public static string travellermsg   
        {

            get { return "Primary contact must be an adult."; }
        }
        public static string Title
        {

            get { return "Title"; }
        }
        public static string FirstMiddleName
        {

            get { return "First + Middle Name"; }
        }
        public static string LastName
        {

            get { return "Last Name"; }
        }
        public static string Gender
        {

            get { return "Gender"; }
        }
        public static string DateofBirth
        {

            get { return "Date of Birth"; }
        }
        public static string checkboxhalfmsg
        {

            get { return "By checking this box you agree that you have read and accepted the"; }
        }
        public static string Term
        {

            get { return "Terms"; }
        }
        public static string Condition
        {

            get { return "Conditions"; }
        }
        public static string Privacy
        {
            
            get { return "Privacy"; }
        }
        public static string Policy
        {
            
            get { return "Policy"; }
        }


        public static string Checkboxfullmesg
        {

            get { return "You also acknowledge that this will serve as your electronic signature."; }
        }
        public static string Bookingdetails
        {
            get { return "Your Booking Details"; }
        }
        public static string Returnflight
        {
            get { return " RETURN FLIGHT"; }
        }
        public static string Flight
        {
            get { return "Flight"; }
        }
        public static string PricingDetails
        {
            get { return "Pricing Details"; }
        }
        public static string Payable
        {
            get { return "Payable"; }
        }
        public static string Bookingfeeincluded
        {
            get { return "Booking fee included"; }
        }
        public static string TotalPrice
        {
            get { return "Total Price:"; }
        }
        public static string InclBookingFee
        {
            get { return "(Incl. Tax & Booking Fee)"; }
        }
        public static string Month
        {
            get { return "Month"; }
        }

        public static string Year
        {
            get { return "Year"; }
        }
        public static string Baggage
        {
            get { return "Baggage"; }
        }
        public static string Emailconfirmationmsg
        {
            get { return "The confirmation of your flight shall be emailed to you."; }
        }
        public static string MobileNobmsg
        {
            
            get { return "We request for a legit mobile number to correspond any changes in itinerary or pass on relevant information on your trip.."; }
        }
        public static string Day
        {
            get { return "Day"; }
        }

        public static string Class
        {

            get { return "Cabin"; }
        }
        public static string ContinuetoBook
        {
            get { return "Continue to Book"; }
        }
        public static string PleaseWait
        {
            get { return "Please Wait..."; }
        }
        public static string Emailpax { get { return "Please enter the email."; } } 
        public static string verifyEmailpax { get { return "Please enter the email."; } }  
        public static string Mobilenumberpax { get { return "Please enter the mobile number."; } }
        public static string ContactNumberpax { get { return "Please enter contact no."; } }  //pax
        public static string firstnamepax { get { return "Please enter the first name."; } }  
        public static string lastnamepax { get { return "Please enter the last name."; } } 
        public static string selectgenderpax { get { return "Please select the gender."; } }  
        public static string daypax { get { return "Please select day."; } }  
        public static string monthpax { get { return "Please select month."; } }  
        public static string yearpax { get { return "Please select year."; } }  
        public static string vaidemail { get { return "Please enter a valid email address."; } }  
        public static string mailnotmatchpax { get { return "Your email does not match."; } } 
        public static string contactpax { get { return "Please enter the contact number."; } }  
        public static string titlepax { get { return "Please select the title."; } }  
        public static string checkbox { get { return "Please check this box."; } }
        public static string thankyoupop { get { return "Thank You!"; } }
        public static string Oops { get { return "Oops..."; } }
        public static string somethingwrong { get { return "Something went wrong!"; } }
        public static string callbackrequest { get { return "<h5 style='margin: 10px 0px;font-size:15px;line-height: normal;font-weight: 400;'>We have received your call-back request. Our executives will contact you <br/> as soon as possible.!</h5>"; } }

        //paymentdetails 
        public static string Address1 { get { return "Please enter address 1."; } }
        public static string PaymentDetails
        {

            get { return "Payment Details"; }
        }
        public static string Cardnumber
        {

            get { return "Card Number:*"; }
        }
        public static string Securitycode
        {

            get { return "Security Code:*"; }
        }
        public static string Nameoncard
        {

            get { return "Name On Card:*"; }
        }
        public static string BillingDetails
        {

            get { return "Billing Details"; }
        }
        public static string BillingAddress
        {

            get { return "Billing Address :"; }
        }
        public static string City
        {

            get { return "City"; }
        }
        public static string PostalCode
        {

            get { return "Postal Code"; }
        }
        public static string Country
        {

            get { return "Country"; }
        }
        public static string FlightInformation
        {

            get { return "Flight Information"; }
        }
        public static string PriceDetails
        {

            get { return "Price Details"; }
        }
        public static string citynameplaceholder
        {

            get { return "City Name Placeholder"; }
        }
        public static string EnterPostalCode
        {

            get { return "Enter Postal Codel"; }
        }
        public static string Expirationdate
        {

            get { return "Expiration Date:*"; }
        }
        public static string Cardvalidateionplace
        {

            get { return "Enter 16-digit card number"; }
        }

        public static string CVVnumberplace
        {
            get { return "CVV Number"; }
        }
        public static string FullName
        {
            get { return "Full Name"; }
        }
        public static string Entercityname
        {
            get { return "Enter city name"; }
        }

        public static string Expriyvalidation
        { 
            get { return "Invalid your expiration year"; }
        }
        public static string Cardnumverify
        {
            get { return "Please enter valid card no"; }
        }
        public static string CardnumEnter
        {
            get { return "Please enter card number."; }
        }
        public static string Selectmonth
        {
            get { return "Please select the month.."; }
        }
        public static string Selectyear
        {
            get { return "Please select the year."; }
        }
        public static string Entersecuritycode
        {
            get { return "Please enter security code."; }
        }
        public static string Nameoncardvalidate
        {
            get { return "Please enter name on card."; }
        }
        public static string CardnumEntervalidate
        {
            get { return "Please enter card number."; }
        }
        public static string Entercityvalidate
        {
            get { return "Please enter city."; }
        }
        public static string Enterpostalrvalidate
        {
            get { return "Please enter postal code."; }
        }
        public static string Entercountyrvalidate
        {
            get { return "Please select the country."; }
        }

        //Confirmation/Bookingpage
        public static string thankyou  {  get { return "Thank you for your reservation request. It is under review and will be confirmed once we receive your authorization. An e-ticket will be sent to your email upon confirmation."; }}
        public static string callpax  { get { return "(Please call to confirm your reservation))"; }}
        public static string BookingRequest  { get { return "Booking Request Number"; }}
        public static string BillingPhone  { get { return "Billing Phone :"; } }
        public static string BookedOn  { get { return "Booked On:"; }}
        public static string AlternatePhone  { get { return "Alternate Phone:"; } }
        public static string CustomerInformation  { get { return "Customer Information"; }}
        public static string AirlinePNR  {  get { return "Airline PNR:"; } }
        public static string FirstName { get { return "First Name:"; } }
        public static string ETicket { get { return "E-Ticket"; } }
        public static string TripOverview { get { return "Trip Overview"; } }
        public static string TripRef  { get { return " Trip Ref :-"; } }
        public static string Status {  get { return "Status"; } }
        public static string itinerary  {  get { return "Itinerary"; } }
        public static string Depart  { get { return "Depart"; } }
        public static string BaggageInformation { get { return "Baggage Information"; } }
        public static string Carryonbag  { get { return "Carry-on bag:"; } }
        public static string Included { get { return "Included:"; } }
        public static string Checkedbag{ get { return "Checked bag"; } }
        public static string FareType{ get { return " Fare Type"; } }
        public static string FarePerPerson { get { return "Fare Per Person"; } }
        public static string NoofPassenger{ get { return "No. of Passenger"; } }
        public static string TotalFare{ get { return "Total Fare"; } }
        public static string CustomerSupportDetails { get { return "Customer Support Details"; } }
        public static string PhoneNumber { get { return "PhoneNumber"; } }
        public static string TermsandConditions { get { return "Terms and Conditions"; } }
        public static string ImportantInformation { get { return "Important Information Before Your Trip"; } }
        public static string ThankyouFind { get { return "Thank you for booking with Find Flight Cost. Please review the following key points to ensure a smooth travel experience."; } }
        public static string TicketingandFareGuarantee { get { return "Ticketing and Fare Guarantee :"; } }
        public static string CreditCardVerification { get { return "Credit Card Verification :"; } }
        public static string pendingcreditcard { get { return "Tickets are currently on hold pending credit card verification. They will only be issued once payment has been successfully processed."; } }
        public static string Fares { get { return "Fares."; } }
        public static string Faresguaranteed { get { return " Fares are not guaranteed until the tickets are issued. You will receive your tickets only after card verification is successfully completed and Once confirmed, reservations cannot be changed, refunded, or endorsed."; } }
        public static string VerifyYour { get { return "Verify Your Details :"; } }
        public static string Names { get { return "Names  :"; } }
        public static string Doublecheckyour { get { return "Double-check your travel dates, times, airline, and stopovers. Incorrect details may result in penalties, fare differences, and service fees."; } }
        public static string Changes { get { return "Changes:"; } }
        public static string adjustmentsservicefees { get { return "Any changes to your dates or routing are subject to airline penalties, fare adjustments, and our service fees."; } }
        public static string BaggageAllowance { get { return "Baggage Allowance :"; } }
        public static string baggagearrangements { get { return "Most airlines include at least one piece of checked baggage. However, allowances may vary based on your destination. Additional baggage can be purchased if needed. Contact our consultants for assistance with baggage arrangements."; } }
        public static string AvailabilityIssues { get { return "Availability Issues :"; } }
        public static string suitablealternatives { get { return "In rare instances, your booked product may become unavailable due to technical issues or supplier changes. Our consultants will promptly inform you and offer suitable alternatives."; } }
        public static string VisaRequirements { get { return "Visa Requirements :"; } }
        public static string traveldestinations { get { return "It is your responsibility to ensure you have obtained the necessary visas for your travel destinations."; } }
        public static string ReservationReconfirmation { get { return "Reservation Reconfirmation :"; } }
        public static string reconfirming { get { return "We recommend reconfirming your reservation with us at least 72 hours before departure to confirm all aspects of your trip. Find Flight Cost is not liable for any inconveniences or losses if you do not reconfirm."; } }
        public static string ContactUs { get { return "Contact Us."; } }
        public static string CustomerServices { get { return "For any questions or further assistance, please contact our Customer Services"; } }
        public static string Headerffc { get { return "Thank you for choosing Find Flight Cost. We appreciate your business and look forward to assisting with your future travel plans."; } }
        public static string Safetravels { get { return "Safe travels!"; } }
        public static string TollFreeNumber { get { return "Toll-Free Number!"; } }

        public static string BookingStatus
        {
            get { return "BookingStatus:-"; }
        }

        public static string Track { get { return "Track"; } }
        public static string BookThisPhonefare { get { return " Book This Phone fare"; } }
        public static string Whatisphonefare { get { return "What is phone fare ?"; } }
        public static string Seatavailblityoninlinepopup { get { return "*Fares are subjected to seat availability  and not guaranteed until ticketed"; } }
        public static string GetAnInstantCallback { get { return "Get An Instant Callback"; } }
        public static string OR { get { return "OR"; } }
        public static string PleaseEnterYourNumber { get { return "Please Enter Your Number"; } }
        public static string callnow { get { return "Call Now"; } }
        public static string Callme { get { return "Call Me"; } }
        public static string CallOnlyOffer { get { return "Call Only Offer"; } }
        public static string withMajorairlines { get { return "with Major airlines"; } }
        public static string JOURNEYTIME { get { return "JOURNEY TIME"; } }
        public static string OperatedBy  { get { return "Operated By "; } }
        public static string Duration { get { return "Duration"; } }
        public static string ExclusiveDeals { get { return "Exclusive Deals"; } }
        public static string PricePerAdult { get { return "Price Per Adult."; } }
        public static string infantdesc { get { return "(Below 2 yrs)"; } }
        public static string childdesc { get { return "(2 - 12 yrs)"; } }
        public static string adtdesc { get { return "(18+ yrs)"; } }
        public static string Leavfrom { get { return "Leaving From"; } }
        public static string Leavto { get { return "Going To"; } }
        public static string departdate { get { return "Departure Date"; } }
        public static string returndate { get { return "Return Date"; } }
        public static string Travellers { get { return "Travellers"; } }
        public static string Leavefrom { get { return "Enter Leaving From !!!"; } }
        public static string Leaveto { get { return "Enter Going To !!!"; } }
        public static string edpartdate { get { return "Enter Departure Date !!!"; } }
        public static string ereturndate { get { return "Enter Return Date !!!"; } }
        public static string Layover { get { return "Layover"; } }



    }
    public class FCcontentSPN
    {
        public static string filteryourresult
        {
            get { return "Filtrar tu resultado"; }
        }
        public static string modifysearch
        {
            get { return "Modificar"; }
        }
        public static string hoursaday
        {
            get { return "24 Horas al día"; }
        }
        public static string daysaweek
        {
            get { return "7 Días a la semana"; }
        }
        public static string direct
        {
            get { return " Directo"; }
        }
        public static string person
        {
            get { return "persona"; }
        }
        public static string select
        {
            get { return "seleccionar"; }
        }
        public static string flightdetails
        {
            get { return "Detalles del vuelo"; }
        }
        public static string moreflights
        {
            get { return "Másvuelos"; }
        }
        public static string stop
        {
            get { return " Escala"; }
        }
        public static string traveller
        {
            get { return "Viajero"; }
        }
        public static string economy
        {
            get { return "Económica"; }
        }
        public static string premiumeconomy
        {
            get { return "Premium económica"; }
        }
        public static string roundtrip
        {
            get { return "Viaje redondo"; }
        }
        public static string oneway
        {
            get { return "Solo ida"; }
        }
        public static string business
        {
            get { return "Negocios"; }
        }
       
        public static string firstclass
        {
            get { return "Primera clase"; }
        }
        public static string children
        {
            get { return "Niños"; }
        }

        public static string below
        {
            get { return "Por debajo de"; }
        }
        public static string years
        {
            get { return "Años"; }
        }
        public static string clearall
        {
            get { return "Borrar todo"; }
        }
        public static string stops
        {
            get { return " Escalas"; }
        }
        public static string airlines
        {
            get { return "Aerolíneas"; }
        }
        public static string times
        {
            get { return "Horarios"; }
        }
        public static string takeoff
        {
            get { return "Despegue"; }
        }
        public static string landing
        {
            get { return "Aterrizaje"; }
        }
        public static string landingat
        {
            get { return "Aterrizando en"; }
        }
        public static string price
        {
            get { return "$ Precio"; }
        }
        public static string selectall
        {
            get { return "Seleccionar todo"; }
        }
        public static string Return
        {
            get { return "Regreso"; }
        }
        public static string Adult
        {
            get { return "Adultos"; }
        }
        public static string Child
        {
            get { return "Niños"; }
        }
        public static string infant
        {
            get { return "Infante"; }
        }
        public static string businessclass
        {
            get { return "Clase ejecutiva"; }
        }
        public static string Search
        {
            get { return "Buscar"; }
        }
        public static string paxtypevalidation
        {
            get { return "No puedes ingresar más de 9 pasajeros"; }
        }
        public static string LeavingdValidation
        {
           
           get { return "Por favor, ingrese el lugar de salida."; }
        }
      
        public static string Validleavingcode
        {

            get { return "Por favor, ingrese un lugar de salida válido. !!!"; }
        }
        public static string GoingdValidation
        {

            get { return "Por favor, ingrese el destino !!!"; }
        }
        public static string Validgoingcode
        {

            get { return "Por favor, ingrese un destino válido !!!"; }
        }
        public static string Departuredate
        {

            get { return "Por favor, ingrese la fecha de salida. !!!"; }
        }
        public static string Returnvalidate
        {

            get { return "Por favor, ingrese la fecha de regreso !!!"; }
        }
        //Pasenger Detils Startfrom here
        public static string SearchFlights
        {

            get { return "Buscar vuelos"; }
        }
        public static string Departure
        {

            get { return "Salida"; }
        }
        public static string Journeytime
        {

            get { return "Tiempo de viaje"; }
        }
        public static string Baggageinsurance
        {

            get { return "Seguro de equipaje"; }
        }

        public static string ContactDetails
        {
            get { return "Detalles de contacto"; }
        }

        public static string LeadPassenger
        {
            get { return "Pasajero principal"; }
        }

        public static string Email
        {
            get { return "Correo electrónico"; }
        }

        public static string VerifyEmailAddress
        {
            get { return "Verificar dirección de correo electrónico"; }
        }

        public static string MainContactNumber
        {
            get { return "Número de contacto principal"; }
        }

        public static string MobileNumber
        {
            get { return "Número de teléfono móvil"; }
        }

        public static string paxmobMsg
        {
            get { return "Solicitamos un número móvil legítimo para corresponder cualquier cambio en el itinerario o para transmitir información relevante sobre su viaje."; }
        }

        public static string PassengerNames
        {
            get { return "Nombres de los pasajeros"; }
        }

        public static string paxnamemsg
        {
            get { return "Por favor ingrese todos los detalles como se muestra en el pasaporte."; }
        }

        public static string travellermsg
        {
            get { return "el contacto principal debe ser un adulto."; }
        }

        public static string Title
        {
            get { return "Título"; }
        }

        public static string FirstMiddleName
        {
            get { return "Primer + Segundo nombre"; }
        }

        public static string LastName
        {
            get { return "Apellido"; }
        }

        public static string Gender
        {
            get { return "Género"; }
        }

        public static string DateofBirth
        {
            get { return "Fecha de nacimiento"; }
        }

        public static string checkboxhalfmsg
        {

            get { return "Al marcar esta casilla, usted acepta que ha leído y aceptado los"; }
        }
        public static string Term
        {

            get { return "Término"; }
        }
        public static string Condition
        {

            get { return "Condición"; }
        }
        public static string Privacy
        {
            
           get { return "Privacidad"; }
        }
        public static string Policy
        {
            
            get { return "Política"; }
        }
        public static string Checkboxfullmesg
        {

            get { return "También reconoce que esto servirá como su firma electrónica."; }
        }

        public static string Bookingdetails
        {
            get { return "Detalles de la reserva"; }
        }

        public static string Returnflight
        {
            get { return "VUELO DE REGRESO"; }
        }

        public static string Flight
        {
            get { return "Vuelo"; }
        }

        public static string PricingDetails
        {
            get { return "Detalles de precios"; }
        }

        public static string Payable
        {
            get { return "Pagadero"; }
        }

        public static string Bookingfeeincluded
        {
            get { return "Comisión de reserva incluida"; }
        }

        public static string TotalPrice
        {
            get { return "Precio total"; }
        }

        public static string InclBookingFee
        {
            get { return "(Incl. impuestos y comisión de reserva)"; }
        }

        public static string Month
        {
            get { return "Mes"; }
        }

        public static string Year
        {
            get { return "Año"; }
        }
        public static string  Baggage
        {
            get { return "Equipaje"; }
        }
        public static string Emailconfirmationmsg
        {
            get { return "La confirmación de su vuelo le será enviada por correo electrónico."; }
        }
        public static string MobileNobmsg
        {
            
            get { return "Solicitamos un número de móvil válido para comunicar cualquier cambio en el itinerario o para transmitir información relevante sobre su viaje."; }
        }
        public static string Paxmessage
        {

            get { return " Por favor, ingrese todos los detalles tal como aparecen en el pasaporte."; }
        }
        public static string Day
        {

            get { return "Día"; }
        }
        
        public static string Class
        {

            get { return "Cabin"; }
        }
        public static string ContinuetoBook
        {

            get { return "Continuar con la reserva"; }
        }
        public static string PleaseWait
        {
            
            get { return "Por favor, espere..."; }
        }
        public static string Emailpax { get { return "Por favor, ingrese el correo electrónico para verificar."; } }  //pax
        public static string verifyEmailpax { get { return "Por favor, ingrese el correo electrónico."; } }  //pax
        public static string Mobilenumberpax { get { return "Por favor, ingrese el número de móvil."; } }  //pax
        public static string ContactNumberpax { get { return "Por favor, ingrese el número de contacto."; } }  //pax
        public static string firstnamepax { get { return "Por favor, ingrese el primer nombre."; } }  //pax
        public static string lastnamepax { get { return "Por favor, ingrese el apellido."; } }  //pax
        public static string selectgenderpax { get { return "Por favor, seleccione el género."; } }  //pax
        public static string daypax { get { return "Por favor, especifique el día de nacimiento."; } }  //pax
        public static string monthpax { get { return "Por favor, especifique el mes de nacimiento."; } }  //pax
        public static string yearpax { get { return "Por favor, especifique el año de nacimiento."; } }  //pax
        public static string vaidemail { get { return "Por favor, ingrese una dirección de correo electrónico válida."; } }  //pax
        public static string mailnotmatchpax { get { return "Tu correo electrónico no coincide."; } }  //pax
        public static string contactpax { get { return "Por favor ingrese el número de contacto.."; } }  //pax
        public static string titlepax { get { return "Por favor seleccione el título."; } }  //pax
        public static string checkbox { get { return "Por favor, marque esta casilla."; } }  //pax
        public static string thankyoupop { get { return "¡Gracias!"; } }
        public static string Oops { get { return "Ups..."; } }
        public static string somethingwrong { get { return "¡Algo salió mal!"; } }
        public static string callbackrequest { get { return "<h5 style='margin: 10px 0px;font-size:15px;line-height: normal;font-weight: 400;'>Hemos recibido su solicitud de devolución de llamada. Nuestros ejecutivos se pondrán en contacto con usted <br/> lo antes posible.</h5>"; } }

        //Payment Details
        public static string PaymentDetails
        {

            get { return "Detalles de pago"; }
        }
        public static string Cardnumber
        {

            get { return "Número de tarjeta:*"; }
        }
        public static string Securitycode
        {

            get { return "Código de seguridad:*"; }
        }
        public static string Nameoncard
        {

            get { return "Nombre en la tarjeta:*"; }
        }
        public static string BillingDetails
        {

            get { return "Detalles de facturación"; }
        }
        public static string BillingAddress
        {

            get { return "Dirección de facturación"; }
        }
        public static string City
        {

            get { return "Ciudad"; }
        }
        public static string PostalCode
        {

            get { return "Código Postal"; }
        }
        public static string Country
        {

            get { return "País"; }
        }
        public static string FlightInformation
        {

            get { return "Información de vuelo"; }
        }
        public static string PriceDetails
        {

            get { return "Información de vuelo"; }
        }
        public static string citynameplaceholder
        {

            get { return "Ingrese el nombre de la ciudad"; }
        }
        public static string EnterPostalCode
        {

            get { return "Ingrese el código postal"; }
        }
        public static string Expirationdate
        {

            get { return "Fecha de expiración:*"; }
        }
        public static string Cardvalidateionplace
        {

            get { return "Ingrese el número de tarjeta de 16 dígitos"; }
        }

        public static string CVVnumberplace
        {
            get { return " Número CVV "; }
        }
        public static string FullName
        {
            get { return "Nombre completo "; }
        }
        public static string Entercityname
        {
            get { return "Ingrese el nombre de la ciudad"; }
        }
        public static string Expriyvalidation
        {
            
            get { return "Año de expiración inválido"; }
        }
        public static string Cardnumverify
        {
            
            get { return "Por favor, ingrese un número de tarjeta válido"; }
        }
        public static string CardnumEnter
        {
            get { return "Por favor, ingrese el número de tarjeta.."; }
        }
        public static string Selectmonth
        {
            get { return "Por favor, seleccione el mes."; }
        }
        public static string Selectyear
        {
            get { return "Por favor, seleccione el año."; }
        }
        public static string Entersecuritycode
        {
            get { return "Por favor, ingrese el código de seguridad."; }
        }
        public static string Nameoncardvalidate
        {
            get { return "Por favor, ingrese el nombre en la tarjeta."; }
        }
        public static string CardnumEntervalidate
        {
            get { return "Por favor, ingrese el número de tarjeta."; }
        }
        public static string Entercityvalidate
        {
            get { return "Por favor, ingrese la ciudad."; }
        }
        public static string Enterpostalrvalidate
        {
            get { return "Por favor, ingrese el código postal."; }
        }
        public static string Entercountyrvalidate
        {
            get { return "Por favor, seleccione el país."; }
        }
        public static string Address1 { get { return "Por favor, ingrese la dirección 1."; } } //payment

        //Confirmation/Bookingpage
        public static string thankyou
        {
            get { return "Gracias por su solicitud de reserva.Está en revisión y será confirmada una vez recibamos su autorización. Un billete electrónico será enviado a su correo electrónico una vez confirmada.\r\n"; }
        }
        public static string BookingStatus
        {
            get { return "Estado de la reserva."; }
        }
        public static string BookingRequest
        {
            get { return "Número de solicitud de reserva"; }
        }
        public static string BillingPhone
        {
            get { return "Teléfono de facturación :"; }
        }
        public static string BookedOn
        {
            get { return "Reservado en:"; }
        }
        public static string AlternatePhone
        {
            get { return "Teléfono alternativo:"; }
        }
        public static string CustomerInformation
        {
            get { return "Información del cliente:"; }
        }
        public static string AirlinePNR
        {
            get { return "PNR de la aerolínea:"; }
        }
        public static string FirstName
        {
            get { return "PNR de la aerolínea:"; }
        }
        public static string ETicket
        {
            get { return "Billete electrónico"; }
        }
        public static string TripOverview
        {
            get { return "Resumen del viaje"; }
        }
        public static string TripRef
        {
            get { return "Referencia del viaje :-"; }
        }
        public static string Status
        {
            get { return "Estado"; }
        }
        public static string Itinerary
        {
            get { return "Itinerario"; }
        }
        public static string Depart
        {
            get { return "Itinerario"; }
        }
        public static string BaggageInformation
        {
            get { return "Información de equipaje"; }
        }
        public static string Carryonbag
        {
            get { return "Equipaje de mano:"; }
        }
        public static string Included
        {
            get { return "Equipaje de mano:"; }
        }
        public static string Checkedbag
        {
            get { return "Equipaje facturado"; }
        }
        public static string FareType
        {
            get { return "Tipo de tarifa"; }
        }
        public static string FarePerPerson
        {
            get { return "Tarifa por persona"; }
        }
        public static string NoofPassenger
        {
            get { return "Número de pasajeros"; }
        }
        public static string TotalFare
        {
            get { return "Tarifa total"; }
        }
        public static string CustomerSupportDetails
        {
            get { return "Detalles de soporte al cliente"; }
        }
        public static string PhoneNumber
        {
            get { return "Número de teléfono"; }
        }
        public static string TermsandConditions
        {
            get { return "Términos y condiciones"; }
        }
        public static string ImportantInformation
        {
            get { return "Información importante antes de su viaje"; }
        }
        public static string ThankyouFind
        {
            get { return "Gracias por reservar con Find Flight Cost. Por favor, revise los siguientes puntos clave para asegurar una experiencia de viaje sin inconvenientes."; }
        }
        public static string TicketingandFareGuarantee
        {
            get { return "Emisión de boletos y garantía de tarifas :"; }
        }
        public static string CreditCardVerification
        {
            get { return "Verificación de tarjeta de crédito :"; }
        }
        public static string pendingcreditcard
        {
            get { return "Los boletos están actualmente en espera de la verificación de la tarjeta de crédito. Solo se emitirán una vez que el pago haya sido procesado con éxito."; }
        }
        public static string Fares
        {
            get { return "Tarifas."; }
        }
        public static string Faresguaranteed
        {
            get { return "Las tarifas no están garantizadas hasta que los boletos sean emitidos. Recibirá sus boletos solo después de que se complete con éxito la verificación de la tarjeta. Una vez confirmada, la reserva no podrá ser cambiada, reembolsada ni endosada."; }
        }
        public static string VerifyYour
        {
            get { return "Verifique sus detalles :"; }
        }
        public static string Names
        {
            get { return "Nombres  :"; }
        }
        public static string Doublecheckyour
        {
            get { return "Verifique nuevamente sus fechas de viaje, horas, aerolínea y escalas. Los detalles incorrectos pueden resultar en penalizaciones, diferencias en tarifas y cargos por servicio."; }
        }
        public static string Changes
        {
            get { return "Cambios:"; }
        }
        public static string adjustmentsservicefees
        {
            get { return "Cualquier cambio en sus fechas o ruta está sujeto a penalizaciones de la aerolínea, ajustes de tarifas y nuestros cargos por servicio."; }
        }
        public static string BaggageAllowance
        {
            get { return "Permiso de equipaje :"; }
        }
        public static string baggagearrangements
        {
            get { return "La mayoría de las aerolíneas incluyen al menos una pieza de equipaje facturado. Sin embargo, los permisos pueden variar según su destino. Se puede comprar equipaje adicional si es necesario. Contacte con nuestros asesores para obtener ayuda con los arreglos de equipaje."; }
        }
        public static string AvailabilityIssues
        {
            get { return "Problemas de disponibilidad :"; }
        }
        public static string suitablealternatives
        {
            get { return "En casos raros, el producto reservado puede volverse no disponible debido a problemas técnicos o cambios en el proveedor. Nuestros asesores lo informarán de inmediato y le ofrecerán alternativas adecuadas."; }
        }
        public static string VisaRequirements
        {
            get { return "Requisitos de visa :"; }
        }
        public static string traveldestinations
        {
            get { return "Es su responsabilidad asegurarse de que ha obtenido las visas necesarias para sus destinos de viaje."; }
        }
        public static string ReservationReconfirmation
        {
            get { return "Reconformación de reserva :"; }
        }
        public static string reconfirming
        {
            get { return "Recomendamos reconfirmar su reserva con nosotros al menos 72 horas antes de la salida para confirmar todos los aspectos de su viaje. Find Flight Cost no se hace responsable de cualquier inconveniente o pérdida si no reconfirma."; }
        }
        public static string ContactUs
        {
            get { return "Contáctenos."; }
        }
        public static string CustomerServices
        {
            get { return "Para cualquier pregunta o asistencia adicional, por favor contacte a nuestro servicio al cliente"; }
        }
        public static string Headerffc
        {
            get { return "Gracias por elegir Find Flight Cost. Agradecemos su preferencia y esperamos poder ayudarle con sus futuros planes de viaje."; }
        }
        public static string Safetravels
        {
            get { return "¡Que tenga un buen viaje!"; }
        }
        public static string callpax { get { return "(Número gratuito or Número sin costo)"; } }
        public static string TollFreeNumber
        {

            get { return " Número Gratuito"; }
        }
        public static string itinerary { get { return "Itinerario"; } }
        public static string Track { get { return "Pista"; } }
        public static string BookThisPhonefare { get { return "Reservar esta tarifa por teléfono"; } }
        public static string Whatisphonefare { get { return "Tarifa telefónica"; } }
        public static string Seatavailblityoninlinepopup { get { return "*Las tarifas están sujetas a la disponibilidad de asientos y no están garantizadas hasta que se emita el boleto."; } }
        public static string GetAnInstantCallback { get { return "Obtén una devolución de llamada instantánea."; } }
        public static string OR { get { return "O"; } }
        public static string PleaseEnterYourNumber {  get { return "Por favor, ingrese su número."; } }
        public static string callnow { get { return "Llama ahora"; } }
        public static string Callme { get { return "Llama me."; } }
        public static string CallOnlyOffer { get { return "Oferta solo por llamada."; } }
        public static string withMajorairlines { get { return "Con aerolíneas principales."; } }
        public static string JOURNEYTIME { get { return "Tiempo de viaje."; } }
        public static string OperatedBy { get { return "Operado por "; } }
        public static string Duration { get { return "Duración"; } }
        public static string ExclusiveDeals { get { return "Ofertas exclusivas."; } }
        public static string PricePerAdult { get { return "Precio por adulto."; } }


        public static string infantdesc { get { return "(Menores de 2 años)"; } }
        public static string childdesc { get { return "(2 - 12 años)"; } }
        public static string adtdesc { get { return "(18+ años)"; } }
        public static string Leavfrom { get { return "Saliendo de"; } }
        public static string Leavto { get { return "Yendo a"; } }
        public static string departdate { get { return "Fecha de salida"; } }
        public static string returndate { get { return "Fecha de regreso"; } }
        public static string Travellers { get { return "Viajeros"; } }
        public static string Leavefrom { get { return "Ingrese el lugar de salida"; } }
        public static string Leaveto { get { return "Ingrese el destino"; } }
        public static string edpartdate { get { return "Ingrese la fecha de salida"; } }
        public static string ereturndate { get { return "Ingrese la fecha de regreso"; } }
        public static string Layover { get { return "Escala"; } }

    }
}