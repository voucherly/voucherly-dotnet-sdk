# Changelog

## 2.6.0 - 2026-12-22

- `Payments.CheckoutAsync` answers what the Payment Component would offer to pay a Payment built from a `PaymentCheckoutRequest`, without creating it: a `PaymentCheckout` with the payment gateways it would show, as `CheckoutPaymentGateway`, the customer's credit (`CheckoutWallet`) and prepaid amount (`CheckoutPrepaid`), the amounts (`PaymentCheckoutAmounts`), the lines, the discounts and the invoice availability. No property is required, and an empty request returns the catalog of the configuration.
- `Payments.RetrieveCheckoutAsync` answers the same for what is left to pay of a saved Payment, and throws `ConflictException` with `PAYMENT_CLOSED` when the Payment is no longer requested.
- `Payments.QuoteAsync` and `PaymentQuote` are removed, because the API no longer has the operation: call `CheckoutAsync` instead.
- `PaymentGatewayList.Invoice`, `StoreId` and `PaymentGatewayConfigurationId` are removed, because the API no longer returns them: read them from `CheckoutAsync`.
- `PaymentDiscountRequest.Promotion`, a `PaymentDiscountPromotion` with `ExternalId`, `Name`, `Description` and `Code`, names the promotion of your system behind a discount. It replaces `DiscountName` and `DiscountDescription`, which are removed.
- `ConfirmPaymentRequest.Discounts`, as `ConfirmPaymentRequestDiscount`: with `Lines`, what each discount you declared with a `promotion.externalId` takes off the order once it is changed. A missing or extra one fails with `DISCOUNTS_MISMATCH`.
- `PaymentDiscount.Origin` says who prices the discount again when the order changes (`DiscountOrigin`: `Creator`, `Coupon`, `LoyaltySystem`), and `ConfirmedAmount` what it is worth after a confirmation with lines.

## 2.5.0 - 2026-12-18

- `PaymentGatewayList.Invoice`, a `PaymentGatewayListInvoice`: `Availability` (`InvoiceAvailability`) says whether your checkout should collect the invoice data, before any Payment exists.
- `PaymentInvoice.Missing` lists what the invoice asked for still lacks, as `InvoiceMissingData` values (`name`, `taxId`, `address`, `email`, `sdi`, `pec`); empty when nothing is missing.
- `PaymentInvoice.Availability` and `Problem`, with the `InvoiceProblem` enum, are removed, because the API no longer returns them: read the availability from `PaymentGateways.ListAsync` and what is missing from `Missing`.
- Billing details with a `TaxCode` or a `VatNumber` that cannot make an invoice are refused with `VALIDATION_ERROR`, and `Parameter` names the field to fix, such as `BillingDetails.TaxCode`.
- A transaction while the invoice lacks data is refused with `INVOICE_DATA_REQUIRED`, with the list in `Extensions["missing"]`.
- `LineOrigin.Coupon`: the line is the gift product of a coupon.

## 2.4.0 - 2026-12-17

- `BillingDetails` and `ShippingDetails` on `CreatePaymentRequest`, `UpdatePaymentRequest` and `Payment`: the billing and delivery details of the order, with a `PaymentAddress`. On `UpdatePaymentRequest` each replaces the details of the Payment whole, and an explicit `null` takes them away.
- `BillingDetails` is a `PaymentBillingDetails`, which also carries the invoice data `TaxCode`, `VatNumber`, `Sdi` and `Pec`. With the invoice on request, a `TaxCode` or a `VatNumber` asks for the invoice instead of the scontrino. `ShippingDetails` is a `PaymentContactDetails`.
- `Payment.Invoice`, a `PaymentInvoice`: `Availability` says whether your checkout should collect the invoice data (`InvoiceAvailability`), `Requested` whether the Payment asks for an invoice, and `Problem` what in the billing details keeps it from being issued (`InvoiceProblem`).
- `CreditCardInfo.ExpirationMonth` and `ExpirationYear` are `int?`: they are `null` when the payment gateway did not report the expiration.
- `CreatePaymentRequest.ShippingAddress` is `[Obsolete]`: send `ShippingDetails` instead.

## 2.3.0 - 2026-12-13

- `ListPaymentGatewayParams.StoreExternalId1` and `StoreExternalId2` list the PaymentGateways of a Store you know only by your own identifiers, looked up as on Payment creation.
- `PaymentGatewayList.PaymentGatewayConfigurationId` and `StoreId` say which configuration and which Store the list was resolved for.
- `PaymentGateways.ListAsync` throws `NotFoundException` when the Store or the configuration you name does not exist.

## 2.2.0 - 2026-12-12

- `Payments.UpdateAsync` changes the lines, discounts, store, customer, `ReferenceId` and metadata of a Payment, with `UpdatePaymentRequest`: only the fields you assign are sent, and an explicit `null` on `StoreId` takes the store away.
- `PaymentGatewayInclude.Methods` returns the modalities of each payment gateway in `PaymentGateway.Methods`, as `PaymentGatewayMethod`; `CheckoutName` and `CheckoutImages` on both.
- `Metadata` on `Company`, `CreateCompanyRequest` and `UpdateCompanyRequest`. A `CreateCompanyRequest` with a `ReferenceId` already in use updates that Company instead of failing.
- `Company` on `CreateCustomerRequest` and `UpdateCustomerRequest`, and `RegisteredAt` on `UpdateCustomerRequest`.
- `AllowPromotions` on `CreatePaymentRequest` and `Payment`, `PaymentQuote.SubtotalAmount`, and `PaymentLine.Discounts`, the share of each discount on the line.
- `PaymentLineRequest.GiftCard`, the dedication and recipients of the vouchers a line issues.
- `CreditCardInfo.Fingerprint`, `Transaction.ConfirmedOnUtc`, `PrepaidPolicy.HidesPrices` and `OperationType.AuthorizationExpired`.
- `Company.PriceAdjustmentPercentage` is removed: the API no longer returns it.

## 2.1.0 - 2026-11-03

- `Payments.QuoteAsync` prices the body of a Payment without creating it, and returns a `PaymentQuote`.
- `Companies.UpdateAsync` updates a Company by ID or join code, with `UpdateCompanyRequest`: only the fields you assign are sent, and an explicit `null` removes the `ReferenceId`.
- `ReferenceId` on `Company`, `CreateCompanyRequest` and `ListCompanyParams`, and on `CreateCustomerRequest`, `UpdateCustomerRequest` and `ListCustomerParams`: the ID in your own system.
- `CreatePaymentRequest.Customer`, a `CreatePaymentRequestCustomer` with `ReferenceId`, `Email`, `FirstName`, `LastName`, `PhoneNumber`, `EmailVerified` and `PhoneVerified`. It replaces `CustomerEmail`, `CustomerFirstName`, `CustomerLastName` and `CustomerPhoneNumber`, which are now `[Obsolete]`.
- `CreatePaymentRequest.Company`, a `CreatePaymentRequestCompany` with `ReferenceId`, `Name` and `JoinCode`: the Payment finds the Company by its reference or creates it, and its Customer joins it.
- On the Customer: `Language`, `BirthDate`, `Consents`, `Origin` and `Registered`; on the requests that create and update it, `Language`, `BirthDate` and `Consents`, plus `Origin` and `RegisteredAt` on creation.
- `Payment.SubtotalAmount`, `PaymentLine.SubtotalDiscountAmount`, options of an option on `PaymentLineModifier.Modifiers`, and `CustomerAddress.AdditionalInformation`.
- The meal-voucher amounts and counts, confirmed and refunded, on the revenues reports.
- `LineOrigin.LiveOffer`.
- `Store.ReservationIsActive`, reservations used at all, and `Store.ReservationOnlineIsActive`, reservations open on the site, in place of `EcommerceReservationIsActive`, also on `StoreRequest`.
- A discount has `Level`, `Line` or `Subtotal` from `DiscountLevel`, its `Amount` in cents and `ExternalCouponCode`, in place of `Type`, `Value`, `Index` and `DiscountType`. The discounts of `CreatePaymentRequest` are `PaymentDiscountRequest`.
- `RefundMode` on `RefundPaymentRequest` and `RefundPaymentRequestTransaction`, in place of `AsCredit`: `RefundMode.Credit` credits the customer's wallet.

## 2.0.0 - 2026-10-01

Rewritten from the OpenAPI spec of the Voucherly API, as published on 2026-10-01. The upgrade from 1.x is described in [UPGRADE-2.0.md](https://github.com/voucherly/voucherly-dotnet-sdk/blob/main/UPGRADE-2.0.md).

- Every public operation of the API: 43 operations over companies, customers and their addresses, wallet and prepaid balance, payment methods, payments, receipts, terminals, stores, concept stores, store areas, payment gateways and the volumes report.
- `IVoucherlyClient`, with one service per tag, replaces `IVoucherlyApiService`. Every method is async, with a `CancellationToken`.
- `AddVoucherly` registers a typed `HttpClient` and returns its `IHttpClientBuilder`; without dependency injection, `new VoucherlyClient(options, httpClient)` takes your own client. The SDK never changes `BaseAddress` or `DefaultRequestHeaders`.
- A request sends only the properties assigned to it, an explicit `null` included. A request property that the API never accepts as `null` is not nullable.
- `PaymentMethods.ListAsync` pages like every other list: 10 PaymentMethods by default, up to 100 with `ListCustomerPaymentMethodParams.Length`.
- The fields the API deprecates are `[Obsolete]`: `PaymentLine.TotalAmount`, `TotalDiscountAmount` and `IsFood`.
- Responses accept fields and enum values that the SDK does not know yet: enums are `const string` values, and unknown fields go to `ExtensionData`.
- A date-time without an offset is read as UTC.
- Exceptions carry the HTTP status, the problem details and the raw body, with a subclass for each error status of the spec, and a `ConnectionException` for network errors and timeouts.
- `Voucherly-Wait-Time` is sent: 1.x prepared it and never passed it to the call.
- Platform keys, with the `MerchantId` and `Tenant` options.
- .NET 8 and .NET 10. The dependencies on `fbognini.Sdk` and `FastIDs.TypeId` are gone.

## 1.x

See the [releases on GitHub](https://github.com/voucherly/voucherly-dotnet-sdk/releases).
