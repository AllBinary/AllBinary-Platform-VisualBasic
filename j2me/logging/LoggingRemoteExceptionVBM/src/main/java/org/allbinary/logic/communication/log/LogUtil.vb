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

    Public Class LogUtil
        Public f_MESSAGE As String
        Public f_isFirstException As Boolean
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_stringBuffer As StringMaker
        Public Shared f_instance As LogUtil

        Shared Sub New()
            LogUtil.f_instance = New LogUtil()
        End Sub

        Private Sub jfields_LogUtil()
            Me.f_MESSAGE = "message"
            Me.f_isFirstException = True
            Me.f_timeDelayHelper = New TimeDelayHelper(200000)
            Me.f_stringBuffer = New StringMaker()
        End Sub
    

        Public Shared Overloads Function getInstance() As LogUtil
        Return LogUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LogUtil()
        End Sub
    

        Public Overridable Overloads Sub putL(ByVal log_ As Log)
        If log_ Is Nothing Then
            Return
        End If
        Dim specialMessage As String = log_.getSpecialMessage()
        Dim anyType As Object = log_.getObject()
        Dim functionName As String = log_.getFunctionName()
        Dim exception_ As Object = log_.getThrowable()
        Me.put(specialMessage, anyType, functionName, exception_)
        End Sub
    

        Public Overridable Overloads Sub putF(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String)
        End Sub
    

        Public Overridable Overloads Sub putFS(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String)
        End Sub
    

        Public Overridable Overloads Sub put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception_ As Object)
        If exception_ IsNot Nothing Then
            If JString.compareTo(JR.getClass(exception_), "XmlRpcException") = 0 Then
                Return
            End If
            If JString.compareTo(JR.getClass(exception_), "IOException") = 0 Then
                Return
            End If
            If Me.f_isFirstException OrElse Me.f_timeDelayHelper.isTimeTNT() Then
                Dim className As String = CommonStrings.getInstance().f_EMPTY
                Me.f_isFirstException = False
                If (anyType IsNot Nothing) AndAlso (JR.getClass(anyType) IsNot Nothing) Then
                    className = JString.newString(JR.getClass(anyType))
                End If
                Dim message As String = LogFormatUtil.getInstance().[get](className, functionName, specialMessage, exception_)
                Try
                    JSystem.f_out.println("Eeeek")
                    If Me.f_abeClientInformation Is Nothing Then
                        Throw JR.toThrow(New JRuntimeException())
                    End If
                    Dim hashtable_ As ABHashtable = Me.f_abeClientInformation.toHashtable()
                    Me.f_stringBuffer.delete(0, Me.f_stringBuffer.length())
                    Me.f_stringBuffer.append(message)
                    Me.f_stringBuffer.append(CommonSeps.getInstance().f_SPACE)
                    Me.f_stringBuffer.append(SpecialMessageUtil.getInstance().[get]())
                    hashtable_.put(Me.f_MESSAGE, JR.toString(Me.f_stringBuffer))
                    Call New XmlRpcRemoteLogClient(Me.f_abeClientInformation).[get](hashtable_)
                Catch jex1 As System.Exception
                    Dim jt1 As Object = JR.throwable(jex1)
                    If TypeOf jt1 Is JThrowable Then
                        Dim e As JThrowable = jt1
                    JSystem.f_out.println("Exception")
                    e.printStackTrace()
                    Else
                        Throw
                    End If
                End Try
            End If
        End If
        End Sub
    End Class

End Namespace

