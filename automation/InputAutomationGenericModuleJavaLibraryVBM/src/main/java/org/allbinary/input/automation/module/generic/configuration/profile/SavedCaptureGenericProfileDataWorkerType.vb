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

    Public Class SavedCaptureGenericProfileDataWorkerType
        Inherits GenericProfileDataWorkerType
        Public f_path As String
        Public f_lastFrame As Integer
        Public Shared f_SAVED_CAPTURE As SavedCaptureGenericProfileDataWorkerType

        Shared Sub New()
            SavedCaptureGenericProfileDataWorkerType.f_SAVED_CAPTURE = New SavedCaptureGenericProfileDataWorkerType("Saved " & JR.str(InputImageType.f_CAPTURE.getName()), ("c:" & "\" & "share" & "\" & "captures" & "\" & "2" & "\" & ""), 100)
        End Sub
    

        Public Sub New(ByVal name As String, ByVal path As String, ByVal lastFrame As Integer)
            MyBase.New(name)
        
        Me.setPath(path)
        Me.setLastFrame(lastFrame)
        End Sub
    

        Public Overridable Overloads Function getPath() As String
        Return Me.f_path
        End Function
    

        Public Overridable Overloads Sub setPath(ByVal path As String)
        Me.f_path = path
        End Sub
    

        Public Overridable Overloads Function getLastFrame() As Integer
        Return Me.f_lastFrame
        End Function
    

        Public Overridable Overloads Sub setLastFrame(ByVal lastFrame As Integer)
        Me.f_lastFrame = lastFrame
        End Sub
    End Class

End Namespace

