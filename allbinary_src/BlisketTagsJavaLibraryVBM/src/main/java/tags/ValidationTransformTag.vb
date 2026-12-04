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

    Public Class ValidationTransformTag
        Inherits TransformTag
        Public f_logUtil As LogUtil
        Public f_xslFile As String
        Public f_logic As Boolean

        Private Sub jfields_ValidationTransformTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New(New ValidatedViewHelperFactory())
            Me.jfields_ValidationTransformTag()
        
        Me.f_logic = True
        End Sub
    

        Public Overridable Overloads Sub setXsl(ByVal value As String)
        Me.f_xslFile = value
        Me.setTemplateFile(Me.f_xslFile)
        End Sub
    

        Public Overridable Overloads Sub setLogic(ByVal logic As Boolean)
        Me.f_logic = logic
        End Sub
    

        Public Overloads Function isValid() As Boolean
        Try
            Dim helperClass As String = JR.getClass(Me.getHelper())
            Dim method_ As Method = helperClass.getMethod(Me.f_commonStrings.f_IS_VALID, Nothing)
            Dim result As Object = CObj(method_.invoke(Me.getHelper(), Nothing))
            Return JR.booleanValue(result)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function validationInfo() As String
        Try
            Dim addressHelperClass As String = JR.getClass(Me.getHelper())
            Dim method_ As Method = addressHelperClass.getMethod("validationInfo", Nothing)
            Dim result As String = CType(method_.invoke(Me.getHelper(), Nothing), String)
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "validationInfo()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                Dim request As HttpServletRequest = CType(Me.f_pageContext.getRequest(), HttpServletRequest)
                stringBuffer.append("ValidationViewTag Start For: ")
                stringBuffer.append(Me.getName())
                stringBuffer.append(("" & ChrW(10) & "View FIle: "))
                stringBuffer.append(Me.getObjectFile())
                stringBuffer.append(("" & ChrW(10) & "Request URI: "))
                stringBuffer.append(request.getRequestURI())
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            Me.setHelper()
            If Me.isValid() Then
                MyBase.doStartTag()
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("View File: ")
                    stringBuffer.append(Me.getObjectFile())
                    stringBuffer.append(("" & ChrW(10) & "Logic includes body if true="))
                    stringBuffer.appendboolean(Me.f_logic)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_tagStrings.f_DO_START_TAG)
                End If
                If Me.f_logic Then
                    Return ValidationTransformTag.f_EVAL_BODY_INCLUDE
                Else
                    Return ValidationTransformTag.f_SKIP_BODY
                End If
            Else
                Me.f_pageContext.getOut().print(Me.validationInfo())
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("View File: ")
                    stringBuffer.append(Me.getObjectFile())
                    stringBuffer.append(("" & ChrW(10) & "isValid()=false"))
                    stringBuffer.append(("" & ChrW(10) & "Logic skips body if true="))
                    stringBuffer.appendboolean(Me.f_logic)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_tagStrings.f_DO_START_TAG)
                End If
                If Me.f_logic Then
                    Return ValidationTransformTag.f_SKIP_BODY
                Else
                    Return ValidationTransformTag.f_EVAL_BODY_INCLUDE
                End If
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return ValidationTransformTag.f_SKIP_BODY
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return ValidationTransformTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function doEndTag() As Integer
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF("Tag Ended", Me, "doEndTag")
        End If
        Me.f_logic = True
        Return MyBase.doEndTag()
        End Function
    End Class

End Namespace

