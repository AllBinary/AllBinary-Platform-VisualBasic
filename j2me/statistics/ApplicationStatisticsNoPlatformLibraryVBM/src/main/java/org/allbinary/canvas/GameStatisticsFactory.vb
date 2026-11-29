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

    Public Class GameStatisticsFactory
        Inherits BaseGameStatistics
        Public Shared f_instance As GameStatisticsFactory

        Shared Sub New()
            GameStatisticsFactory.f_instance = New GameStatisticsFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameStatisticsFactory
        Return GameStatisticsFactory.f_instance
        End Function
    

        Public Overloads Overrides Sub add(ByVal [string] As String)
        End Sub
    

        Public Overrides Function ToString() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

