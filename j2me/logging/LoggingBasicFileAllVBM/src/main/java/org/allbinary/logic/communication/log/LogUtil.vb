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
        Public Shared f_instance As LogUtil

        Shared Sub New()
            LogUtil.f_instance = New LogUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As LogUtil
        Return LogUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub putL(ByVal log_ As Log)
        Dim specialMessage As String = log_.getSpecialMessage()
        Dim anyType As Object = log_.getObject()
        Dim functionName As String = log_.getFunctionName()
        Dim exception As Object = log_.getThrowable()
        Me.put(specialMessage, anyType, functionName, exception)
        End Sub
    

        Public Overridable Overloads Sub putF(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String)
        FileLog.put(specialMessage, anyType, functionName)
        End Sub
    

        Public Overridable Overloads Sub putFS(ByVal specialMessage As String, ByVal className As String, ByVal functionName As String)
        FileLog.put(specialMessage, className, functionName)
        End Sub
    

        Public Overridable Overloads Sub put(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception As Object)
        FileLog.put(specialMessage, anyType, functionName, CType(exception, JThrowable))
        End Sub
    End Class

End Namespace

