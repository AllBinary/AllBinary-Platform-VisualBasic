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

    Public Class ForcedLogUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub log(ByVal message As String, ByVal anyType As Object)
        Try
            Throw JR.toThrow(New JException(message))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putOE(CommonStrings.getInstance().f_EXCEPTION, anyType, "log", e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

