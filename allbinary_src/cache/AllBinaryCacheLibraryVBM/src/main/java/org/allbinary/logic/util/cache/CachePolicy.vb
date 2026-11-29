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

    Public Class CachePolicy
        Public f_name As String
        Public f_maxTime As Long
        Public f_maxSize As Long
    

        Public Sub New(ByVal name As String, ByVal maxTime As Long, ByVal maxSize As Long)
        Me.f_name = name
        Me.setMaxTime(maxTime)
        Me.setMaxSize(maxSize)
        End Sub
    

        Public Overridable Overloads Function getMaxTime() As Long
        Return Me.f_maxTime
        End Function
    

        Public Overridable Overloads Sub setMaxTime(ByVal maxTime As Long)
        Me.f_maxTime = maxTime
        End Sub
    

        Public Overridable Overloads Function getMaxSize() As Long
        Return Me.f_maxSize
        End Function
    

        Public Overridable Overloads Sub setMaxSize(ByVal maxSize As Long)
        Me.f_maxSize = maxSize
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

