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

    Public Class MotionRectangleConstraints
        Implements MotionRectangleConstraintsInterface
        Public f_minDimension As Dimension
        Public f_maxDimension As Dimension
        Public f_maxMotionRectangles As Integer
        Public f_minArea As Integer
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getMinDimension() As Dimension
        Return Me.f_minDimension
        End Function
    

        Public Overridable Overloads Function getMaxDimension() As Dimension
        Return Me.f_maxDimension
        End Function
    

        Public Overridable Overloads Function isTooSmall(ByVal rectangle_ As Rectangle) As Boolean
        If (rectangle_.f_width < Me.getMinDimension().f_width) OrElse (rectangle_.f_height < Me.getMinDimension().f_height) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isAreaTooSmall(ByVal rectangle_ As Rectangle) As Boolean
        If (rectangle_.f_width * rectangle_.f_height) < Me.getMinArea() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isTooBig(ByVal rectangle_ As Rectangle) As Boolean
        If (rectangle_.f_width > Me.getMaxDimension().f_width) OrElse (rectangle_.f_height > Me.getMaxDimension().f_height) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isValid(ByVal frame As Object, ByVal bufferedImage As BufferedImage, ByVal rectangle_ As Rectangle) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setMinDimension(ByVal minDimension As Dimension)
        Me.f_minDimension = minDimension
        End Sub
    

        Public Overridable Overloads Sub setMaxDimension(ByVal maxDimension As Dimension)
        Me.f_maxDimension = maxDimension
        End Sub
    

        Public Overridable Overloads Function getMaxMotionRectangles() As Integer
        Return Me.f_maxMotionRectangles
        End Function
    

        Public Overridable Overloads Sub setMaxMotionRectangles(ByVal maxMotionRectangles As Integer)
        Me.f_maxMotionRectangles = maxMotionRectangles
        End Sub
    

        Public Overridable Overloads Function getMinArea() As Integer
        Return Me.f_minArea
        End Function
    

        Public Overridable Overloads Sub setMinArea(ByVal minArea As Integer)
        Me.f_minArea = minArea
        End Sub

        Private Function jimpl_MotionRectangleConstraintsInterface_getMaxMotionRectangles_1() As Integer Implements MotionRectangleConstraintsInterface.getMaxMotionRectangles
            Return Me.getMaxMotionRectangles()
        End Function

        Private Function jimpl_MotionRectangleConstraintsInterface_getMinDimension_2() As Dimension Implements MotionRectangleConstraintsInterface.getMinDimension
            Return Me.getMinDimension()
        End Function

        Private Function jimpl_MotionRectangleConstraintsInterface_getMinArea_3() As Integer Implements MotionRectangleConstraintsInterface.getMinArea
            Return Me.getMinArea()
        End Function

        Private Function jimpl_MotionRectangleConstraintsInterface_getMaxDimension_4() As Dimension Implements MotionRectangleConstraintsInterface.getMaxDimension
            Return Me.getMaxDimension()
        End Function

        Private Function jimpl_MotionRectangleConstraintsInterface_isTooSmall_5(ByVal jp0 As Rectangle) As Boolean Implements MotionRectangleConstraintsInterface.isTooSmall
            Return Me.isTooSmall(jp0)
        End Function

        Private Function jimpl_MotionRectangleConstraintsInterface_isAreaTooSmall_6(ByVal jp0 As Rectangle) As Boolean Implements MotionRectangleConstraintsInterface.isAreaTooSmall
            Return Me.isAreaTooSmall(jp0)
        End Function

        Private Function jimpl_MotionRectangleConstraintsInterface_isTooBig_7(ByVal jp0 As Rectangle) As Boolean Implements MotionRectangleConstraintsInterface.isTooBig
            Return Me.isTooBig(jp0)
        End Function

        Private Function jimpl_MotionRectangleConstraintsInterface_isValid_8(ByVal jp0 As Object, ByVal jp1 As BufferedImage, ByVal jp2 As Rectangle) As Boolean Implements MotionRectangleConstraintsInterface.isValid
            Return Me.isValid(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

