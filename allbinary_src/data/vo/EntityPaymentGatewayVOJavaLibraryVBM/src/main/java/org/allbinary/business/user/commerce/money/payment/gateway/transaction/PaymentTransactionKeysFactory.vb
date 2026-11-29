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

    Public Class PaymentTransactionKeysFactory
        Public f_TRXTYPE As PaymentTransactionKeys
        Public f_TENDER As PaymentTransactionKeys
        Public f_ACCT As PaymentTransactionKeys
        Public f_EXPDATE As PaymentTransactionKeys
        Public f_AMT As PaymentTransactionKeys
        Public f_AUTHCODE As PaymentTransactionKeys
        Public f_MICR As PaymentTransactionKeys
        Public f_CHECKNUM As PaymentTransactionKeys
        Public f_NAME As PaymentTransactionKeys
        Public f_STREET As PaymentTransactionKeys
        Public f_CITY As PaymentTransactionKeys
        Public f_STATE As PaymentTransactionKeys
        Public f_ZIP As PaymentTransactionKeys
        Public f_DL As PaymentTransactionKeys
        Public f_EMAIL As PaymentTransactionKeys
        Public f_COMMENT1 As PaymentTransactionKeys
        Public f_COMMENT2 As PaymentTransactionKeys
        Public f_ORIGID As PaymentTransactionKeys
        Public f_PONUM As PaymentTransactionKeys
        Public f_DESC As PaymentTransactionKeys
        Public f_DESC1TO4 As PaymentTransactionKeys
        Public f_INVNUM As PaymentTransactionKeys
        Public f_SHIPTOZIP As PaymentTransactionKeys
        Public f_SWIPE As PaymentTransactionKeys
        Public f_TAXAMT As PaymentTransactionKeys
        Public f_COMMCARD As PaymentTransactionKeys
        Public f_DUTYAMT As PaymentTransactionKeys
        Public f_FRIEGHTAMT As PaymentTransactionKeys
        Public f_ORDERDATE As PaymentTransactionKeys
        Public f_TAXEXEMPT As PaymentTransactionKeys
        Public f_COUNTRYCODE As PaymentTransactionKeys
        Public f_CUSTCODE As PaymentTransactionKeys
        Public f_CVV2 As PaymentTransactionKeys
        Public f_ABA As PaymentTransactionKeys
        Public f_ACCTTYPE As PaymentTransactionKeys
        Public f_DISCOUNT As PaymentTransactionKeys
        Public f_FIRSTNAME As PaymentTransactionKeys
        Public f_LASTNAME As PaymentTransactionKeys
        Public f_SHIPFROMZIP As PaymentTransactionKeys
        Public f_PRENOTE As PaymentTransactionKeys
        Public f_CHKTYPE As PaymentTransactionKeys
        Public f_DOB As PaymentTransactionKeys
        Public f_PHONENUM As PaymentTransactionKeys
        Public f_SS As PaymentTransactionKeys
        Public f_COMPANYNAME As PaymentTransactionKeys
        Public f_COUNTRY As PaymentTransactionKeys
        Public f_FREIGHTAMT As PaymentTransactionKeys
        Public f_SHIPTOCITY As PaymentTransactionKeys
        Public f_SHIPTOFIRSTNAME As PaymentTransactionKeys
        Public f_SHIPTOLASTNAME As PaymentTransactionKeys
        Public f_SHIPTOSTATE As PaymentTransactionKeys
        Public f_SHIPTOSTREET As PaymentTransactionKeys
        Public f_SPECIAL1 As PaymentTransactionKeys
        Public f_SPECIAL2 As PaymentTransactionKeys
        Public f_SPECIAL3 As PaymentTransactionKeys
        Public f_PARTNER As PaymentTransactionKeys
        Public f_VENDOR As PaymentTransactionKeys
        Public f_USER As PaymentTransactionKeys
        Public f_PWD As PaymentTransactionKeys
        Public f_CHKNUM As PaymentTransactionKeys
        Public f_AVSADDR As PaymentTransactionKeys
        Public f_AVSZIP As PaymentTransactionKeys
        Public f_PNREF As PaymentTransactionKeys
        Public f_RESPMSG As PaymentTransactionKeys
        Public f_RESULT As PaymentTransactionKeys
        Public f_ORIGRESULT As PaymentTransactionKeys
        Public f_STATUS As PaymentTransactionKeys
        Public f_FRAUDCODE As PaymentTransactionKeys
        Public f_FRAUDMSG As PaymentTransactionKeys
        Public f_ERRCODE As PaymentTransactionKeys
        Public f_SCORE As PaymentTransactionKeys
        Public f_REASON1 As PaymentTransactionKeys
        Public f_REASON2 As PaymentTransactionKeys
        Public f_REASON3 As PaymentTransactionKeys
        Public f_EXCEPTION1 As PaymentTransactionKeys
        Public f_EXCEPTION2 As PaymentTransactionKeys
        Public f_EXCEPTION3 As PaymentTransactionKeys
        Public f_EXCEPTION4 As PaymentTransactionKeys
        Public f_EXCEPTION5 As PaymentTransactionKeys
        Public f_EXCEPTION6 As PaymentTransactionKeys
        Public f_EXCEPTION7 As PaymentTransactionKeys
        Public Shared f_instance As PaymentTransactionKeysFactory

        Shared Sub New()
            PaymentTransactionKeysFactory.f_instance = New PaymentTransactionKeysFactory()
        End Sub

        Public Sub New()
            Me.jfields_PaymentTransactionKeysFactory()
        End Sub

        Private Sub jfields_PaymentTransactionKeysFactory()
            Me.f_TRXTYPE = New PaymentTransactionKeys("TRXTYPE")
            Me.f_TENDER = New PaymentTransactionKeys("TENDER")
            Me.f_ACCT = New PaymentTransactionKeys("ACCT")
            Me.f_EXPDATE = New PaymentTransactionKeys("EXPDATE")
            Me.f_AMT = New PaymentTransactionKeys("AMT")
            Me.f_AUTHCODE = New PaymentTransactionKeys("AUTHCODE")
            Me.f_MICR = New PaymentTransactionKeys("MICR")
            Me.f_CHECKNUM = New PaymentTransactionKeys("CHECKNUM")
            Me.f_NAME = New PaymentTransactionKeys("NAME")
            Me.f_STREET = New PaymentTransactionKeys("STREET")
            Me.f_CITY = New PaymentTransactionKeys("CITY")
            Me.f_STATE = New PaymentTransactionKeys("STATE")
            Me.f_ZIP = New PaymentTransactionKeys("ZIP")
            Me.f_DL = New PaymentTransactionKeys("DL")
            Me.f_EMAIL = New PaymentTransactionKeys("EMAIL")
            Me.f_COMMENT1 = New PaymentTransactionKeys("COMMENT1")
            Me.f_COMMENT2 = New PaymentTransactionKeys("COMMENT2")
            Me.f_ORIGID = New PaymentTransactionKeys("ORIGID")
            Me.f_PONUM = New PaymentTransactionKeys("PONUM")
            Me.f_DESC = New PaymentTransactionKeys("PaymentTransactionDESC")
            Me.f_DESC1TO4 = New PaymentTransactionKeys("DESC1TO4")
            Me.f_INVNUM = New PaymentTransactionKeys("INVNUM")
            Me.f_SHIPTOZIP = New PaymentTransactionKeys("SHIPTOZIP")
            Me.f_SWIPE = New PaymentTransactionKeys("SWIPE")
            Me.f_TAXAMT = New PaymentTransactionKeys("TAXAMT")
            Me.f_COMMCARD = New PaymentTransactionKeys("COMMCARD")
            Me.f_DUTYAMT = New PaymentTransactionKeys("DUTYAMT")
            Me.f_FRIEGHTAMT = New PaymentTransactionKeys("FRIEGHTAMT")
            Me.f_ORDERDATE = New PaymentTransactionKeys("ORDERDATE")
            Me.f_TAXEXEMPT = New PaymentTransactionKeys("TAXEXEMPT")
            Me.f_COUNTRYCODE = New PaymentTransactionKeys("COUNTRYCODE")
            Me.f_CUSTCODE = New PaymentTransactionKeys("CUSTCODE")
            Me.f_CVV2 = New PaymentTransactionKeys("CVV2")
            Me.f_ABA = New PaymentTransactionKeys("ABA")
            Me.f_ACCTTYPE = New PaymentTransactionKeys("ACCTTYPE")
            Me.f_DISCOUNT = New PaymentTransactionKeys("DISCOUNT")
            Me.f_FIRSTNAME = New PaymentTransactionKeys("FIRSTNAME")
            Me.f_LASTNAME = New PaymentTransactionKeys("LASNAME")
            Me.f_SHIPFROMZIP = New PaymentTransactionKeys("SHIPFROMZIP")
            Me.f_PRENOTE = New PaymentTransactionKeys("PRENOTE")
            Me.f_CHKTYPE = New PaymentTransactionKeys("CHKTYPE")
            Me.f_DOB = New PaymentTransactionKeys("DOB")
            Me.f_PHONENUM = New PaymentTransactionKeys("PHONENUM")
            Me.f_SS = New PaymentTransactionKeys("SS")
            Me.f_COMPANYNAME = New PaymentTransactionKeys("COMPANYNAME")
            Me.f_COUNTRY = New PaymentTransactionKeys("COUNTRY")
            Me.f_FREIGHTAMT = New PaymentTransactionKeys("FREIGHTAMT")
            Me.f_SHIPTOCITY = New PaymentTransactionKeys("SHIPTOCITY")
            Me.f_SHIPTOFIRSTNAME = New PaymentTransactionKeys("SHIPTOFIRSTNAME")
            Me.f_SHIPTOLASTNAME = New PaymentTransactionKeys("SHIPTOLASTNAME")
            Me.f_SHIPTOSTATE = New PaymentTransactionKeys("SHIPTOSTATE")
            Me.f_SHIPTOSTREET = New PaymentTransactionKeys("SHIPTOSTREET")
            Me.f_SPECIAL1 = New PaymentTransactionKeys("SPECIAL1")
            Me.f_SPECIAL2 = New PaymentTransactionKeys("SPECIAL2")
            Me.f_SPECIAL3 = New PaymentTransactionKeys("SPECIAL3")
            Me.f_PARTNER = New PaymentTransactionKeys("PARTNER")
            Me.f_VENDOR = New PaymentTransactionKeys("VENDOR")
            Me.f_USER = New PaymentTransactionKeys("USER")
            Me.f_PWD = New PaymentTransactionKeys("PWD")
            Me.f_CHKNUM = New PaymentTransactionKeys("CHKNUM")
            Me.f_AVSADDR = New PaymentTransactionKeys("AVSADDR")
            Me.f_AVSZIP = New PaymentTransactionKeys("AVSZIP")
            Me.f_PNREF = New PaymentTransactionKeys("PNREF")
            Me.f_RESPMSG = New PaymentTransactionKeys("RESPMSG")
            Me.f_RESULT = New PaymentTransactionKeys("RESULT")
            Me.f_ORIGRESULT = New PaymentTransactionKeys("ORIGRESULT")
            Me.f_STATUS = New PaymentTransactionKeys("STATUS")
            Me.f_FRAUDCODE = New PaymentTransactionKeys("FRAUDCODE")
            Me.f_FRAUDMSG = New PaymentTransactionKeys("FRAUDMSG")
            Me.f_ERRCODE = New PaymentTransactionKeys("ERRCODE")
            Me.f_SCORE = New PaymentTransactionKeys("SCORE")
            Me.f_REASON1 = New PaymentTransactionKeys("REASON1")
            Me.f_REASON2 = New PaymentTransactionKeys("REASON2")
            Me.f_REASON3 = New PaymentTransactionKeys("REASON3")
            Me.f_EXCEPTION1 = New PaymentTransactionKeys("EXCEPTION1")
            Me.f_EXCEPTION2 = New PaymentTransactionKeys("EXCEPTION2")
            Me.f_EXCEPTION3 = New PaymentTransactionKeys("EXCEPTION3")
            Me.f_EXCEPTION4 = New PaymentTransactionKeys("EXCEPTION4")
            Me.f_EXCEPTION5 = New PaymentTransactionKeys("EXCEPTION5")
            Me.f_EXCEPTION6 = New PaymentTransactionKeys("EXCEPTION6")
            Me.f_EXCEPTION7 = New PaymentTransactionKeys("EXCEPTION7")
        End Sub
    

        Public Shared Overloads Function getInstance() As PaymentTransactionKeysFactory
        Return PaymentTransactionKeysFactory.f_instance
        End Function
    End Class

End Namespace

