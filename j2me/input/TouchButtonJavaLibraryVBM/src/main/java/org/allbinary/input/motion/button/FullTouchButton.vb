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

    Public Class FullTouchButton
        Inherits TouchButton
    

        Public Shared Overloads Function createButton(ByVal touchButtonInput_ As TouchButtonInput, ByVal touchButtonResource_ As TouchButtonResource, ByVal rawRectangle As Rectangle, ByVal cellPosition_ As CellPosition, ByVal xBorder As Integer, ByVal yBorder As Integer) As FullTouchButton
        Return New FullTouchButton(touchButtonInput_, FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](touchButtonResource_.f_RESOURCE).getInstance(0), FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](touchButtonResource_.f_HINT).getInstance(0), rawRectangle, cellPosition_, xBorder, yBorder)
        End Function
    

        Public Sub New(ByVal touchButtonInput_ As TouchButtonInput, ByVal animationInterface_ As Animation, ByVal hintAnimationInterface As Animation, ByVal rawRectangle As Rectangle, ByVal cellPosition_ As CellPosition, ByVal xBorder As Integer, ByVal yBorder As Integer)
            MyBase.New(touchButtonInput_, animationInterface_, hintAnimationInterface, rawRectangle, cellPosition_, xBorder, yBorder)
        
        End Sub
    

        Public Overloads Overrides Sub updateRectangle()
        Try
            Dim pointFactory_ As PointFactory = PointFactory.getInstance()
            Dim x As Integer = Me.f_rawRectangle.getWidth() * Me.f_cellPositionP.getColumn()
            Dim y As Integer = Me.f_rawRectangle.getHeight() * Me.f_cellPositionP.getRow()
            Me.f_rectangleP = New Rectangle(pointFactory_.createXY(x, y), Me.f_rawRectangle.getWidth() + (2 * Me.f_xBorder), Me.f_rawRectangle.getHeight() + (2 * Me.f_yBorder))
            Dim point_ As GPoint = Me.f_rectangleP.getPoint()
            Me.f_animationX = point_.getX() + Me.f_xBorder
            Me.f_animationY = point_.getY() + Me.f_yBorder
            Me.f_hintAnimationY = (Me.f_animationY - Me.f_rectangleP.getHeight()) >> 1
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
    End Class

End Namespace

