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

    Public Class BufferedGameCanvasPaintHelper
        Inherits ProcessPaintable
        Public f_gameCanvas As Canvas
        Public f_offScreenImage As Image()
        Public f_previousImage As Image
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_drawCircularIndexUtil As CircularIndexUtil
        Public f_anchor As Integer
        Public Const f_MAX_IMAGES As Integer = 4

        Private Sub jfields_BufferedGameCanvasPaintHelper()
            Me.f_gameCanvas = NullCanvas.f_NULL_CANVAS
            Me.f_offScreenImage = New Image((BufferedGameCanvasPaintHelper.f_MAX_IMAGES) - 1) {}
            Me.f_previousImage = NullImage.f_NULL_IMAGE
            Me.f_circularIndexUtil = CircularIndexUtil.createInstance(BufferedGameCanvasPaintHelper.f_MAX_IMAGES)
            Me.f_drawCircularIndexUtil = CircularIndexUtil.createInstanceAt(BufferedGameCanvasPaintHelper.f_MAX_IMAGES - 1, BufferedGameCanvasPaintHelper.f_MAX_IMAGES)
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas)
            Me.jfields_BufferedGameCanvasPaintHelper()
        Throw JR.toThrow(New JException("No Longer Used"))
        End Sub
    

        Public Overloads Overrides Sub process()
        Dim myCanvas_ As MyCanvas = (CType(Me.f_gameCanvas, MyCanvas))
        myCanvas_.draw(Me.f_offScreenImage(Me.f_circularIndexUtil.getIndex()).getGraphics())
        Me.f_circularIndexUtil.[next]()
        Me.f_drawCircularIndexUtil.[next]()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_previousImage = Me.f_offScreenImage(Me.f_drawCircularIndexUtil.getIndex())
        graphics_.drawImage(Me.f_previousImage, 0, 0, Me.f_anchor)
        End Sub
    End Class

End Namespace

