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

    Public Class TouchButton
        Inherits Paintable
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_touchButtonInput As TouchButtonInput
        Public f_animationInterface As Animation
        Public f_rawRectangle As Rectangle
        Public f_xBorder As Integer
        Public f_yBorder As Integer
        Public f_rectangle As Rectangle
        Public f_cellPosition As CellPosition
        Public f_animationX As Integer
        Public f_animationY As Integer

        Private Sub jfields_TouchButton()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_rectangle = RectangleFactory.f_SINGLETON
        End Sub
    

        Public Sub New(ByVal touchButtonInput_ As TouchButtonInput, ByVal animationInterface_ As AnimationInterface, ByVal rawRectangle As Rectangle, ByVal cellPosition_ As CellPosition, ByVal xBorder As Integer, ByVal yBorder As Integer)
            Me.jfields_TouchButton()
        Me.f_touchButtonInput = touchButtonInput_
        Me.f_animationInterface = CType(animationInterface_, Animation)
        Me.f_rawRectangle = rawRectangle
        Me.f_cellPosition = cellPosition_
        Me.f_xBorder = xBorder
        Me.f_yBorder = yBorder
        Me.updateRectangle()
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Created: ").append(JR.toString(Me))), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_animationInterface.paintXY(graphics_, Me.f_animationX, Me.f_animationY)
        End Sub
    

        Public Overridable Overloads Sub updateRectangle()
        Try
            Dim x As Integer = Me.f_rawRectangle.getWidth() * Me.f_cellPosition.getColumn()
            Dim y As Integer = Me.f_rawRectangle.getHeight() * Me.f_cellPosition.getRow()
            Dim pointFactory_ As PointFactory = PointFactory.getInstance()
            Me.f_rectangle = New Rectangle(pointFactory_.createXY(x + Me.f_xBorder, y + Me.f_yBorder), Me.f_rawRectangle.getWidth(), Me.f_rawRectangle.getHeight())
            Dim point_ As GPoint = Me.f_rectangle.getPoint()
            Me.f_animationX = point_.getX()
            Me.f_animationY = point_.getY()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "updateRectangle", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getCellPositionP() As CellPosition
        Return Me.f_cellPosition
        End Function
    

        Public Overridable Overloads Function getRectangleP() As Rectangle
        Return Me.f_rectangle
        End Function
    

        Public Overridable Overloads Function getTouchButtonInput() As TouchButtonInput
        Return Me.f_touchButtonInput
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        stringBuffer.append("TouchButton: ")
        stringBuffer.append(stringUtil_.toString(Me.f_rectangle))
        stringBuffer.append(" CellPosition: ")
        stringBuffer.append(stringUtil_.toString(Me.f_cellPosition))
        stringBuffer.append(" xBorder: ")
        stringBuffer.appendint(Me.f_xBorder)
        stringBuffer.append(" yBorder: ")
        stringBuffer.appendint(Me.f_yBorder)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

