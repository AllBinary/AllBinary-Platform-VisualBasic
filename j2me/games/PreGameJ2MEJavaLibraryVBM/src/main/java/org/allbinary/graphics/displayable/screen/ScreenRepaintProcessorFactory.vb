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

    Public Class ScreenRepaintProcessorFactory
        Public Shared f_instance As ScreenRepaintProcessorFactory

        Shared Sub New()
            ScreenRepaintProcessorFactory.f_instance = New ScreenRepaintProcessorFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As ScreenRepaintProcessorFactory
        Return ScreenRepaintProcessorFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function create(ByVal displayable_ As Displayable) As Processor
        If Not (J2MEUtil.isJ2ME()) Then
            Return New ScreenRepaintProcessor(displayable_)
        Else
            Return Processor.getInstance()
        End If
        End Function
    End Class

End Namespace

