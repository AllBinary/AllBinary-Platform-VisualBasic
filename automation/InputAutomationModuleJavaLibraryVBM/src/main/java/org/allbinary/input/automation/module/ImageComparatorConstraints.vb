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

    Public Class ImageComparatorConstraints
        Implements ImageComparatorConstraintsInterface
        Public f_logUtil As LogUtil
        Public f_avoidVector As BasicArrayList
        Public f_maxNonMatchingPixelDeltas As Integer
        Public f_doImageComparisonEveryNthFrame As Integer

        Private Sub jfields_ImageComparatorConstraints()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal doImageComparisonEveryNthFrame As Integer)
            Me.jfields_ImageComparatorConstraints()
        Me.f_doImageComparisonEveryNthFrame = doImageComparisonEveryNthFrame
        Me.setAvoidVector(New BasicArrayListD())
        End Sub
    

        Public Overridable Overloads Function getAvoidVector() As BasicArrayList
        Return Me.f_avoidVector
        End Function
    

        Public Overridable Overloads Function isColorAllowed(ByVal frame As Integer, ByVal point As GPoint, ByVal color_ As Color) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isCollisionWithAvoidRectangles(ByVal rectangle_ As Rectangle) As Boolean
        Dim isCollsionWithAvoidRectangles As Boolean = False
        Dim avoidVector As BasicArrayList = Me.getAvoidVector()
        Dim size As Integer = avoidVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim avoidRectangle As Rectangle = CType(avoidVector.[get](index), Rectangle)
            If RectangleCollisionUtil.isCollision(avoidRectangle, rectangle_) Then
                isCollsionWithAvoidRectangles = True
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return isCollsionWithAvoidRectangles
        End Function
    

        Public Overridable Overloads Function isCollisionWithAvoidRectangles(ByVal point As GPoint) As Boolean
        Dim isCollsionWithAvoidRectangles As Boolean = False
        Dim avoidVector As BasicArrayList = Me.getAvoidVector()
        Dim size As Integer = avoidVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim avoidRectangle As Rectangle = CType(avoidVector.[get](index), Rectangle)
            If RectangleCollisionUtil.isCollision(avoidRectangle, point) Then
                isCollsionWithAvoidRectangles = True
                GoTo jbreak2
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return isCollsionWithAvoidRectangles
        End Function
    

        Public Overridable Overloads Sub setAvoidVector(ByVal avoidVector As BasicArrayList)
        Me.f_avoidVector = avoidVector
        End Sub
    

        Public Overridable Overloads Function getMaxNonMatchingPixelDeltas() As Integer
        Return Me.f_maxNonMatchingPixelDeltas
        End Function
    

        Public Overridable Overloads Sub setMaxNonMatchingPixelDeltas(ByVal maxNonMatchingPixelDeltas As Integer)
        Me.f_maxNonMatchingPixelDeltas = maxNonMatchingPixelDeltas
        End Sub
    

        Public Overridable Overloads Function isFrameAllowed(ByVal frame As Integer) As Boolean
        Dim remainder As Integer = ((frame + 1) Mod Me.f_doImageComparisonEveryNthFrame)
        Me.f_logUtil.putF(" Frame: " & JR.str(frame) & " remainder: " & JR.str(remainder) & " this.doImageComparisonEveryNthFrame: " & JR.str(Me.f_doImageComparisonEveryNthFrame), Me, "isCollisionWithAvoidRectangles")
        If remainder = 0 Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isImageValid(ByVal bufferedImage As BufferedImage) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub log()
        Dim avoidVector As BasicArrayList = Me.getAvoidVector()
        Dim size As Integer = avoidVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim avoidRectangle As Rectangle = CType(avoidVector.[get](index), Rectangle)
            Me.f_logUtil.putF("Avoid Rectangle: " & JR.str(avoidRectangle), Me, "log")
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub

        Private Function jimpl_ImageComparatorConstraintsInterface_getMaxNonMatchingPixelDeltas_1() As Integer Implements ImageComparatorConstraintsInterface.getMaxNonMatchingPixelDeltas
            Return Me.getMaxNonMatchingPixelDeltas()
        End Function

        Private Function jimpl_ImageComparatorConstraintsInterface_isCollisionWithAvoidRectangles_2(ByVal jp0 As Rectangle) As Boolean Implements ImageComparatorConstraintsInterface.isCollisionWithAvoidRectangles
            Return Me.isCollisionWithAvoidRectangles(jp0)
        End Function

        Private Function jimpl_ImageComparatorConstraintsInterface_isCollisionWithAvoidRectangles_3(ByVal jp0 As GPoint) As Boolean Implements ImageComparatorConstraintsInterface.isCollisionWithAvoidRectangles
            Return Me.isCollisionWithAvoidRectangles(jp0)
        End Function

        Private Function jimpl_ImageComparatorConstraintsInterface_isColorAllowed_4(ByVal jp0 As Integer, ByVal jp1 As GPoint, ByVal jp2 As Color) As Boolean Implements ImageComparatorConstraintsInterface.isColorAllowed
            Return Me.isColorAllowed(jp0, jp1, jp2)
        End Function

        Private Function jimpl_ImageComparatorConstraintsInterface_isImageValid_5(ByVal jp0 As BufferedImage) As Boolean Implements ImageComparatorConstraintsInterface.isImageValid
            Return Me.isImageValid(jp0)
        End Function

        Private Function jimpl_ImageComparatorConstraintsInterface_isFrameAllowed_6(ByVal jp0 As Integer) As Boolean Implements ImageComparatorConstraintsInterface.isFrameAllowed
            Return Me.isFrameAllowed(jp0)
        End Function
    End Class

End Namespace

