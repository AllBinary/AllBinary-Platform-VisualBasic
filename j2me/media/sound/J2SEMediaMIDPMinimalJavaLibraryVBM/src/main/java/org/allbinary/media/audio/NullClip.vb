' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullClip
        Implements Clip
        Public Shared f_NULL_CONTROL As NullJ2SEControl

        Shared Sub New()
            NullClip.f_NULL_CONTROL = New NullJ2SEControl(BooleanControl.f_Type.f_MUTE)
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub open(ByVal format As AudioFormat, ByVal data As SByte(), ByVal offset As Integer, ByVal bufferSize As Integer)
        End Sub
    

        Public Overridable Overloads Sub open(ByVal stream As AudioInputStream)
        End Sub
    

        Public Overridable Overloads Function getFrameLength() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getMicrosecondLength() As Long
        Return 0
        End Function
    

        Public Overridable Overloads Sub setFramePosition(ByVal frames As Integer)
        End Sub
    

        Public Overridable Overloads Sub setMicrosecondPosition(ByVal microseconds As Long)
        End Sub
    

        Public Overridable Overloads Sub setLoopPoints(ByVal start As Integer, ByVal [end] As Integer)
        End Sub
    

        Public Overridable Overloads Sub [loop](ByVal count As Integer)
        End Sub
    

        Public Overridable Overloads Sub drain()
        End Sub
    

        Public Overridable Overloads Sub flush()
        End Sub
    

        Public Overridable Overloads Sub start()
        End Sub
    

        Public Overridable Overloads Sub [stop]()
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function isActive() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getFormat() As AudioFormat
        Return NullAudioFormat.f_NULL_AUDIO_FORMAT
        End Function
    

        Public Overridable Overloads Function getBufferSize() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function available() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getFramePosition() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getLongFramePosition() As Long
        Return 0L
        End Function
    

        Public Overridable Overloads Function getMicrosecondPosition() As Long
        Return 0L
        End Function
    

        Public Overridable Overloads Function getLevel() As Single
        Return 0.0F
        End Function
    

        Public Overridable Overloads Function getLineInfo() As Info
        Return New Info(JR.getClass(Me), NullAudioFormat.f_NULL_AUDIO_FORMAT)
        End Function
    

        Public Overridable Overloads Sub open()
        End Sub
    

        Public Overridable Overloads Sub close()
        End Sub
    

        Public Overridable Overloads Function isOpen() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getControls() As Control()
        Return New Control((0) - 1) {}
        End Function
    

        Public Overridable Overloads Function isControlSupported(ByVal control_ As Type) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getControl(ByVal control_ As Type) As Control
        Return NullClip.f_NULL_CONTROL
        End Function
    

        Public Overridable Overloads Sub addLineListener(ByVal listener As LineListener)
        End Sub
    

        Public Overridable Overloads Sub removeLineListener(ByVal listener As LineListener)
        End Sub
    End Class

End Namespace

