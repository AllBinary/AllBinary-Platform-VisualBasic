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

    Public Class ImmutableBasicArrayList
        Inherits BasicArrayListS
        Public f_name As String
    

        Public Sub New(ByVal name As String, ByVal size As Integer)
            MyBase.New(size)
        
        Me.f_name = name
        End Sub
    

        Public Overloads Overrides Function add(ByVal e As Object) As Boolean
        ForcedLogUtil.log(Me.f_name, Me)
        Return True
        End Function
    

        Public Overloads Overrides Sub addAt(ByVal index As Integer, ByVal element As Object)
        ForcedLogUtil.log(Me.f_name, Me)
        End Sub
    

        Public Overrides Function ToString() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

