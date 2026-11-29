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

    Public Interface ProgressActivityInterface
        Overloads Sub runOnUiThread(ByVal action As Runnable)
        Overloads Sub onDismissTitleProgressBar()
        Overloads Sub onShowTitleProgressBar(ByVal value As Integer, ByVal indeterminate As Boolean)
        Overloads Sub onTitleProgressBarSetProgress(ByVal value As Integer)
    End Interface

End Namespace

