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

    Public Class BillingAddressTag
        Inherits StoreValidationTransformTag
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.getCommand() IsNot Nothing Then
                If JString.compareTo(Me.getCommand(), GLOBALS2.f_VIEW) = 0 Then
                    Me.setName("Basic Billing Address View")
                    Me.setObjectFile("views.generic.address.billing.ValidationView")
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_EDIT) = 0 Then
                    Me.setName("Basic Billing Address View")
                    Me.setObjectFile("views.generic.address.billing.EditValidationView")
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_NEW) = 0 Then
                    Me.setName("Basic Billing Address View")
                    Me.setObjectFile("views.generic.address.billing.NewValidationView")
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_INSERT) = 0 Then
                    Me.setName("Basic Billing Address View")
                    Me.setObjectFile("views.generic.address.billing.AddValidationView")
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DELETE_u6) = 0 Then
                    Me.setName("Basic Billing Address View")
                    Me.setObjectFile("views.generic.address.billing.DeleteValidationView")
                ElseIf JString.compareTo(Me.getCommand(), BillingAddressData.f_SELECT) = 0 Then
                    Me.setName("Basic Billing Address View")
                    Me.setObjectFile("views.generic.address.billing.SelectValidationView")
                ElseIf JString.compareTo(Me.getCommand(), BillingAddressData.f_SETTOSHIPPINGADDRESS) = 0 Then
                    Me.setName("Basic Billing Address View")
                    Me.setObjectFile("views.generic.address.billing.SetValidationView")
                Else
                    Throw JR.toThrow(New JException("No Such View Command: " & JR.str(Me.getCommand())))
                End If
                Return MyBase.doStartTag()
            End If
            Throw JR.toThrow(New JException("Command Null"))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return BillingAddressTag.f_SKIP_BODY
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return BillingAddressTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

