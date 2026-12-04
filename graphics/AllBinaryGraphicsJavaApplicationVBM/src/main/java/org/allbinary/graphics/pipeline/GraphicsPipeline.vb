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

    Public Class GraphicsPipeline
        Inherits BasicGraphicsPipeline
    

        Public Sub New(ByVal points As BasicArrayList)
            MyBase.New(points)
        
        End Sub
    

        Public Overridable Overloads Sub rotateTheta(ByVal aTheta As Double)
        Dim newVector As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = Me.f_pointBasicArrayList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim secondPoint As GPoint = CType(Me.f_pointBasicArrayList.[get](index), GPoint)
            Dim secondX As Double = (secondPoint.getX() * JMath.cos(aTheta)) - (secondPoint.getY() * JMath.sin(aTheta))
            Dim secondY As Double = (secondPoint.getX() * JMath.sin(aTheta)) + (secondPoint.getY() * JMath.cos(aTheta))
            Dim point_ As GPoint = PointFactory.getInstance().createXY((JR.d2i(secondX)), (JR.d2i(secondY)))
            newVector.add(point_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_pointBasicArrayList = newVector
        End Sub
    End Class

End Namespace

