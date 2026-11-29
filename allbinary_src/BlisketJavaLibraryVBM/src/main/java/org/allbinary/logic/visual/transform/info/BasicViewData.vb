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

    Public Class BasicViewData
        Public f_GENERICDIR As String
        Public f_USERDIR As String
        Public f_ADDRESSDIR As String
        Public f_BILLINGADDRESSDIR As String
        Public f_SHIPPINGADDRESSDIR As String
        Public f_COMMERCEDIR As String
        Public f_INVENTORYDIR As String
        Public f_BASKETDIR As String
        Public f_ITEMDIR As String
        Public f_MONEYDIR As String
        Public f_SHIPPINGDIR As String
        Public f_ORDERDIR As String
        Public f_ORDEREMAILDIR As String
        Public f_ORDERHISTORYDIR As String
        Public f_ORDERREVIEWDIR As String
        Public f_PAYMENTDIR As String
        Public f_GENERATIONDIR As String
        Public f_PRODUCTSDIR As String
        Public f_IGNOREXMLXSL As String
        Public f_REVIEWORDERVIEWXSL As String
        Public f_ORDERVIEWXSL As String
        Public f_INVENTORYXSL As String
        Public f_BASKETXSL As String
        Public f_CHECKOUTBASKETXSL As String
        Public f_MINIBASKETXSL As String
        Public f_BILLINGADDRESSCHANGEFORMXSL As String
        Public f_BILLINGADDRESSINPUTFORMXSL As String
        Public f_BILLINGADDRESSVIEWXSL As String
        Public f_SHIPPINGADDRESSCHANGEFORMXSL As String
        Public f_SHIPPINGADDRESSINPUTFORMXSL As String
        Public f_SHIPPINGADDRESSVIEWXSL As String
        Public f_NEWTAXADDRESSXSL As String
        Public f_EDITTAXADDRESSXSL As String
        Public f_SHIPPINGMETHODSXSL As String
        Public f_ORDERCUSTOMEREMAILVIEWXSL As String
        Public f_ORDERMANAGEREMAILVIEWXSL As String
        Public f_EDITCUSTOMERXSL As String
        Public f_ORDERHISTORYXSL As String
        Public f_PAYMENTVIEWXSL As String
        Public f_SUMMARYXSL As String
        Public f_PAYMENTGATEWAYOPTIONSXSL As String
        Public f_MAKEPAYMENTVIEWXSL As String
        Public Shared f_instance As BasicViewData

        Shared Sub New()
            BasicViewData.f_instance = New BasicViewData()
        End Sub

        Private Sub jfields_BasicViewData()
            Me.f_GENERICDIR = "generic/"
            Me.f_USERDIR = JR.str(Me.f_GENERICDIR) & "user/"
            Me.f_ADDRESSDIR = JR.str(Me.f_USERDIR) & "address/"
            Me.f_BILLINGADDRESSDIR = JR.str(Me.f_ADDRESSDIR) & "billing/"
            Me.f_SHIPPINGADDRESSDIR = JR.str(Me.f_ADDRESSDIR) & "shipping/"
            Me.f_COMMERCEDIR = JR.str(Me.f_USERDIR) & "commerce/"
            Me.f_INVENTORYDIR = JR.str(Me.f_COMMERCEDIR) & "inventory/"
            Me.f_BASKETDIR = JR.str(Me.f_INVENTORYDIR) & "basket/"
            Me.f_ITEMDIR = JR.str(Me.f_INVENTORYDIR) & "item/"
            Me.f_MONEYDIR = JR.str(Me.f_COMMERCEDIR) & "money/"
            Me.f_SHIPPINGDIR = JR.str(Me.f_COMMERCEDIR) & "shipping/"
            Me.f_ORDERDIR = JR.str(Me.f_INVENTORYDIR) & "order/"
            Me.f_ORDEREMAILDIR = JR.str(Me.f_ORDERDIR) & "email/"
            Me.f_ORDERHISTORYDIR = JR.str(Me.f_ORDERDIR) & "history/"
            Me.f_ORDERREVIEWDIR = JR.str(Me.f_ORDERDIR) & "review/"
            Me.f_PAYMENTDIR = JR.str(Me.f_MONEYDIR) & "payment/"
            Me.f_GENERATIONDIR = JR.str(Me.f_GENERICDIR) & "generation/"
            Me.f_PRODUCTSDIR = JR.str(Me.f_GENERICDIR) & "products/"
            Me.f_IGNOREXMLXSL = JR.str(Me.f_GENERICDIR) & "ignoreXmlView.xsl"
            Me.f_REVIEWORDERVIEWXSL = JR.str(Me.f_ORDERREVIEWDIR) & "reviewOrderView.xsl"
            Me.f_ORDERVIEWXSL = Me.f_REVIEWORDERVIEWXSL
            Me.f_INVENTORYXSL = JR.str(Me.f_INVENTORYDIR) & "inventory.xsl"
            Me.f_BASKETXSL = JR.str(Me.f_BASKETDIR) & "basket.xsl"
            Me.f_CHECKOUTBASKETXSL = JR.str(Me.f_BASKETDIR) & "staticBasket.xsl"
            Me.f_MINIBASKETXSL = JR.str(Me.f_BASKETDIR) & "miniBasket.xsl"
            Me.f_BILLINGADDRESSCHANGEFORMXSL = JR.str(Me.f_BILLINGADDRESSDIR) & "billingAddressChangeForm.xsl"
            Me.f_BILLINGADDRESSINPUTFORMXSL = JR.str(Me.f_BILLINGADDRESSDIR) & "billingAddressInputForm.xsl"
            Me.f_BILLINGADDRESSVIEWXSL = JR.str(Me.f_BILLINGADDRESSDIR) & "billingAddressView.xsl"
            Me.f_SHIPPINGADDRESSCHANGEFORMXSL = JR.str(Me.f_SHIPPINGADDRESSDIR) & "shippingAddressChangeForm.xsl"
            Me.f_SHIPPINGADDRESSINPUTFORMXSL = JR.str(Me.f_SHIPPINGADDRESSDIR) & "shippingAddressInputForm.xsl"
            Me.f_SHIPPINGADDRESSVIEWXSL = JR.str(Me.f_SHIPPINGADDRESSDIR) & "shippingAddressView.xsl"
            Me.f_NEWTAXADDRESSXSL = JR.str(Me.f_SHIPPINGADDRESSDIR) & "newTaxAddressView.xsl"
            Me.f_EDITTAXADDRESSXSL = JR.str(Me.f_SHIPPINGADDRESSDIR) & "editTaxAddressView.xsl"
            Me.f_SHIPPINGMETHODSXSL = JR.str(Me.f_SHIPPINGDIR) & "shippingMethods.xsl"
            Me.f_ORDERCUSTOMEREMAILVIEWXSL = JR.str(Me.f_ORDEREMAILDIR) & "orderCustomerEmailView.xsl"
            Me.f_ORDERMANAGEREMAILVIEWXSL = JR.str(Me.f_ORDEREMAILDIR) & "orderManagerEmailView.xsl"
            Me.f_EDITCUSTOMERXSL = JR.str(Me.f_USERDIR) & "editCustomerInputForm.xsl"
            Me.f_ORDERHISTORYXSL = JR.str(Me.f_ORDERHISTORYDIR) & "orderHistory.xsl"
            Me.f_PAYMENTVIEWXSL = JR.str(Me.f_PAYMENTDIR) & "paymentView.xsl"
            Me.f_SUMMARYXSL = JR.str(Me.f_ITEMDIR) & "summary/summary.xsl"
            Me.f_PAYMENTGATEWAYOPTIONSXSL = JR.str(Me.f_PAYMENTDIR) & "paymentGatewayOptions.xsl"
            Me.f_MAKEPAYMENTVIEWXSL = JR.str(Me.f_PAYMENTDIR) & "invoice/" & "makePayment.xsl"
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicViewData
        Return BasicViewData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_BasicViewData()
        End Sub
    End Class

End Namespace

