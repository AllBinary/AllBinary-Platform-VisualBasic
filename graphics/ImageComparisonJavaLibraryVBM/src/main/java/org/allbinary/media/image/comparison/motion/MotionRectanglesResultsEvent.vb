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

    Public Class MotionRectanglesResultsEvent
        Inherits AllBinaryEventObject
        Public f_frame As Object
        Public f_motionRectangles As MotionRectangles
    

        Public Sub New(ByVal anyType As Object, ByVal frame As Object, ByVal motionRectangles_ As MotionRectangles)
            MyBase.New(anyType)
        
        Me.f_frame = frame
        Me.setMotionRectangles(motionRectangles_)
        End Sub
    

        Public Overridable Overloads Function getMotionRectangles() As MotionRectangles
        Return Me.f_motionRectangles
        End Function
    

        Public Overridable Overloads Sub setMotionRectangles(ByVal motionRectangles_ As MotionRectangles)
        Me.f_motionRectangles = motionRectangles_
        End Sub
    

        Public Overridable Overloads Function getFrame() As Object
        Return Me.f_frame
        End Function
    End Class

End Namespace

