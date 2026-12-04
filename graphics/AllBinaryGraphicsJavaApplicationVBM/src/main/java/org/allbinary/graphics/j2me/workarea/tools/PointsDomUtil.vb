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

    Public Class PointsDomUtil
        Public f_LINES As String
        Public f_POINTONE As String
        Public f_POINTTWO As String
        Public f_ROTATEDPOINTONE As String
        Public f_ROTATEDPOINTTWO As String
        Public f_LINE As String
        Public Shared f_instance As PointsDomUtil

        Shared Sub New()
            PointsDomUtil.f_instance = New PointsDomUtil()
        End Sub

        Public Sub New()
            Me.jfields_PointsDomUtil()
        End Sub

        Private Sub jfields_PointsDomUtil()
            Me.f_LINES = "lines"
            Me.f_POINTONE = "pointOne"
            Me.f_POINTTWO = "pointTwo"
            Me.f_ROTATEDPOINTONE = "rotatedPointOne"
            Me.f_ROTATEDPOINTTWO = "rotatedPointTwo"
            Me.f_LINE = "line"
        End Sub
    

        Public Shared Overloads Function getInstance() As PointsDomUtil
        Return PointsDomUtil.f_instance
        End Function
    

        Public Overridable Overloads Function toDom(ByVal canvasDom_ As CanvasDom, ByVal pointVector As BasicArrayList) As Node
        Dim tempPointVector As BasicArrayList = PointsUtil.getInstance().doTransforms(pointVector, JR.boxDouble(canvasDom_.getAngle()), PointFactory.getInstance().createXY(canvasDom_.getDimension().getWidth(), canvasDom_.getDimension().getHeight()))
        Dim document_ As Document = WorkAreaJPanel.getDocument()
        Dim linesNode As Node = CType(document_.createElement(Me.f_LINES), Node)
        Dim size2 As Integer = tempPointVector.size()
        Dim size As Integer = pointVector.size()
        Dim firstPoint As GPoint = Nothing
        Dim rotatedFirstPoint As GPoint = Nothing
        Dim index As Integer = 0
        If (index < size) AndAlso (index < size2) Then
            rotatedFirstPoint = CType(tempPointVector.[get](index), GPoint)
            firstPoint = CType(pointVector.[get](index), GPoint)
            index += 1
        End If
        Do While (index < size) AndAlso (index < size2)
            Dim lineNode As Node = CType(document_.createElement(Me.f_LINE), Node)
            Dim rotatedSecondPoint As GPoint = CType(tempPointVector.[get](index), GPoint)
            Dim secondPoint As GPoint = CType(pointVector.[get](index), GPoint)
            Dim pointOneNode As Node = Me.getPointNode(firstPoint, Me.f_POINTONE)
            Dim pointTwoNode As Node = Me.getPointNode(secondPoint, Me.f_POINTTWO)
            Dim rotatedPointOneNode As Node = Me.getPointNode(rotatedFirstPoint, Me.f_ROTATEDPOINTONE)
            Dim rotatedPointTwoNode As Node = Me.getPointNode(rotatedSecondPoint, Me.f_ROTATEDPOINTTWO)
            lineNode.appendChild(pointOneNode)
            lineNode.appendChild(pointTwoNode)
            lineNode.appendChild(rotatedPointOneNode)
            lineNode.appendChild(rotatedPointTwoNode)
            firstPoint = secondPoint
            rotatedFirstPoint = rotatedSecondPoint
            linesNode.appendChild(lineNode)
            index += 1
        jcontinue1:
        Loop
        jbreak1:
        Return linesNode
        End Function
    

        Public Overloads Function getPointNode(ByVal point_ As GPoint, ByVal pointName As String) As Node
        Dim document_ As Document = WorkAreaJPanel.getDocument()
        Dim pointNode As Node = CType(document_.createElement(pointName), Node)
        Dim xNode As Node = CType(document_.createElement(PositionStrings.getInstance().f_X), Node)
        Dim xTextNode As Node = CType(document_.createTextNode(JInteger.toString(point_.getX())), Node)
        xNode.appendChild(xTextNode)
        Dim yNode As Node = CType(document_.createElement(PositionStrings.getInstance().f_Y), Node)
        Dim yTextNode As Node = CType(document_.createTextNode(JInteger.toString(point_.getY())), Node)
        yNode.appendChild(yTextNode)
        pointNode.appendChild(xNode)
        pointNode.appendChild(yNode)
        Return pointNode
        End Function
    End Class

End Namespace

