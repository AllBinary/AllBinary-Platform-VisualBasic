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

    Public Class TestInputAutomationWorker
        Public f_captureWorker As ScreenCaptureImagesWorker
        Public f_imageComparisonWorker As ImageComparisonWorker
        Public f_motionRectanglesWorker As MotionRectanglesWorker
        Public f_changedPixelsImageComparisonResultsWorker As SaveImageComparisonWorker
        Public f_saveMotionRectanglesAsImagesWorker As SaveMotionRectanglesResultsWorker
        Public f_moveMouseToFirstMotionRectanglesResultsWorker As TestInputForMotionRectanglesResultsWorker
    

        Public Sub New()
        Me.f_captureWorker = New ScreenCaptureImagesWorker()
        Me.f_changedPixelsImageComparisonResultsWorker = New SaveImageComparisonWorker()
        Me.f_saveMotionRectanglesAsImagesWorker = New SaveMotionRectanglesResultsWorker()
        Me.f_moveMouseToFirstMotionRectanglesResultsWorker = New TestInputForMotionRectanglesResultsWorker()
        Me.f_motionRectanglesWorker.addListenerInterface(Me.f_saveMotionRectanglesAsImagesWorker)
        Me.f_motionRectanglesWorker.addListenerInterface(Me.f_moveMouseToFirstMotionRectanglesResultsWorker)
        Me.f_imageComparisonWorker.addListenerInterface(Me.f_changedPixelsImageComparisonResultsWorker)
        Me.f_imageComparisonWorker.addListenerInterface(Me.f_motionRectanglesWorker)
        Me.f_captureWorker.addListenerInterface(Me.f_imageComparisonWorker)
        End Sub
    End Class

End Namespace

