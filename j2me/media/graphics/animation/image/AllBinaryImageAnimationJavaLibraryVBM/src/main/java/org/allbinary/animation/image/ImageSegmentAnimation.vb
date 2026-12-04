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

    Public Class ImageSegmentAnimation
        Inherits ImageAnimation
        Public f_startX As Integer
        Public f_startY As Integer
        Public f_drawWidth As Integer
        Public f_drawHeight As Integer
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_sequenceArray As Integer()
    

        Public Sub New(ByVal image_ As Image, ByVal sequenceArray As Integer(), ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(image_, animationBehavior_)
        
        Me.f_startX = 0
        Me.f_startY = 0
        Me.f_drawWidth = Me.getImage().getWidth()
        Me.f_drawHeight = Me.getImage().getHeight()
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(Me.f_drawHeight)
        Me.f_sequenceArray = sequenceArray
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        Me.f_circularIndexUtil.[next]()
        End Sub
    

        Public Overloads Overrides Sub previousFrame()
        Me.f_circularIndexUtil.previous()
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        Me.f_circularIndexUtil.setIndex(index)
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_circularIndexUtil.getIndex()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_circularIndexUtil.getSize()
        End Function
    

        Public Overloads Overrides Sub setSequence(ByVal sequenceArray As Integer())
        Me.f_sequenceArray = sequenceArray
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return Me.f_sequenceArray
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overridable Overloads Function getStartX() As Integer
        Return Me.f_startX
        End Function
    

        Public Overridable Overloads Sub setStartX(ByVal startX As Integer)
        Me.f_startX = startX
        End Sub
    

        Public Overridable Overloads Function getStartY() As Integer
        Return Me.f_startY
        End Function
    

        Public Overridable Overloads Sub setStartY(ByVal startY As Integer)
        Me.f_startY = startY
        End Sub
    

        Public Overridable Overloads Function getDrawWidth() As Integer
        Return Me.f_drawWidth
        End Function
    

        Public Overridable Overloads Sub setDrawWidth(ByVal drawWidth As Integer)
        Me.f_drawWidth = drawWidth
        End Sub
    

        Public Overridable Overloads Function getDrawHeight() As Integer
        Return Me.f_drawHeight
        End Function
    

        Public Overridable Overloads Sub setDrawHeight(ByVal drawHeight As Integer)
        Me.f_drawHeight = drawHeight
        End Sub
    End Class

End Namespace

