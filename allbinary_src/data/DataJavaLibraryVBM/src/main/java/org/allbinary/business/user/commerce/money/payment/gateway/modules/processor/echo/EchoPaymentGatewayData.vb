' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class EchoPaymentGatewayData
        Public Shared f_TRANSACTION_TYPE As String
        Public Shared f_MERCHANT_ECHO_ID As String
        Public Shared f_ORDER_TYPE As String
        Public Shared f_MERCHANT_PIN As String
        Public Shared f_ISP_ECHO_ID As String
        Public Shared f_ISP_PIN As String
        Public Shared f_BILLING_IP_ADDRESS As String
        Public Shared f_MERCHANT_EMAIL As String
        Public Shared f_AUTHORIZATION As String
        Public Shared f_BILLING_PREFIX As String
        Public Shared f_BILLING_NAME As String
        Public Shared f_BILLING_FIRST_NAME As String
        Public Shared f_BILLING_LAST_NAME As String
        Public Shared f_BILLING_COMPANY_NAME As String
        Public Shared f_BILLING_ADDRESS1 As String
        Public Shared f_BILLING_ADDRESS2 As String
        Public Shared f_BILLING_CITY As String
        Public Shared f_BILLING_STATE As String
        Public Shared f_BILLING_ZIP As String
        Public Shared f_BILLING_COUNTRY As String
        Public Shared f_BILLING_PHONE As String
        Public Shared f_BILLING_FAX As String
        Public Shared f_BILLING_EMAIL As String
        Public Shared f_CC_NUMBER As String
        Public Shared f_CCEXP_MONTH As String
        Public Shared f_CCEXP_YEAR As String
        Public Shared f_CNP_RECURRING As String
        Public Shared f_cnp_security As String
        Public Shared f_COUNTER As String
        Public Shared f_DEBUG As String
        Public Shared f_EC_ACCOUNT As String
        Public Shared f_EC_ACCOUNT_TYPE As String
        Public Shared f_EC_ADDRESS1 As String
        Public Shared f_EC_ADDRESS2 As String
        Public Shared f_EC_BANK_NAME As String
        Public Shared f_EC_CITY As String
        Public Shared f_EC_EMAIL As String
        Public Shared f_EC_FIRST_NAME As String
        Public Shared f_EC_ID_COUNTRY As String
        Public Shared f_EC_ID_EXP_MM As String
        Public Shared f_EC_ID_EXP_DD As String
        Public Shared f_EC_ID_EXP_YY As String
        Public Shared f_EC_ID_NUMBER As String
        Public Shared f_EC_ID_STATE As String
        Public Shared f_EC_ID_TYPE As String
        Public Shared f_EC_LAST_NAME As String
        Public Shared f_EC_BUSINESS_NAME As String
        Public Shared f_EC_LICENSE_NUMBER As String
        Public Shared f_EC_LICENSE_STATE As String
        Public Shared f_EC_MERCHANT_REF As String
        Public Shared f_EC_NBDS_CODE As String
        Public Shared f_EC_OTHER_NAME As String
        Public Shared f_EC_PAYEE As String
        Public Shared f_EC_PAYMENT_TYPE As String
        Public Shared f_EC_RT As String
        Public Shared f_EC_SERIAL_NUMBER As String
        Public Shared f_EC_STATE As String
        Public Shared f_EC_TRANSACTION_DT As String
        Public Shared f_EC_ZIP As String
        Public Shared f_GRAND_TOTAL As String
        Public Shared f_MERCHANT_TRACE_NBR As String
        Public Shared f_ORDER_NUMBER As String
        Public Shared f_ORIGINAL_AMOUNT As String
        Public Shared f_ORIGINAL_TRANDATE_MM As String
        Public Shared f_ORIGINAL_TRANDATE_DD As String
        Public Shared f_ORIGINAL_TRANDATE_YYYY As String
        Public Shared f_ORIGINAL_REFERENCE As String
        Public Shared f_PRODUCT_DESCRIPTION As String
        Public Shared f_PURCHASE_ORDER_NUMBER As String
        Public Shared f_SALES_TAX As String

        Shared Sub New()
            EchoPaymentGatewayData.f_TRANSACTION_TYPE = "transaction_type"
            EchoPaymentGatewayData.f_MERCHANT_ECHO_ID = "merchant_echo_id"
            EchoPaymentGatewayData.f_ORDER_TYPE = "order_type"
            EchoPaymentGatewayData.f_MERCHANT_PIN = "merchant_pin"
            EchoPaymentGatewayData.f_ISP_ECHO_ID = "isp_echo_id"
            EchoPaymentGatewayData.f_ISP_PIN = "isp_pin"
            EchoPaymentGatewayData.f_BILLING_IP_ADDRESS = "billing_ip_address"
            EchoPaymentGatewayData.f_MERCHANT_EMAIL = "merchant_email"
            EchoPaymentGatewayData.f_AUTHORIZATION = "authorization"
            EchoPaymentGatewayData.f_BILLING_PREFIX = "billing_prefix"
            EchoPaymentGatewayData.f_BILLING_NAME = "billing_name"
            EchoPaymentGatewayData.f_BILLING_FIRST_NAME = "billing_first_name"
            EchoPaymentGatewayData.f_BILLING_LAST_NAME = "billing_last_name"
            EchoPaymentGatewayData.f_BILLING_COMPANY_NAME = "billing_company_name"
            EchoPaymentGatewayData.f_BILLING_ADDRESS1 = "billing_address1"
            EchoPaymentGatewayData.f_BILLING_ADDRESS2 = "billing_address2"
            EchoPaymentGatewayData.f_BILLING_CITY = "billing_city"
            EchoPaymentGatewayData.f_BILLING_STATE = "billing_state"
            EchoPaymentGatewayData.f_BILLING_ZIP = "billing_zip"
            EchoPaymentGatewayData.f_BILLING_COUNTRY = "billing_country"
            EchoPaymentGatewayData.f_BILLING_PHONE = "billing_phone"
            EchoPaymentGatewayData.f_BILLING_FAX = "billing_fax"
            EchoPaymentGatewayData.f_BILLING_EMAIL = "billing_email"
            EchoPaymentGatewayData.f_CC_NUMBER = "cc_number"
            EchoPaymentGatewayData.f_CCEXP_MONTH = "ccexp_month"
            EchoPaymentGatewayData.f_CCEXP_YEAR = "ccexp_year"
            EchoPaymentGatewayData.f_CNP_RECURRING = "cnp_recurring"
            EchoPaymentGatewayData.f_cnp_security = "cnp_security"
            EchoPaymentGatewayData.f_COUNTER = "counter"
            EchoPaymentGatewayData.f_DEBUG = "debug"
            EchoPaymentGatewayData.f_EC_ACCOUNT = "ec_account"
            EchoPaymentGatewayData.f_EC_ACCOUNT_TYPE = "ec_account_type"
            EchoPaymentGatewayData.f_EC_ADDRESS1 = "ec_address1"
            EchoPaymentGatewayData.f_EC_ADDRESS2 = "ec_address2"
            EchoPaymentGatewayData.f_EC_BANK_NAME = "ec_bank_name"
            EchoPaymentGatewayData.f_EC_CITY = "ec_city"
            EchoPaymentGatewayData.f_EC_EMAIL = "ec_email"
            EchoPaymentGatewayData.f_EC_FIRST_NAME = "ec_first_name"
            EchoPaymentGatewayData.f_EC_ID_COUNTRY = "ec_id_country"
            EchoPaymentGatewayData.f_EC_ID_EXP_MM = "ec_id_exp_mm"
            EchoPaymentGatewayData.f_EC_ID_EXP_DD = "ec_id_exp_dd"
            EchoPaymentGatewayData.f_EC_ID_EXP_YY = "ec_id_exp_yy"
            EchoPaymentGatewayData.f_EC_ID_NUMBER = "ec_id_number"
            EchoPaymentGatewayData.f_EC_ID_STATE = "ec_id_state"
            EchoPaymentGatewayData.f_EC_ID_TYPE = "ec_id_type"
            EchoPaymentGatewayData.f_EC_LAST_NAME = "ec_last_name"
            EchoPaymentGatewayData.f_EC_BUSINESS_NAME = "ec_BUSINESS_NAME"
            EchoPaymentGatewayData.f_EC_LICENSE_NUMBER = "ec_LICENSE_NUMBER"
            EchoPaymentGatewayData.f_EC_LICENSE_STATE = "ec_LICENSE_STATE"
            EchoPaymentGatewayData.f_EC_MERCHANT_REF = "ec_MERCHANT_REF"
            EchoPaymentGatewayData.f_EC_NBDS_CODE = "ec_NBDS_CODE"
            EchoPaymentGatewayData.f_EC_OTHER_NAME = "ec_other_name"
            EchoPaymentGatewayData.f_EC_PAYEE = "ec_payee"
            EchoPaymentGatewayData.f_EC_PAYMENT_TYPE = "ec_payment_type"
            EchoPaymentGatewayData.f_EC_RT = "ec_rt"
            EchoPaymentGatewayData.f_EC_SERIAL_NUMBER = "ec_serial_number"
            EchoPaymentGatewayData.f_EC_STATE = "ec_state"
            EchoPaymentGatewayData.f_EC_TRANSACTION_DT = "ec_transaction_dt"
            EchoPaymentGatewayData.f_EC_ZIP = "ec_zip"
            EchoPaymentGatewayData.f_GRAND_TOTAL = "grand_total"
            EchoPaymentGatewayData.f_MERCHANT_TRACE_NBR = "merchant_trace_nbr"
            EchoPaymentGatewayData.f_ORDER_NUMBER = "order_number"
            EchoPaymentGatewayData.f_ORIGINAL_AMOUNT = "original_amount"
            EchoPaymentGatewayData.f_ORIGINAL_TRANDATE_MM = "original_trandate_mm"
            EchoPaymentGatewayData.f_ORIGINAL_TRANDATE_DD = "original_trandate_dd"
            EchoPaymentGatewayData.f_ORIGINAL_TRANDATE_YYYY = "original_trandate_yyyy"
            EchoPaymentGatewayData.f_ORIGINAL_REFERENCE = "original_reference"
            EchoPaymentGatewayData.f_PRODUCT_DESCRIPTION = "product_description"
            EchoPaymentGatewayData.f_PURCHASE_ORDER_NUMBER = "purchase_order_number"
            EchoPaymentGatewayData.f_SALES_TAX = "sales_tax"
        End Sub
    

        Public Sub New()
        End Sub
    End Class

End Namespace

