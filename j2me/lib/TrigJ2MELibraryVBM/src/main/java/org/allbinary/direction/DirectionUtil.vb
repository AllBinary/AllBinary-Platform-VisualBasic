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

    Public Class DirectionUtil
        Public f_directionArray As Angle()
        Public f_directionArray2 As Angle()
        Public Shared f_instance As DirectionUtil

        Shared Sub New()
            DirectionUtil.f_instance = New DirectionUtil()
        End Sub

        Private Sub jfields_DirectionUtil()
            Me.f_directionArray = New Angle((10) - 1) {}
            Me.f_directionArray2 = New Angle((10) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As DirectionUtil
        Return DirectionUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_DirectionUtil()
        Dim angleFactory_ As AngleFactory = AngleFactory.getInstance()
        Dim directionFactory_ As DirectionFactory = DirectionFactory.getInstance()
        Me.f_directionArray(directionFactory_.f_LEFT.getValue()) = angleFactory_.f_LEFT
        Me.f_directionArray(directionFactory_.f_RIGHT.getValue()) = angleFactory_.f_RIGHT
        Me.f_directionArray(directionFactory_.f_UP.getValue()) = angleFactory_.f_UP
        Me.f_directionArray(directionFactory_.f_DOWN.getValue()) = angleFactory_.f_DOWN
        Me.f_directionArray2(directionFactory_.f_LEFT.getValue()) = angleFactory_.f_LEFT
        Me.f_directionArray2(directionFactory_.f_RIGHT.getValue()) = angleFactory_.f_RIGHT
        Me.f_directionArray2(directionFactory_.f_UP.getValue()) = angleFactory_.f_UP
        Me.f_directionArray2(directionFactory_.f_DOWN.getValue()) = angleFactory_.f_DOWN
        End Sub
    

        Public Overridable Overloads Function getAngle(ByVal direction_ As Direction) As Angle
        Return Me.f_directionArray2(direction_.getValue())
        End Function
    

        Public Overridable Overloads Function getFrameAngle(ByVal direction_ As Direction) As Angle
        Return Me.f_directionArray(direction_.getValue())
        End Function
    End Class

End Namespace

