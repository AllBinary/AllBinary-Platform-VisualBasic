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

    Public Class Scoreable
        Implements ScoreableInterface
        Public f_points As Integer
        Public Shared f_ID As Object

        Shared Sub New()
            Scoreable.f_ID = SmallIntegerSingletonFactory.getInstance().getAt(3)
        End Sub
    

        Public Sub New(ByVal points As Integer)
        Me.f_points = points
        End Sub
    

        Public Overridable Overloads Sub addPoints(ByVal points As Integer)
        Me.f_points = Me.f_points + points
        End Sub
    

        Public Overridable Overloads Sub removePoints(ByVal points As Integer)
        Me.f_points = Me.f_points - points
        End Sub
    

        Public Overridable Overloads Sub setPoints(ByVal points As Integer)
        Me.f_points = points
        End Sub
    

        Public Overridable Overloads Function getPoints() As Integer
        Return Me.f_points
        End Function

        Private Function jimpl_ScoreableInterface_getPoints_1() As Integer Implements ScoreableInterface.getPoints
            Return Me.getPoints()
        End Function

        Private Sub jimpl_ScoreableInterface_addPoints_2(ByVal jp0 As Integer) Implements ScoreableInterface.addPoints
            Me.addPoints(jp0)
        End Sub

        Private Sub jimpl_ScoreableInterface_removePoints_3(ByVal jp0 As Integer) Implements ScoreableInterface.removePoints
            Me.removePoints(jp0)
        End Sub
    End Class

End Namespace

