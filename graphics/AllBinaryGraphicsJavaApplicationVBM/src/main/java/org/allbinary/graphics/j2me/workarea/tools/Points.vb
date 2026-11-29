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

    Public Class Points
        Implements PointsInterface
        Public f_pointVector As BasicArrayList
    

        Public Sub New()
        Me.f_pointVector = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.f_pointVector.clear()
        End Sub
    

        Public Overridable Overloads Function getPoints() As BasicArrayList
        Return Me.f_pointVector
        End Function
    

        Public Overridable Overloads Sub addPoints(ByVal vector As BasicArrayList)
        Me.f_pointVector.addAll2(vector)
        End Sub
    

        Public Overridable Overloads Function isValid() As Boolean
        If Me.f_pointVector.size() > 1 Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function getSize() As Integer
        Return Me.f_pointVector.size()
        End Function

        Private Function jimpl_PointsInterface_getPoints_1() As BasicArrayList Implements PointsInterface.getPoints
            Return Me.getPoints()
        End Function

        Private Sub jimpl_PointsInterface_addPoints_2(ByVal jp0 As BasicArrayList) Implements PointsInterface.addPoints
            Me.addPoints(jp0)
        End Sub
    End Class

End Namespace

