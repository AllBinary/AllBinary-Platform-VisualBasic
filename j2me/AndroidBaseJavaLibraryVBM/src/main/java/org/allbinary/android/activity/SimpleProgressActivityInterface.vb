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

    Public Interface SimpleProgressActivityInterface
        Overloads Sub runOnUiThread(ByVal action As Runnable)
        Overloads Sub onSetProgress(ByVal value As Integer, ByVal text As String)
        Overloads Sub onDismissProgress(ByVal animationSequence As Integer())
        Overloads Sub onShowProgress(ByVal indeterminate As Boolean, ByVal animationSequence As Integer())
    End Interface

End Namespace

