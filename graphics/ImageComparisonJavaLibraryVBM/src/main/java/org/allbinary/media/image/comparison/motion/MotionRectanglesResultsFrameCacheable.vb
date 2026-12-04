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

    Public Class MotionRectanglesResultsFrameCacheable
        Implements CacheableInterface
        Public f_motionRectangles As MotionRectangles
        Public f_frame As Object
    

        Public Sub New(ByVal motionRectangles_ As MotionRectangles, ByVal frame As Object)
        Me.f_frame = frame
        Me.setMotionRectangles(motionRectangles_)
        End Sub
    

        Public Overridable Overloads Function getKey() As Object
        Return Me.f_frame
        End Function
    

        Public Overridable Overloads Function getMotionRectangles() As MotionRectangles
        Return Me.f_motionRectangles
        End Function
    

        Public Overridable Overloads Sub setMotionRectangles(ByVal motionRectangles_ As MotionRectangles)
        Me.f_motionRectangles = motionRectangles_
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.getClass(Me))
        stringBuffer.append(" Frame: ")
        stringBuffer.append(JR.toString(Me.getKey()))
        Return JR.toString(stringBuffer)
        End Function

        Private Function jimpl_CacheableInterface_getKey_1() As Object Implements CacheableInterface.getKey
            Return Me.getKey()
        End Function
    End Class

End Namespace

