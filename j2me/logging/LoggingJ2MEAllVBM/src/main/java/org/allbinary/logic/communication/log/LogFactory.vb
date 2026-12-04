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

    Public Class LogFactory

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstanceD() As Log
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim nullUtil_ As NullUtil = NullUtil.getInstance()
        Return New Log(stringUtil_.f_EMPTY_STRING, nullUtil_.f_NULL_OBJECT, stringUtil_.f_EMPTY_STRING, nullUtil_.f_NULL_OBJECT)
        End Function
    

        Public Shared Overloads Function getInstanceNoF(ByVal specialMessage As String, ByVal anyType As Object, ByVal exception As Object) As Log
        Return New Log(specialMessage, anyType, StringUtil.getInstance().f_EMPTY_STRING, exception)
        End Function
    

        Public Shared Overloads Function getInstance(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String, ByVal exception As Object) As Log
        Return New Log(specialMessage, anyType, functionName, exception)
        End Function
    

        Public Shared Overloads Function getInstanceF(ByVal specialMessage As String, ByVal anyType As Object, ByVal functionName As String) As Log
        Dim nullUtil_ As NullUtil = NullUtil.getInstance()
        Return New Log(specialMessage, anyType, functionName, nullUtil_.f_NULL_OBJECT)
        End Function
    End Class

End Namespace

