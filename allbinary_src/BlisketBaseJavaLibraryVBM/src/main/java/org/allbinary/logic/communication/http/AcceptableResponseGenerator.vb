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

    Public Class AcceptableResponseGenerator
        Public f_logUtil As LogUtil
        Public Shared f_instance As AcceptableResponseGenerator

        Shared Sub New()
            AcceptableResponseGenerator.f_instance = New AcceptableResponseGenerator()
        End Sub

        Private Sub jfields_AcceptableResponseGenerator()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AcceptableResponseGenerator
        Return AcceptableResponseGenerator.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AcceptableResponseGenerator()
        End Sub
    

        Public Overridable Overloads Function [get](ByVal httpServletRequest As HttpServletRequest) As String
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Dim acceptableResponseUtil_ As AcceptableResponseUtil = AcceptableResponseUtil.getInstance()
            Dim acceptable As String = httpServletRequest.getHeader("accept")
            Dim result As String = acceptableResponseUtil_.getTagName(0)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTP) Then
                Me.f_logUtil.putF("Request Type: " & JR.str(acceptable), Me, commonStrings_.f_GET)
            End If
            If acceptable IsNot Nothing Then
                Dim size As Integer = acceptableResponseUtil_.size()
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    If JString.compareTo(acceptable, acceptableResponseUtil_.[get](index)) = 0 Then
                        result = acceptableResponseUtil_.getTagName(index)
                    End If
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTP) Then
                Me.f_logUtil.putF("Response Type: " & JR.str(result), Me, commonStrings_.f_GET)
            End If
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPERROR) Then
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

