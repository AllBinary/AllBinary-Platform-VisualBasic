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

    Public Class Processor
        Public Shared f_SINGLETON As Processor

        Shared Sub New()
            Processor.f_SINGLETON = New Processor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As Processor
        Return Processor.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub process()
        End Sub
    

        Public Overridable Overloads Sub processt(ByVal timeDelta As Long)
        End Sub
    End Class

End Namespace

