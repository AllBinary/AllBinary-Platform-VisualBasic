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

    Public Class StoreFrontsTag
        Inherits TableTag
        Public f_logUtil As LogUtil

        Private Sub jfields_StoreFrontsTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_StoreFrontsTag()
        Me.setTagHelperFactory(New StoreFrontsHelperFactory())
        Me.setTagRequestHelperFactory(New StoreFrontsRequestHelperFactory())
        End Sub
    

        Public Overloads Function generateSelect() As String
        Try
            Dim anyType As Object = Me.getTagHelperFactoryInterface().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim method_ As Method = JR.getClass(anyType).getMethod("generateSelect", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to generate storefronts select"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generateSelect()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function install() As String
        Try
            Dim anyType As Object = Me.getTagRequestHelperFactoryInterface().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim method_ As Method = JR.getClass(anyType).getMethod("install", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            Throw JR.toThrow(e)
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to generate storefronts select"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generateSelect()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function sendStoreCreatedEmails() As String
        Try
            Dim anyType As Object = Me.getTagRequestHelperFactoryInterface().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim method_ As Method = JR.getClass(anyType).getMethod("sendStoreCreatedEmails", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            Throw JR.toThrow(e)
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to send email"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "sendStoreCreatedEmails()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.isEnabled() Then
                If Me.getCommand() IsNot Nothing Then
                    Dim storeFrontData_ As StoreFrontData = StoreFrontData.getInstance()
                    If JString.compareTo(Me.getCommand(), storeFrontData_.f_SELECT) = 0 Then
                        Me.f_pageContext.getOut().print(Me.generateSelect())
                    ElseIf JString.compareTo(Me.getCommand(), storeFrontData_.f_INSTALL) = 0 Then
                        Me.getPropertiesHashMap().put("current", Me.getCurrent())
                        Me.getPropertiesHashMap().put("total", Me.getTotal())
                        If Me.getCurrent().intValue() = Me.getTotal().intValue() Then
                            Return TagSupport.f_EVAL_BODY_INCLUDE
                        End If
                        Me.install()
                    ElseIf JString.compareTo(Me.getCommand(), storeFrontData_.f_INSTALL_COMPLETE) = 0 Then
                        Me.sendStoreCreatedEmails()
                    Else
                        Return MyBase.doStartTag()
                    End If
                End If
            End If
            Return StoreFrontsTag.f_SKIP_BODY
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is LicensingException Then
                Dim e As LicensingException = jt4
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return StoreFrontsTag.f_SKIP_BODY
            ElseIf TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return StoreFrontsTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

