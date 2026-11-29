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

    Public Class StoreFrontTag
        Inherits StoreValidationTransformTag
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.getCommand() IsNot Nothing Then
                If JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_INSERT) = 0 Then
                    Me.setName("Add Validation StoreFront View")
                    Me.setObjectFile("views.admin.storefront.AddValidationStoreFrontView")
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_VIEW) = 0 Then
                    Throw JR.toThrow(New JException("View not implemented"))
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_EDIT) = 0 Then
                    Me.setName("Edit Validation StoreFront View")
                    Me.setObjectFile("views.admin.storefront.EditValidationStoreFrontView")
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_UPDATE) = 0 Then
                    Me.setName("Update Validation StoreFront View")
                    Me.setObjectFile("views.admin.storefront.UpdateValidationStoreFrontView")
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DELETE_u6) = 0 Then
                    Me.setName("Delete Validation StoreFront View")
                    Me.setObjectFile("views.admin.storefront.DeleteValidationStoreFrontView")
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_BACKUP) = 0 Then
                    Throw JR.toThrow(New JException("View not implemented"))
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_RESTORE) = 0 Then
                    Throw JR.toThrow(New JException("View not implemented"))
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DROP) = 0 Then
                    Throw JR.toThrow(New JException("View not implemented"))
                ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_CREATE) = 0 Then
                    Throw JR.toThrow(New JException("View not implemented"))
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
            Return StoreFrontTag.f_SKIP_BODY
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return StoreFrontTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

