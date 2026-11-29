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

    Public Class CustomLoaderTag
        Inherits CustomTagSupport
        Public f_logUtil As LogUtil
        Public f_command As String
        Public f_webappPath As String
        Public f_propertiesHashMap As HashMap

        Private Sub jfields_CustomLoaderTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_CustomLoaderTag()
        End Sub
    

        Public Overridable Overloads Sub setCommand(ByVal command As String)
        Me.f_command = command
        End Sub
    

        Public Overridable Overloads Sub setWebappPath(ByVal value As String)
        Me.f_webappPath = value
        End Sub
    

        Public Overloads Sub setCustomLoaderWebappPath()
        Try
            Dim anyType As Object = New CustomLoaderHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim methodParams As String() = New String() {JR.getClass(Me.f_webappPath)}
            Dim methodArgs As Object() = New Object() {Me.f_webappPath}
            Dim setMethod As Method = helperClass.getMethod("setWebappPath", methodParams)
            setMethod.invoke(anyType, methodArgs)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setCustomLoaderWebappPath()", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            If Me.f_command IsNot Nothing Then
                Me.f_propertiesHashMap = StdUtil.getInstance().createHashMap()
                If JString.compareTo(Me.f_command, GLOBALS2.f_SET) = 0 Then
                    Me.setCustomLoaderWebappPath()
                End If
            End If
            Return CustomLoaderTag.f_SKIP_BODY
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return CustomLoaderTag.f_SKIP_BODY
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return CustomLoaderTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

