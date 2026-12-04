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

    Public Class MidletExitProcessorFactory
        Public Shared f_instance As MidletExitProcessorFactory

        Shared Sub New()
            MidletExitProcessorFactory.f_instance = New MidletExitProcessorFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As MidletExitProcessorFactory
        Return MidletExitProcessorFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getExitInstance(ByVal midlet_ As MIDlet) As Processor
        If AppletUtil.isAppletLoader(midlet_) OrElse J2MEUtil.isJ2ME() Then
            Return Processor.getInstance()
        Else
            Return New MidletExitProcessor(midlet_)
        End If
        End Function
    End Class

End Namespace

