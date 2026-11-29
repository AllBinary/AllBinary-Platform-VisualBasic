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

    Public Class RaceTrackGeographicMapCellType
        Inherits GeographicMapCellType
        Public f_name As String
        Public f_travelCost As Integer
    

        Public Sub New(ByVal name As String, ByVal type As Integer, ByVal travelCost As Integer, ByVal reset As Integer)
            MyBase.New(type, reset)
        
        Me.f_name = name
        Me.f_travelCost = travelCost
        End Sub
    

        Public Overridable Overloads Function getTravelCost() As Integer
        Return Me.f_travelCost
        End Function
    End Class

End Namespace

