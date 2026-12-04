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

    Public Class LogFormatUtil
        Public Shared f_instance As LogFormatUtil

        Shared Sub New()
            LogFormatUtil.f_instance = New LogFormatUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As LogFormatUtil
        Return LogFormatUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function [get](ByVal className As String, ByVal functionName As String, ByVal specialMessage As String, ByVal exception_ As Object) As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getS(ByVal className As String, ByVal functionName As String, ByVal specialMessage As String) As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getO(ByVal exception_ As Object) As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

