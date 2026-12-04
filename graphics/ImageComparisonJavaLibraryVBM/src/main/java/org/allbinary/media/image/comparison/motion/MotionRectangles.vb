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

    Public Class MotionRectangles
        Public f_name As String
        Public f_rectangleVector As BasicArrayList
        Public f_imageComparisonResult As ImageComparisonResult
        Public f_MAX_PIXEL_DISTANCE_THRESHOLD As Integer

        Private Sub jfields_MotionRectangles()
            Me.f_MAX_PIXEL_DISTANCE_THRESHOLD = 2
        End Sub
    

        Public Sub New(ByVal name As String, ByVal imageComparisonResult_ As ImageComparisonResult)
            Me.jfields_MotionRectangles()
        Me.f_name = name
        Me.setImageComparisonResult(imageComparisonResult_)
        Me.setVector(New BasicArrayListD())
        End Sub
    

        Public Overridable Overloads Function getVector() As BasicArrayList
        Return Me.f_rectangleVector
        End Function
    

        Public Overridable Overloads Sub setVector(ByVal rectangleVector As BasicArrayList)
        Me.f_rectangleVector = rectangleVector
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getImageComparisonResult() As ImageComparisonResult
        Return Me.f_imageComparisonResult
        End Function
    

        Public Overridable Overloads Sub setImageComparisonResult(ByVal imageComparisonResult_ As ImageComparisonResult)
        Me.f_imageComparisonResult = imageComparisonResult_
        End Sub
    End Class

End Namespace

