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

    Public Class InputImageIOInterfaceFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal imageType As InputImageType) As ImageIOInterface
        If JR.same(imageType, InputImageType.f_CAPTURE) Then
            Return New CapturedImageInputOutput()
        ElseIf JR.same(imageType, InputImageType.f_COMPARISON) Then
            Return New ComparisonImageInputOutput()
        ElseIf JR.same(imageType, InputImageType.f_MOTION) Then
            Return New MotionRectanglesImageInputOutput()
        Else
            Throw JR.toThrow(New JException("No ImageIOInterface for: " & JR.str(JR.toString(imageType))))
        End If
        End Function
    End Class

End Namespace

