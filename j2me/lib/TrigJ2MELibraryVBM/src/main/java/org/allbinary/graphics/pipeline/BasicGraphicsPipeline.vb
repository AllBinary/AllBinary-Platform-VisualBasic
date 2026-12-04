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

    Public Class BasicGraphicsPipeline
        Public f_pointBasicArrayList As BasicArrayList
        Public f_noDecimalTrigTable As NoDecimalTrigTable

        Private Sub jfields_BasicGraphicsPipeline()
            Me.f_noDecimalTrigTable = NoDecimalTrigTable.getInstance()
        End Sub
    

        Public Sub New(ByVal points As BasicArrayList)
            Me.jfields_BasicGraphicsPipeline()
        Me.f_pointBasicArrayList = points
        End Sub
    

        Public Overridable Overloads Sub setInitMatrix(ByVal points As BasicArrayList)
        Me.f_pointBasicArrayList = points
        End Sub
    

        Public Overridable Overloads Sub createMatrix()
        End Sub
    

        Public Overridable Overloads Sub translate(ByVal x As Integer, ByVal y As Integer)
        Dim newBasicArrayList As BasicArrayList = New BasicArrayListD()
        Dim size As Integer = Me.f_pointBasicArrayList.size()
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Dim secondPoint As GPoint = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            secondPoint = CType(Me.f_pointBasicArrayList.f_objectArray(index), GPoint)
            If secondPoint.getX() <> 1000 Then
                newBasicArrayList.add(pointFactory_.createXY(secondPoint.getX() + x, secondPoint.getY() + y))
            Else
                newBasicArrayList.add(secondPoint)
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_pointBasicArrayList = newBasicArrayList
        End Sub
    

        Public Overridable Overloads Sub rotateToAngle(ByVal angle_ As Angle)
        Me.rotate(CInt(angle_.getValue()))
        End Sub
    

        Public Overloads Sub rotate(ByVal angle_ As Integer)
        Dim newBasicArrayList As BasicArrayList = New BasicArrayListD()
        Dim secondPoint As GPoint = Nothing
        Dim y As Long = 0L
        Dim secondX As Long = 0L
        Dim secondY As Long = 0L
        Dim point_ As GPoint = Nothing
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Dim size As Integer = Me.f_pointBasicArrayList.size()
        Dim sin As Long = 0L
        Dim cos As Long = 0L
        If True Then
        Dim index As Integer = 0
        Do While index < size
            secondPoint = CType(Me.f_pointBasicArrayList.f_objectArray(index), GPoint)
            If secondPoint.getX() <> 1000 Then
                sin = Me.f_noDecimalTrigTable.sin(angle_)
                cos = Me.f_noDecimalTrigTable.cos(angle_)
                y = secondPoint.getY() * sin
                secondX = (secondPoint.getX() * cos) - y
                secondY = (secondPoint.getX() * sin) + (secondPoint.getY() * cos)
                point_ = pointFactory_.createXY((CInt(secondX)) \ 10000, (CInt(secondY)) \ 10000)
                newBasicArrayList.add(point_)
            Else
                newBasicArrayList.add(secondPoint)
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Me.f_pointBasicArrayList = newBasicArrayList
        End Sub
    

        Public Overridable Overloads Sub mirror(ByVal width As Integer)
        Dim pointFactory_ As PointFactory = PointFactory.getInstance()
        Dim halfWidth As Integer = (width >> 1)
        Dim newBasicArrayList As BasicArrayList = New BasicArrayListD()
        Dim secondPoint As GPoint = Nothing
        Dim newX As Integer = 0
        Dim point_ As GPoint = Nothing
        Dim size As Integer = Me.f_pointBasicArrayList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            secondPoint = CType(Me.f_pointBasicArrayList.f_objectArray(index), GPoint)
            If secondPoint.getX() <> 1000 Then
                newX = 0
                If secondPoint.getX() > halfWidth Then
                    newX = halfWidth - (secondPoint.getX() - halfWidth)
                Else
                    newX = halfWidth + (halfWidth - secondPoint.getX())
                End If
                point_ = pointFactory_.createXY(newX, secondPoint.getY())
                newBasicArrayList.add(point_)
            Else
                newBasicArrayList.add(secondPoint)
            End If
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Me.f_pointBasicArrayList = newBasicArrayList
        End Sub
    

        Public Overridable Overloads Function getMatrix() As BasicArrayList
        Return Me.f_pointBasicArrayList
        End Function
    End Class

End Namespace

