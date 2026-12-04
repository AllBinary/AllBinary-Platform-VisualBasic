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

    Public Class MultipartRequestParamForwardTag
        Inherits CustomTagSupport
        Public f_page As String
        Public f_command As String
        Public f_paramVector As BasicArrayList

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub setPage(ByVal page As String)
        Me.f_page = page
        End Sub
    

        Public Overridable Overloads Sub setCommand(ByVal command As String)
        Me.f_command = command
        End Sub
    

        Public Overridable Overloads Sub setParamVector(ByVal paramVector As BasicArrayList)
        Me.f_paramVector = paramVector
        End Sub
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            Dim parentTag As HelperTag = CType(Me.getParent(), HelperTag)
            ParentInventoryTagHelper.getInstance().isValid(Me, parentTag)
            Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
            hashMap.put(AbTagData.f_PARENT, parentTag)
            Dim multipartRequestParamForwardHelper_ As MultipartRequestParamForwardHelper = New MultipartRequestParamForwardHelper(parentTag, Me.f_page, Me.f_command, Me.f_paramVector, Me.f_pageContext)
            multipartRequestParamForwardHelper_.forward()
            Return Tag.f_SKIP_BODY
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return Tag.f_SKIP_BODY
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return Tag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

