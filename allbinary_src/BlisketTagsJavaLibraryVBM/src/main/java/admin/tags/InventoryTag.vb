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

    Public Class InventoryTag
        Inherits TableTag
        Public f_storeName As String
    

        Public Sub New()
            MyBase.New()
        
        Me.setTagHelperFactory(New InventoryHelperFactory())
        Me.setTagRequestHelperFactory(New InventoryRequestHelperFactory())
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        Me.f_storeName = value
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.isEnabled() Then
                If Me.getCommand() IsNot Nothing Then
                    If (((JString.compareTo(Me.getCommand(), GLOBALS2.f_BACKUP) <> 0) AndAlso (JString.compareTo(Me.getCommand(), GLOBALS2.f_RESTORE) <> 0)) AndAlso (JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_CREATE) <> 0)) AndAlso (JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DROP) <> 0) Then
                        Dim parentTag As Tag = Me.getParent()
                        ParentInventoryTagHelper.getInstance().isValid(Me, parentTag)
                        Me.getPropertiesHashMap().put(AbTagData.f_PARENT, parentTag)
                        Me.getPropertiesHashMap().put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
                    End If
                    Return MyBase.doStartTag()
                End If
            End If
            Return InventoryTag.f_SKIP_BODY
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return InventoryTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

