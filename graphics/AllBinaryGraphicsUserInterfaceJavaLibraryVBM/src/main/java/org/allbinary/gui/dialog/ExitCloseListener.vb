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

    Public Class ExitCloseListener
        Implements CloseJDialogListenerInterface
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub onClose()
        JSystem.[exit](-1)
        End Sub

        Private Sub jimpl_CloseJDialogListenerInterface_onClose_1() Implements CloseJDialogListenerInterface.onClose
            Me.onClose()
        End Sub
    End Class

End Namespace

