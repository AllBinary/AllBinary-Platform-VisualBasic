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

    Public Class AllBinaryRenderer
        Public Shared f_instance As AllBinaryRenderer

        Shared Sub New()
            AllBinaryRenderer.f_instance = New AllBinaryRenderer()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AllBinaryRenderer
        Return AllBinaryRenderer.f_instance
        End Function
    

        Public Overridable Overloads Sub setRunnable(ByVal runnable_ As Runnable)
        End Sub
    

        Public Overridable Overloads Sub clearRunnable()
        End Sub
    End Class

End Namespace

