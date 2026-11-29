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

    Public Interface DisplayableInterface
        Overloads Sub addCommand(ByVal cmd As Command)
        Overloads Function getHeight() As Integer
        Overloads Function getWidth() As Integer
        Overloads Sub removeCommand(ByVal cmd As Command)
        Overloads Sub setCommandListener(ByVal l As CommandListener)
    End Interface

End Namespace

