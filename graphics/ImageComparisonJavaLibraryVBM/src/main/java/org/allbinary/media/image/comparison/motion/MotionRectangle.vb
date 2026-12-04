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

    Public Class MotionRectangle
        Implements Cloneable
        Public f_rectangle As Rectangle
        Public f_pixelDeltaVector As BasicArrayList
    

        Public Sub New(ByVal rectangle_ As Rectangle)
        Me.setRectangle(rectangle_)
        Me.setPixelDeltaVector(New BasicArrayListD())
        End Sub
    

        Public Overridable Overloads Function getRectangle() As Rectangle
        Return Me.f_rectangle
        End Function
    

        Public Overridable Overloads Sub setRectangle(ByVal rectangle_ As Rectangle)
        Me.f_rectangle = rectangle_
        End Sub
    

        Public Overridable Overloads Function getPixelDeltaVector() As BasicArrayList
        Return Me.f_pixelDeltaVector
        End Function
    

        Public Overridable Overloads Sub setPixelDeltaVector(ByVal pixelDeltaVector As BasicArrayList)
        Me.f_pixelDeltaVector = pixelDeltaVector
        End Sub
    

        Public Overridable Overloads Function clone() As Object
        Dim motionRectangle_ As MotionRectangle = New MotionRectangle(CType(Me.getRectangle().clone(), Rectangle))
        motionRectangle_.setPixelDeltaVector(CType(Me.getPixelDeltaVector().clone(), BasicArrayList))
        Return motionRectangle_
        End Function
    End Class

End Namespace

