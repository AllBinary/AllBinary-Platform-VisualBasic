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

    Public Class ResizableEmptyListener
        Implements ResizableListenerInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onResizable(ByVal isResizable As Boolean)
        End Sub

        Private Sub jimpl_ResizableListenerInterface_onResizable_1(ByVal jp0 As Boolean) Implements ResizableListenerInterface.onResizable
            Me.onResizable(jp0)
        End Sub
    End Class

End Namespace

