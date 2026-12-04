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

    Public Class ShippingTag
        Inherits CustomTagSupport
        Public f_logUtil As LogUtil
        Public f_command As String
        Public f_storeName As String
        Public f_propertiesHashMap As HashMap

        Private Sub jfields_ShippingTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ShippingTag()
        End Sub
    

        Public Overridable Overloads Sub setCommand(ByVal command As String)
        Me.f_command = command
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        Me.f_storeName = value
        End Sub
    

        Public Overloads Function setShippingType() As String
        Try
            Dim anyType As Object = New ShippingHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("setShippingType", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to view Shipping Type"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setShippingType()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            If Me.f_command IsNot Nothing Then
                Me.f_propertiesHashMap = StdUtil.getInstance().createHashMap()
                Me.f_propertiesHashMap.put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
                If JString.compareTo(Me.f_command, GLOBALS2.f_SETSHIPPINGTYPE) = 0 Then
                    Me.setShippingType()
                End If
            End If
            Return ShippingTag.f_SKIP_BODY
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return ShippingTag.f_SKIP_BODY
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return ShippingTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

